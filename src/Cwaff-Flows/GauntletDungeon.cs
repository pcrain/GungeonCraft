namespace CwaffingTheGungy;

public class GauntletDungeon
{
    public const string INTERNAL_NAME    = "cg_gauntletfloor";
    public const string FLOOR_NAME       = "The Gauntlet";
    public const string FLOOR_SHORT_NAME = "Gauntlet";
    public const string FLOOR_SUB        = "";
    public const string PREFAB_TEMPLATE  = "Base_Cathedral";

    private const string _GAUNTLET_ENTRANCE_PEDESTAL_GUID = "Gauntlet Entrance Pedestal";

    public static GameObject GauntletGunPedestalPrefab;
    public static GameObject GauntletRewardPedestalPrefab;
    public static GameObject GauntletEntrancePedestalPrefab;
    public static GameObject PedestalConnectorPrefab;
    public static List<PrototypeDungeonRoom> Rooms = new();
    public static List<List<PrototypeDungeonRoom>> PathRooms = new();
    public static List<string> PathNames = new();

    public static void Init()
    {
        GauntletGun.InitAllGuns(); // TODO: relocate
        SetupPrefabs();
        LoadGauntletRooms();

        // register Gauntlet entrance
        PrototypeDungeonRoom gauntletEntranceRoom = GauntletDungeon.Rooms.Find(room => room.name.Contains("gauntlet_entrance"));
        gauntletEntranceRoom.prerequisites = new(); // reset prerequisites that prevent it from spawning on certain floors
        FancyShopBuilder.InjectRoomIntoUniquePool(
          protoroom            : gauntletEntranceRoom,
          injectionAnnotation  : "Gauntlet Entrance Room",
          placementRules       : new() { ProceduralFlowModifierData.FlowModifierPlacementType.RANDOM_NODE_CHILD },
          chanceToLock         : 0,
          prerequisites        : [
            new CwaffPrerequisite { prerequisite = CwaffPrerequisites.GAUNTLET_ENTRANCE_PREREQUISITE.SetupPrerequisite(validator: AbandonedRoundValidator) }
          ],
          injectorName         : "Gauntlet Entrance Room",
          selectionWeight      : 1,
          chanceToSpawnEachRun : 1.0f,
          oncePerRun           : false, // NOTE: validator will ensure it's only spawned once
          allowedTilesets      : 65535 // REFACTOR: use ALL_TILESETS flags
          );

        // register Gauntlet dungeon
        DungeonFactoryData dd = new(
          dungeonKey              : INTERNAL_NAME,
          floorName               : FLOOR_NAME,
          floorNameShort          : FLOOR_SHORT_NAME,
          levelSubtitle           : FLOOR_SUB,
          flows                   : [GauntletDungeonFlow.Init()],
          priceMultiplier         : 1.5f,
          enemyHealthMultiplier   : 2.0f,
          bossDpsCap              : 78.0f,
          dungeonPrefabTemplate   : PREFAB_TEMPLATE)
        {
          // we need to tweak the Dungeon a bit after Alexandria processes it
          dungeonPostProcessor = GauntletGeonPostProcessor,
          // include this for custom floor audio (we need to prevent music from playing manually so our hook can properly loop it)
          musicEventName = "fakedummymusiceventthatdoesntexist",
        };
        RegisterCustomDungeon(dd);

        CwaffDungeons.Register(internalName: INTERNAL_NAME, floorName: FLOOR_NAME, floorMusic: "nomusic", loopPoint: 210239, rewindAmount: 182080);
    }

    private static bool AbandonedRoundValidator(SpawnConditions conds)
    {
      if (CwaffRunData.Instance is not CwaffRunData crd)
        return false;
      return (!crd.wentToGauntlet) && (crd.masteryRoundAbandoned >= 0);
    }

    private static void SetupPrefabs()
    {
        GauntletGunPedestalPrefab = Alexandria.DungeonAPI.SetupExoticObjects.Golden_Boss_Pedestal.ClonePrefab();
        UnityEngine.Object.DestroyImmediate(GauntletGunPedestalPrefab.GetComponent<RewardPedestal>());
        GauntletGunPedestalPrefab.AddComponent<GauntletPedestal>();

        GauntletRewardPedestalPrefab = GameManager.Instance.Dungeon.sharedSettingsPrefab.ChestsForBosses.elements[0].rawGameObject.ClonePrefab();
        GauntletRewardPedestalPrefab.GetComponent<tk2dSprite>().SetSprite(VFX.Collection, VFX.Collection.GetSpriteIdByName("gauntlet_pedestal_normal_001"));
        tk2dSpriteAnimator grppAnim = GauntletRewardPedestalPrefab.GetComponent<tk2dSpriteAnimator>();
        tk2dSpriteAnimationClip normalClip = GauntletRewardPedestalPrefab.NewAnimation("normal", ResMap.Get("gauntlet_pedestal_normal"),
          fps: 8, anchor: Anchor.MiddleCenter);
        tk2dSpriteAnimationClip crumbleClip = GauntletRewardPedestalPrefab.NewAnimation("crumbling", ResMap.Get("gauntlet_pedestal_crumbling"),
          fps: 10, loops: false, anchor: Anchor.MiddleCenter);
        grppAnim.Library = GauntletRewardPedestalPrefab.AddComponent<tk2dSpriteAnimation>();
        grppAnim.Library.clips = [normalClip, crumbleClip];
        grppAnim.playAutomatically = false;
        GauntletRewardPedestalPrefab.AutoRigidBody(height: 0.8f);
        RewardPedestal grppReward = GauntletRewardPedestalPrefab.GetComponent<RewardPedestal>();
        grppReward.spawnTransform.localPosition = new Vector2(0.0f, 0.125f);
        grppReward.gameObject.transform.Find("Pedestal_Shadow").localPosition = new Vector2(-15/16f, -24/16f);

        GauntletEntrancePedestalPrefab = GauntletRewardPedestalPrefab.ClonePrefab();
        GauntletEntrancePedestalPrefab.AddComponent<GauntletEntrancePedestal>();
        RewardPedestal geppReward = GauntletEntrancePedestalPrefab.GetComponent<RewardPedestal>();
        geppReward.VFX_PreSpawn = null;
        geppReward.spawnAnimName = null;
        GauntletEntrancePedestalPrefab.RegisterEasyRATPlaceable(_GAUNTLET_ENTRANCE_PEDESTAL_GUID);

        PedestalConnectorPrefab = VFX.Create("basic_white_material", anchor: Anchor.MiddleLeft).MakeChainLightingVFX();
    }

    private static void LoadGauntletRooms()
    {
        string[] resourceNames = Assembly.GetExecutingAssembly().GetManifestResourceNames();
        PathNames = Enum.GetNames(typeof(GauntletPath)).Select(p => p.ToLowerInvariant()).ToList();
        foreach (string gp in PathNames)
          PathRooms.Add(new());
        foreach (string resourceName in resourceNames)
        {
          if (!resourceName.EndsWith(".newroom"))
            continue;
          int gauntletPos = resourceName.IndexOf(".gauntlet_");
          if (gauntletPos == -1)
            continue;
          PrototypeDungeonRoom room = FancyShopBuilder.BuildNewRoomFromResourceWithoutRegistering(resourceName).room; // REFACTOR: use Alexandria
          room.name = resourceName.Substring(gauntletPos + 1, resourceName.IndexOf(".newroom") - gauntletPos);
          bool added = false;
          for (int i = 0; i < PathNames.Count; ++i)
          {
            if (!resourceName.Contains(PathNames[i]))
              continue;
            Lazy.DebugConsoleLog($"added {PathNames[i]} room {room.name}");
            PathRooms[i].Add(room);
            added = true;
            break;
          }
          if (added)
            continue;
          Rooms.Add(room);
          Lazy.DebugConsoleLog($"added miscellaneous gauntlet room {room.name}");
        }
        for (int i = 0; i < PathNames.Count; ++i)
        {
          PathRooms[i].Sort((a, b) => a.name.CompareTo(b.name));
          #if DEBUG
          // PathRooms[i].Reverse(); // makes it easier to test later rooms
          #endif
        }
    }

    public static void GauntletGeonPostProcessor(DungeonFactoryData dfd, Dungeon dungeon)
    {
        Dungeon MinesDungeonPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_Mines");
        Dungeon CatacombsPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_Catacombs");
        Dungeon AbbeyDungeonPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_Cathedral");

        DungeonTileStampData m_FloorNameStampData = ScriptableObject.CreateInstance<DungeonTileStampData>();
        m_FloorNameStampData.name = "ENV_FloorName_STAMP_DATA";
        m_FloorNameStampData.tileStampWeight = 0;
        m_FloorNameStampData.spriteStampWeight = 0;
        m_FloorNameStampData.objectStampWeight = 1;
        m_FloorNameStampData.stamps = new TileStampData[0];
        m_FloorNameStampData.spriteStamps = new SpriteStampData[0];
        m_FloorNameStampData.objectStamps = AbbeyDungeonPrefab.stampData.objectStamps;
        m_FloorNameStampData.SymmetricFrameChance = 0.25f;
        m_FloorNameStampData.SymmetricCompleteChance = 0.6f;
        dungeon.stampData = m_FloorNameStampData;

        //more variable we can copy from other floors, or make our own
        dungeon.doorObjects = CatacombsPrefab.doorObjects;
        dungeon.oneWayDoorObjects = MinesDungeonPrefab.oneWayDoorObjects;
        dungeon.oneWayDoorPressurePlate = MinesDungeonPrefab.oneWayDoorPressurePlate;
        dungeon.phantomBlockerDoorObjects = MinesDungeonPrefab.phantomBlockerDoorObjects;
        dungeon.damageTypeEffectMatrix = MinesDungeonPrefab.damageTypeEffectMatrix;
        dungeon.SecretRoomSimpleTriggersFacewall = new List<GameObject>() { CatacombsPrefab.SecretRoomSimpleTriggersFacewall[0] };
        dungeon.SecretRoomSimpleTriggersSidewall = new List<GameObject>() { CatacombsPrefab.SecretRoomSimpleTriggersSidewall[0] };
        dungeon.SecretRoomDoorSparkVFX = CatacombsPrefab.SecretRoomDoorSparkVFX;
        dungeon.SecretRoomHorizontalPoofVFX = CatacombsPrefab.SecretRoomHorizontalPoofVFX;
        dungeon.SecretRoomVerticalPoofVFX = CatacombsPrefab.SecretRoomVerticalPoofVFX;

        // extra setup not currently handled by Alexandria
        SharedDungeonSettings sharedSettings = dungeon.sharedSettingsPrefab = CatacombsPrefab.sharedSettingsPrefab.gameObject.ClonePrefab().GetComponent<SharedDungeonSettings>();
        sharedSettings.MimicChance = 0.0f;
        sharedSettings.MimicChancePerCurseLevel = 0.0f;
        sharedSettings.PedestalMimicChance = 0.0f;
        sharedSettings.PedestalMimicChancePerCurseLevel = 0.0f;
        sharedSettings.PotFairyChance = 0.0f;

        CatacombsPrefab = null;
        MinesDungeonPrefab = null;
        AbbeyDungeonPrefab = null;
    }
}

public class GauntletDungeonFlow
{
    private const int _PATH_LENGTH = 7;

    private static PrototypeDungeonRoom CreateEmptyNorthboundRoom(int width, int height)
    {
        PrototypeDungeonRoom room = Alexandria.DungeonAPI.RoomFactory.CreateEmptyRoom(width, height);
        room.exitData.exits.Clear();
        Alexandria.DungeonAPI.RoomFactory.AddExit(room, new Vector2(room.Width / 2, 0),
          DungeonData.Direction.SOUTH, PrototypeRoomExit.ExitType.ENTRANCE_ONLY);
        Alexandria.DungeonAPI.RoomFactory.AddExit(room, new Vector2(room.Width / 2, room.Height),
          DungeonData.Direction.NORTH, PrototypeRoomExit.ExitType.EXIT_ONLY);
        return room;
    }

    public static DungeonFlow Init()
    {
        const float PEDESTAL_FUDGE_PLACEMENT_OFFSET = -15f / 16f;
        const float HUB_PEDESTAL_RADIUS = 8.0f;

        PrototypeDungeonRoom hubRoom = GauntletDungeon.Rooms.Find(room => room.name.Contains("gauntlet_hub"));

        DungeonFlow flow = ScriptableObject.CreateInstance<DungeonFlow>();

        DungeonFlowNode warpHub = flow.CreateNode(
          roomCategory       : PrototypeDungeonRoom.RoomCategory.HUB,
          overrideExactRoom  : hubRoom);
        warpHub.AddSpawnPoint(offsetFromCenter: new(-0.75f, 0.0f));

        flow.name = $"{GauntletDungeon.INTERNAL_NAME}_flow";
        flow.fallbackRoomTable = CwaffDungeonPrefabs.SewersRoomTable;
        flow.subtypeRestrictions = new List<DungeonFlowSubtypeRestriction>(0);
        flow.flowInjectionData = new List<ProceduralFlowModifierData>(0);
        flow.sharedInjectionData = new List<SharedInjectionData>(0);

        flow.Initialize();
        flow.AddNodeToFlow(warpHub, null);
        for (int i = 1; i <= 7; ++i)
        {
        // #if DEBUG
        //   List<PrototypeDungeonRoom> rooms = GauntletDungeon.PathRooms[(int)GauntletPath.DUPLICITY];
        // #else
          List<PrototypeDungeonRoom> rooms = GauntletDungeon.PathRooms[i];
        // #endif
          Lazy.DebugConsoleLog($"assembling {rooms.Count} rooms for path of {GauntletDungeon.PathNames[i]}");

          PrototypeDungeonRoom emptyPathStartRoom = CreateEmptyNorthboundRoom(12, 12);
            emptyPathStartRoom.name = $"gauntlet_path_start_{i}";

          DungeonFlowNode pathStart = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.CONNECTOR,
            overrideExactRoom  : emptyPathStartRoom);

          PrototypeDungeonRoom emptyPathEndRoom = CreateEmptyNorthboundRoom(24, 24);
            emptyPathEndRoom.name = $"gauntlet_path_end_{i}";

          DungeonFlowNode pathEnd = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.CONNECTOR,
            overrideExactRoom  : emptyPathEndRoom);

          flow.AddWarpNode(pathStart, warpHub);
          DungeonFlowNode lastNode = pathStart;
          foreach (PrototypeDungeonRoom room in rooms)
          {
            DungeonFlowNode newNode = flow.CreateNode(
              roomCategory       : PrototypeDungeonRoom.RoomCategory.NORMAL,
              overrideExactRoom  : room);
            flow.AddNodeToFlow(newNode, lastNode);
            lastNode = newNode;
          }
          flow.AddNodeToFlow(pathEnd, lastNode);
          // pathEnd.handlesOwnWarping = true;

          warpHub.overrideExactRoom.AddPlaceable(
            FloorToolbox.GenerateSimplePlaceable(
              GauntletDungeon.GauntletGunPedestalPrefab.ClonePrefab().Attach<GauntletPedestal>(p => {
                p.targetRoom = emptyPathStartRoom.name;
                p.index = i;
              })
            ), offset: (((i + 2) % 8) * 45f).ToVector(HUB_PEDESTAL_RADIUS) + new Vector2(PEDESTAL_FUDGE_PLACEMENT_OFFSET, 0f)
          );
          emptyPathEndRoom.AddPlaceable(
            FloorToolbox.GenerateSimplePlaceable(
              GauntletDungeon.GauntletGunPedestalPrefab.ClonePrefab().Attach<GauntletPedestal>(p => {
                p.targetRoom = warpHub.overrideExactRoom.name;
                p.index = i;
              })
            ), offset: new Vector2(PEDESTAL_FUDGE_PLACEMENT_OFFSET, 3f)
          );
        }
        flow.FirstNode = warpHub;

        return flow;
    }
}
