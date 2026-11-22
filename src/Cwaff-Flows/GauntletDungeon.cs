namespace CwaffingTheGungy;

public class GauntletDungeon
{
    public const string INTERNAL_NAME    = "cg_gauntletfloor";
    public const string FLOOR_NAME       = "The Gauntlet";
    public const string FLOOR_SHORT_NAME = "Gauntlet";
    public const string FLOOR_SUB        = "";
    public const string PREFAB_TEMPLATE  = "Base_Cathedral";

    public static GameLevelDefinition FloorNameDefinition;
    public static GameObject GauntletPedestalPrefab;
    public static List<PrototypeDungeonRoom> Rooms = new();
    public static List<List<PrototypeDungeonRoom>> PathRooms = new();
    public static List<string> PathNames = new();
    public static DungeonFlow MainGauntletDungeonFlow;

    public static void Init()
    {
        FloorNameDefinition = new GameLevelDefinition()
        {
            dungeonSceneName           = INTERNAL_NAME, //this is the name we will use whenever we want to load our dungeons scene
            dungeonPrefabPath          = INTERNAL_NAME, //this is what we will use when we want to acess our dungeon prefab
            priceMultiplier            = 1.5f, //multiplies how much things cost in the shop
            secretDoorHealthMultiplier = 1, //multiplies how much health secret room doors have, aka how many shots you will need to expose them
            enemyHealthMultiplier      = 2, //multiplies how much health enemies have
            damageCap                  = 300, // damage cap for regular enemies
            bossDpsCap                 = 78, // damage cap for bosses
            flowEntries                = new List<DungeonFlowLevelEntry>(0),
            predefinedSeeds            = new List<int>(0)
        };

        GauntletPedestalPrefab = Alexandria.DungeonAPI.SetupExoticObjects.Golden_Boss_Pedestal.ClonePrefab();
        UnityEngine.Object.DestroyImmediate(GauntletPedestalPrefab.GetComponent<RewardPedestal>());
        GauntletPedestalPrefab.AddComponent<GauntletPedestal>();

        CwaffDungeons.Register(
            internalName: INTERNAL_NAME, floorName: FLOOR_NAME, floorMusic: "clocktowers", loopPoint: 210239, rewindAmount: 182080,
            dungeonGenerator: GauntletGeon, dungeonPrefabTemplate: PREFAB_TEMPLATE, gameLevelDefinition: FloorNameDefinition);

        Ferocity.Init(); // TODO: relocate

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
          PrototypeDungeonRoom room = RoomFactory.BuildNewRoomFromResource(resourceName).room;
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

        MainGauntletDungeonFlow = GauntletDungeonFlow.Init();
    }

    public static Dungeon GauntletGeon(Dungeon dungeon)
    {
        Dungeon MinesDungeonPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_Mines");
        Dungeon CatacombsPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_Catacombs");
        // Dungeon RatDungeonPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_ResourcefulRat");
        Dungeon AbbeyDungeonPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_Cathedral");
        // DungeonMaterial FinalScenario_MainMaterial = UnityEngine.Object.Instantiate(AbbeyDungeonPrefab.roomMaterialDefinitions[0]);
        // FinalScenario_MainMaterial.supportsPits = true;
        // FinalScenario_MainMaterial.doPitAO = false;
        // // FinalScenario_MainMaterial.pitsAreOneDeep = true;
        // FinalScenario_MainMaterial.useLighting = true;
        // // FinalScenario_MainMaterial.supportsLavaOrLavalikeSquares = true;
        // FinalScenario_MainMaterial.lightPrefabs.elements[0].rawGameObject = MinesDungeonPrefab.roomMaterialDefinitions[0].lightPrefabs.elements[0].rawGameObject;
        // FinalScenario_MainMaterial.roomFloorBorderGrid = MinesDungeonPrefab.roomMaterialDefinitions[0].roomFloorBorderGrid;
        // FinalScenario_MainMaterial.pitLayoutGrid = MinesDungeonPrefab.roomMaterialDefinitions[0].pitLayoutGrid;
        // FinalScenario_MainMaterial.pitBorderFlatGrid = MinesDungeonPrefab.roomMaterialDefinitions[0].pitBorderFlatGrid;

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

        dungeon.gameObject.name = INTERNAL_NAME;
        dungeon.contentSource = ContentSource.CONTENT_UPDATE_03;
        dungeon.DungeonSeed = 0;
        dungeon.DungeonFloorName = FLOOR_NAME; // what shows up At the top when floor is loaded
        dungeon.DungeonShortName = FLOOR_SHORT_NAME; // no clue lol, just make it the same
        dungeon.DungeonFloorLevelTextOverride = FLOOR_SUB; // what shows up below the floorname
        dungeon.LevelOverrideType = GameManager.LevelOverrideState.NONE;
        dungeon.debugSettings = new DebugDungeonSettings()
        {
            RAPID_DEBUG_DUNGEON_ITERATION_SEEKER = false,
            RAPID_DEBUG_DUNGEON_ITERATION = false,
            RAPID_DEBUG_DUNGEON_COUNT = 50,
            GENERATION_VIEWER_MODE = false,
            FULL_MINIMAP_VISIBILITY = false,
            COOP_TEST = false,
            DISABLE_ENEMIES = false,
            DISABLE_LOOPS = false,
            DISABLE_SECRET_ROOM_COVERS = false,
            DISABLE_OUTLINES = false,
            WALLS_ARE_PITS = false
        };
        dungeon.ForceRegenerationOfCharacters = false;
        dungeon.ActuallyGenerateTilemap = true;
        dungeon.tileIndices = new TileIndices()
        {
            // tilesetId = (GlobalDungeonData.ValidTilesets)CustomValidTilesets.FLOORNAMEGEON, //sets it to our floors CustomValidTileset
            tilesetId = GlobalDungeonData.ValidTilesets.CATHEDRALGEON,

            //since the tileset im using here is a copy of the Rat dungeon tileset, the first variable in ReplaceDungeonCollection is RatDungeonPrefab.tileIndices.dungeonCollection,
            //otherwise we will use a different dungeon prefab
            // dungeonCollection = toolbox.ReplaceDungeonCollection(gofuckyourself, ModPrefabs.ENV_Tileset_FloorName),
            dungeonCollection = AbbeyDungeonPrefab.tileIndices.dungeonCollection,
            dungeonCollectionSupportsDiagonalWalls = false,
            aoTileIndices = AbbeyDungeonPrefab.tileIndices.aoTileIndices,
            placeBorders = true,
            placePits = false,
            chestHighWallIndices = new List<TileIndexVariant>() {
                new TileIndexVariant() {
                    index = 41,
                    likelihood = 0.5f,
                    overrideLayerIndex = 0,
                    overrideIndex = 0
                }
            },
            decalIndexGrid = null,
            patternIndexGrid = AbbeyDungeonPrefab.tileIndices.patternIndexGrid,
            globalSecondBorderTiles = new List<int>(0),
            edgeDecorationTiles = null
        };
        dungeon.tileIndices.dungeonCollection.name = "ENV_FloorName_Collection";

        // NOTE: this breaks pits...for now
        // dungeon.roomMaterialDefinitions = new DungeonMaterial[] {
        //     FinalScenario_MainMaterial,
        //     FinalScenario_MainMaterial,
        //     FinalScenario_MainMaterial,
        //     FinalScenario_MainMaterial,
        //     FinalScenario_MainMaterial,
        //     FinalScenario_MainMaterial,
        //     FinalScenario_MainMaterial
        // };
        dungeon.roomMaterialDefinitions = AbbeyDungeonPrefab.roomMaterialDefinitions;
        dungeon.dungeonWingDefinitions = new DungeonWingDefinition[0];
        dungeon.decoSettings = AbbeyDungeonPrefab.decoSettings;

        //This section can be used to take parts from other floors and use them as our own.
        //we can make the running dust from one floor our own, the tables from another our own,
        //we can use all of the stuff from the same floor, or if you want, you can make your own.
        dungeon.pathGridDefinitions = new List<TileIndexGrid>() { MinesDungeonPrefab.pathGridDefinitions[0] };
        dungeon.dungeonDustups = new DustUpVFX()
        {
            runDustup = MinesDungeonPrefab.dungeonDustups.runDustup,
            waterDustup = MinesDungeonPrefab.dungeonDustups.waterDustup,
            additionalWaterDustup = MinesDungeonPrefab.dungeonDustups.additionalWaterDustup,
            rollNorthDustup = MinesDungeonPrefab.dungeonDustups.rollNorthDustup,
            rollNorthEastDustup = MinesDungeonPrefab.dungeonDustups.rollNorthEastDustup,
            rollEastDustup = MinesDungeonPrefab.dungeonDustups.rollEastDustup,
            rollSouthEastDustup = MinesDungeonPrefab.dungeonDustups.rollSouthEastDustup,
            rollSouthDustup = MinesDungeonPrefab.dungeonDustups.rollSouthDustup,
            rollSouthWestDustup = MinesDungeonPrefab.dungeonDustups.rollSouthWestDustup,
            rollWestDustup = MinesDungeonPrefab.dungeonDustups.rollWestDustup,
            rollNorthWestDustup = MinesDungeonPrefab.dungeonDustups.rollNorthWestDustup,
            rollLandDustup = MinesDungeonPrefab.dungeonDustups.rollLandDustup
        };
        dungeon.PatternSettings = new SemioticDungeonGenSettings()
        {
            flows = new List<DungeonFlow>() {
                MainGauntletDungeonFlow,
            },
            mandatoryExtraRooms = new List<ExtraIncludedRoomData>(0),
            optionalExtraRooms = new List<ExtraIncludedRoomData>(0),
            MAX_GENERATION_ATTEMPTS = 250,
            DEBUG_RENDER_CANVASES_SEPARATELY = false
        };

        dungeon.damageTypeEffectMatrix = MinesDungeonPrefab.damageTypeEffectMatrix;
        dungeon.stampData = m_FloorNameStampData;
        dungeon.UsesCustomFloorIdea = false;
        dungeon.FloorIdea = new RobotDaveIdea()
        {
            ValidEasyEnemyPlaceables = new DungeonPlaceable[0],
            ValidHardEnemyPlaceables = new DungeonPlaceable[0],
            UseWallSawblades = false,
            UseRollingLogsVertical = true,
            UseRollingLogsHorizontal = true,
            UseFloorPitTraps = false,
            UseFloorFlameTraps = true,
            UseFloorSpikeTraps = true,
            UseFloorConveyorBelts = true,
            UseCaveIns = true,
            UseAlarmMushrooms = false,
            UseChandeliers = true,
            UseMineCarts = false,
            CanIncludePits = false
        };

        //more variable we can copy from other floors, or make our own
        dungeon.PlaceDoors = true;
        dungeon.doorObjects = CatacombsPrefab.doorObjects;
        dungeon.oneWayDoorObjects = MinesDungeonPrefab.oneWayDoorObjects;
        dungeon.oneWayDoorPressurePlate = MinesDungeonPrefab.oneWayDoorPressurePlate;
        dungeon.phantomBlockerDoorObjects = MinesDungeonPrefab.phantomBlockerDoorObjects;
        dungeon.UsesWallWarpWingDoors = false;
        dungeon.baseChestContents = CatacombsPrefab.baseChestContents;
        dungeon.SecretRoomSimpleTriggersFacewall = new List<GameObject>() { CatacombsPrefab.SecretRoomSimpleTriggersFacewall[0] };
        dungeon.SecretRoomSimpleTriggersSidewall = new List<GameObject>() { CatacombsPrefab.SecretRoomSimpleTriggersSidewall[0] };
        dungeon.SecretRoomComplexTriggers = new List<ComplexSecretRoomTrigger>(0);
        dungeon.SecretRoomDoorSparkVFX = CatacombsPrefab.SecretRoomDoorSparkVFX;
        dungeon.SecretRoomHorizontalPoofVFX = CatacombsPrefab.SecretRoomHorizontalPoofVFX;
        dungeon.SecretRoomVerticalPoofVFX = CatacombsPrefab.SecretRoomVerticalPoofVFX;
        SharedDungeonSettings sharedSettings = dungeon.sharedSettingsPrefab = CatacombsPrefab.sharedSettingsPrefab.gameObject.ClonePrefab().GetComponent<SharedDungeonSettings>();
        sharedSettings.MimicChance = 0.0f;
        sharedSettings.MimicChancePerCurseLevel = 0.0f;
        sharedSettings.PedestalMimicChance = 0.0f;
        sharedSettings.PedestalMimicChancePerCurseLevel = 0.0f;
        sharedSettings.PotFairyChance = 0.0f;
        dungeon.NormalRatGUID = string.Empty;
        dungeon.BossMasteryTokenItemId = CatacombsPrefab.BossMasteryTokenItemId;
        dungeon.UsesOverrideTertiaryBossSets = false;
        dungeon.OverrideTertiaryRewardSets = new List<TertiaryBossRewardSet>(0);
        dungeon.defaultPlayerPrefab = MinesDungeonPrefab.defaultPlayerPrefab;
        dungeon.StripPlayerOnArrival = false;
        dungeon.SuppressEmergencyCrates = false;
        dungeon.SetTutorialFlag = false;
        // dungeon.PlayerIsLight = true;
        dungeon.PlayerIsLight = false;
        dungeon.PlayerLightColor = CatacombsPrefab.PlayerLightColor;
        dungeon.PlayerLightIntensity = 4;
        dungeon.PlayerLightRadius = 4;
        dungeon.PrefabsToAutoSpawn = new GameObject[0];

        //include this for custom floor audio (we need to prevent music from playing manually so our hook can properly loop it)
        dungeon.musicEventName = "fakedummymusiceventthatdoesntexist";

        CatacombsPrefab = null;
        // RatDungeonPrefab = null;
        MinesDungeonPrefab = null;
        AbbeyDungeonPrefab = null;

        return dungeon;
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
              GauntletDungeon.GauntletPedestalPrefab.ClonePrefab().Attach<GauntletPedestal>(p => {
                p.targetRoom = emptyPathStartRoom.name;
                p.index = i;
              })
            ), offset: (((i + 2) % 8) * 45f).ToVector(12f) + new Vector2(PEDESTAL_FUDGE_PLACEMENT_OFFSET, 0f)
          );
          emptyPathEndRoom.AddPlaceable(
            FloorToolbox.GenerateSimplePlaceable(
              GauntletDungeon.GauntletPedestalPrefab.ClonePrefab().Attach<GauntletPedestal>(p => {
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
