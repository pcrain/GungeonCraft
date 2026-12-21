namespace CwaffingTheGungy;

public class GauntletDungeon
{
    public const string INTERNAL_NAME    = "cg_gauntletfloor";
    public const string FLOOR_NAME       = "The Gauntlet";
    public const string FLOOR_SHORT_NAME = "Gauntlet";
    public const string FLOOR_SUB        = "";
    public const string PREFAB_TEMPLATE  = "Base_Cathedral";

    internal const string _GRAND_ENTRANCE_ROOM_NAME = "Gauntlet Grand Entrance Room";
    private const string _GAUNTLET_ENTRANCE_PEDESTAL_GUID = "Gauntlet Entrance Pedestal";

    public static GameObject GauntletGunPedestalPrefab;
    public static GameObject GauntletRewardPedestalPrefab;
    public static GameObject GauntletEntrancePedestalPrefab;
    public static GameObject PedestalConnectorPrefab;
    public static GameObject GauntletDimBrazierPrefab;
    public static GameObject GauntletBrazierPrefab;
    public static GameObject[] GauntletBrazierColoredPrefabs;
    public static List<PrototypeDungeonRoom> Rooms = new();
    public static List<List<PrototypeDungeonRoom>> PathRooms = new();
    public static List<string> PathNames = new();

    internal static tk2dSpriteCollectionData _GauntletCollection;
    internal static int _GauntletEntranceFacadeSpriteId;
    internal static int _GauntletEntranceArchSpriteId;
    internal static int _GauntletEntranceLadderRoomSpriteId;

    private static LootData _LootTable;

    public static LootData LootTable {
      get {
        if (_LootTable == null)
          _LootTable = AssembleGauntletLootTable();
        return _LootTable;
      }
    }

    public static void Init()
    {
        GauntletGun.InitAllGuns(); // TODO: relocate
        TatteredNote.Init();
        SetupPrefabs();
        LoadGauntletRooms();

        // register Gauntlet entrance
        PrototypeDungeonRoom gauntletEntranceRoom = GauntletDungeon.Rooms.Find(room => room.name.Contains("gauntlet_entrance"));
        gauntletEntranceRoom.requiredInjectionData = CreateInjectionDataForGauntletGrandEntrance();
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
          baseDungeon             : GlobalDungeonData.ValidTilesets.CATHEDRALGEON,
          floorPlanBuilder        : BuildGauntletFloorPlan)
        {
          // only use 1 visual subtype for now
          dungeonMaterials = [
            new(DungeonFactory.MaterialForDungeon(GlobalDungeonData.ValidTilesets.CATHEDRALGEON, 0), 1.0f)
          ],
          // we need to tweak the Dungeon a bit after Alexandria processes it
          dungeonPostProcessor = GauntletGeonPostProcessor,
          // include this for custom floor audio (we need to prevent music from playing manually so our hook can properly loop it)
          musicEventName = "fakedummymusiceventthatdoesntexist",
          // don't show stuff on the main map in the Gauntlet
          disableMap = true,
          // don't show stuff on the mini map in the Gauntlet
          disableMinimap = true,
          // prevent the Rat from stealing items in the Gauntlet
          preventRatTheft = true,
          // disable procedural teleporter generation in the Gauntlet
          preventProceduralTeleporters = true,
          // prevent any procedural room injections from happening in the Gauntlet
          preventProceduralRoomInjections = true,
          // prevent enemies from dropping casings in the Gauntlet
          preventEnemyRewards = true,
          // prevent room clear rewards from spawning in the Gauntlet
          preventRoomClearRewards = true,
          // prevent wall mimics from spawning in the Gauntlet
          preventWallMimics = true,
          // prevent Confirmed from randomly replacing enemies
          confirmedReplacementChance = 0.0f,
        };
        RegisterCustomDungeon(dd);

        CwaffDungeons.Register(internalName: INTERNAL_NAME, floorName: FLOOR_NAME, floorMusic: "nomusic", loopPoint: 210239, rewindAmount: 182080);

        #if DEBUG
        Commands._OnDebugKeyPressed += GauntletChallengeController.OpenTreasureRoom;
        #endif
    }

    private static SharedInjectionData CreateInjectionDataForGauntletGrandEntrance()
    {
      PrototypeDungeonRoom grandEntranceRoom = Alexandria.DungeonAPI.RoomFactory.CreateEmptyRoom(64, 36);
      grandEntranceRoom.name = _GRAND_ENTRANCE_ROOM_NAME;
      grandEntranceRoom.usesProceduralDecoration = false;
      grandEntranceRoom.usesProceduralLighting = false;
      grandEntranceRoom.exitData.exits.Clear();
      grandEntranceRoom.AddPlaceable(FloorToolbox.GenerateSimplePlaceable(new GameObject().RegisterPrefab().Attach<GauntletGrandEntranceController>()));

      SharedInjectionData injector = ScriptableObject.CreateInstance<SharedInjectionData>();
      injector.UseInvalidWeightAsNoInjection = false;
      injector.ChanceToSpawnOne = 1.0f;
      injector.AttachedInjectionData = [];
      injector.InjectionData = [ new ProceduralFlowModifierData() {
        annotation = _GRAND_ENTRANCE_ROOM_NAME,
        OncePerRun = true,
        placementRules = [ProceduralFlowModifierData.FlowModifierPlacementType.NO_LINKS],
        exactRoom = grandEntranceRoom,
        IsWarpWing = true,
        prerequisites = [],
      }];
      return injector;
    }

    private static bool AbandonedRoundValidator(SpawnConditions conds)
    {
      if (CwaffRunData.Instance is not CwaffRunData crd)
        return false;
      return (!crd.wentToGauntlet) && (crd.masteryRoundAbandoned >= 0) && (GameManager.Instance.nextLevelIndex < 7); // don't spawn in Bullet Hell
    }

    private static LootData AssembleGauntletLootTable()
    {
      LootData lootData = new(){
        Common_Chance     = 0.0f,
        D_Chance          = 0.125f,
        C_Chance          = 0.2f,
        B_Chance          = 0.35f,
        A_Chance          = 0.2f,
        S_Chance          = 0.125f,
        onlyOneGunCanDrop = false,
      };

      GenericLootTable lootTable = LootUtility.CreateLootTable();

      for (int n = 0; n < 2; ++n)
      {
        GenericLootTable baseTable = (n == 0)
          ? GameManager.Instance.RewardManager.GunsLootTable
          : GameManager.Instance.RewardManager.ItemsLootTable;

        List<WeightedGameObject> pickupList = baseTable.GetCompiledCollection().elements;
        int numItems = pickupList.Count;
        for (int i = 0; i < numItems; ++i)
        {
          if (pickupList[i].gameObject is not GameObject pickupObject || pickupObject.GetComponent<PickupObject>() is not PickupObject pickup)
            continue; // make sure it's a pickup
          ItemQuality q = pickup.quality;
          if (q != ItemQuality.D && q != ItemQuality.C && q != ItemQuality.B && q != ItemQuality.A && q != ItemQuality.S)
            continue; // make sure the item is a base quality tier item
          if (pickup.encounterTrackable is not EncounterTrackable et || et.journalData is not JournalEntry je || et.SuppressInInventory || je.SuppressInAmmonomicon)
            continue; // make sure the item shows up in the ammonomicon and the inventory, and isn't some sort of secret item
          lootTable.AddItemToPool(pickup);
        }
      }

      lootData.lootTable = lootTable;

      return lootData;
    }

    private static void SetupPrefabs()
    {
        // set up facades
        // TODO: make these use more efficient methods
        _GauntletCollection = SpriteBuilder.ConstructCollection(new GameObject().RegisterPrefab(false, false, true), $"{C.MOD_NAME}_Gauntlet_Collection");
        Texture2D gauntletEntranceFacade = ResourceExtractor.GetTextureFromResource($"{C.MOD_INT_NAME}/Resources/facades/gauntlet_grand_entrance_facade_floor.png");
        _GauntletEntranceFacadeSpriteId = SpriteBuilder.AddSpriteToCollection(gauntletEntranceFacade, _GauntletCollection, "gauntlet_grand_entrance_facade_floor");
        Texture2D gauntletEntranceArch = ResourceExtractor.GetTextureFromResource($"{C.MOD_INT_NAME}/Resources/facades/gauntlet_grand_entrance_facade_archway.png");
        _GauntletEntranceArchSpriteId = SpriteBuilder.AddSpriteToCollection(gauntletEntranceArch, _GauntletCollection, "gauntlet_grand_entrance_facade_archway");
        Texture2D gauntletEntranceLadderRoom = ResourceExtractor.GetTextureFromResource($"{C.MOD_INT_NAME}/Resources/facades/gauntlet_ladder_entrance_room_facade.png");
        _GauntletEntranceLadderRoomSpriteId = SpriteBuilder.AddSpriteToCollection(gauntletEntranceLadderRoom, _GauntletCollection, "gauntlet_ladder_entrance_room_facade");

        // set up gun pedestals
        GauntletGunPedestalPrefab = Alexandria.DungeonAPI.SetupExoticObjects.Golden_Boss_Pedestal.ClonePrefab();
        UnityEngine.Object.DestroyImmediate(GauntletGunPedestalPrefab.GetComponent<RewardPedestal>());
        GauntletGunPedestalPrefab.AddComponent<GauntletPedestal>();

        // set up reward pedestals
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

        // set up entrance pedestals
        GauntletEntrancePedestalPrefab = GauntletRewardPedestalPrefab.ClonePrefab();
        GauntletEntrancePedestalPrefab.AddComponent<GauntletEntrancePedestal>();
        RewardPedestal geppReward = GauntletEntrancePedestalPrefab.GetComponent<RewardPedestal>();
        geppReward.VFX_PreSpawn = null;
        geppReward.spawnAnimName = null;
        GauntletEntrancePedestalPrefab.RegisterEasyRATPlaceable(_GAUNTLET_ENTRANCE_PEDESTAL_GUID);

        // set up fancy connector conduits
        PedestalConnectorPrefab = VFX.Create("basic_white_material", anchor: Anchor.MiddleLeft).MakeChainLightingVFX();

        // set up braizers
        GauntletBrazierPrefab = VFX.Create("gauntlet_brazier", fps: 8, emissivePower: 40f, useBetterEmission: true, emissiveColour: Color.white, anchor: Anchor.LowerLeft);
        GauntletBrazierPrefab.AutoRigidBody(height: 0.5f);
        tk2dSprite brazierSprite = GauntletBrazierPrefab.GetComponent<tk2dSprite>();
        brazierSprite.HeightOffGround = -1.0f; // NOTE: switching from mid center to low left breaks z depth, so we need to adjust the Z depth here
        GauntletBrazierPrefab.RegisterEasyRATPlaceable("gauntlet_brazier");
        GauntletDimBrazierPrefab = GauntletBrazierPrefab.ClonePrefab(); // make a dim clone that doesn't have the fancy lights
        GauntletBrazierPrefab.AddComponent<LightFlickerer>().Setup(minRadius: 11.5f, maxRadius: 12f, minBrightness: 2.85f, maxBrightness: 3f, flickerTime: 0.25f);
        GauntletBrazierColoredPrefabs = new GameObject[9];
        for (int i = 1; i < 8; ++i)
        {
          GameObject coloredBrazier = GauntletBrazierPrefab.ClonePrefab();
          tk2dSprite coloredBrazierSprite = coloredBrazier.GetComponent<tk2dSprite>();
          Color overrideColor = GauntletPathData.Data[i].conduitColor;
          coloredBrazierSprite.renderer.material.SetColor("_OverrideColor", overrideColor);
          EasyLight.Create(pos: coloredBrazier.transform.position + new Vector3(1.0f, 1.0f, 0.0f), parent: coloredBrazier.transform, color: overrideColor, radius: 12f, brightness: 3f);
          GauntletBrazierColoredPrefabs[i] = coloredBrazier;
        }
        // adjust the light for the white brazier prefab at the end
        EasyLight.Create(pos: GauntletBrazierPrefab.transform.position + new Vector3(1.0f, 1.0f, 0.0f), parent: GauntletBrazierPrefab.transform, color: Color.white, radius: 9f, brightness: 2f);
        UnityEngine.Object.Destroy(GauntletBrazierPrefab.GetComponent<LightFlickerer>());
    }

    public class LightFlickerer : MonoBehaviour
    {
      public float minRadius;
      public float maxRadius;
      public float minBrightness;
      public float maxBrightness;
      public float flickerTime;

      private EasyLight _light;

      public void Setup(float minRadius, float maxRadius, float minBrightness, float maxBrightness, float flickerTime)
      {
        this.minRadius = minRadius;
        this.maxRadius = maxRadius;
        this.minBrightness = minBrightness;
        this.maxBrightness = maxBrightness;
        this.flickerTime = flickerTime;
      }

      private void Start()
      {
        this._light = base.gameObject.GetComponentInChildren<EasyLight>();
      }

      private void Update()
      {
        if (!this._light)
          return;
        float t = Mathf.Abs(Mathf.Sin(BraveTime.ScaledTimeSinceStartup * (Mathf.PI / flickerTime)));
        this._light.SetRadius(this.minRadius + (this.maxRadius - this.minRadius) * t);
        this._light.SetBrightness(this.minBrightness + (this.maxBrightness - this.minBrightness) * t);
      }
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
          room.name = resourceName.Substring(gauntletPos + 1, resourceName.IndexOf(".newroom") - gauntletPos - 1);
          bool added = false;
          for (int i = 0; i < PathNames.Count; ++i)
          {
            if (!resourceName.Contains(PathNames[i]))
              continue;
            // Lazy.DebugConsoleLog($"added {PathNames[i]} room {room.name}");
            PathRooms[i].Add(room);
            added = true;
            break;
          }
          if (added)
            continue;
          Rooms.Add(room);
          // Lazy.DebugConsoleLog($"added miscellaneous gauntlet room {room.name}");
        }
        for (int i = 0; i < PathNames.Count; ++i)
        {
          PathRooms[i].Sort((a, b) => a.name.CompareTo(b.name));
          #if DEBUG
          // PathRooms[i].Reverse(); // makes it easier to test later rooms
          #endif
        }
    }

    private static void BuildGauntletFloorPlan(FloorPlanner fp)
    {
      // basic setup
      fp
      #if DEBUG
        // .SetDebugLevel(1) // NOTE: 0 is off, 3 is max. warnings and errors are always printed regardless of debug level
      #endif
        .UsingCollection(VFX.Collection)
        // .DontUnifyMaterials() // NOTE: only call DontUnifyMaterials() if the materials on your tiles are already set up exactly how you want them and they shouldn't be merged
        // .SelectVisualSubtypes()
        .SetCarpetIsMainFloor(false)
        .SetBigFloorDensity(0.05f)

      // floors (absolutely mandatory, floors will not load without at least one valid floor tile)
        .AddFloor("gauntlet_floor_a_001") // NOTE: floor variant placement is limited to 3 visual subtypes, so attempting to add a floor to more than 3 DungeonMaterials will not work as intended
        .AddFloor("gauntlet_floor_b_001")
        .AddFloor("gauntlet_floor_c_001")
        .AddFloor("gauntlet_floor_d_001")

      // walls (mandatory)
        .AddWallTop("gauntlet_wall_top_a")
        .AddWallTop("gauntlet_wall_top_b")
        .AddWallBottom("gauntlet_wall_bottom_a")
        .AddWallBottom("gauntlet_wall_bottom_b")
        .AddWallEdgeTopLeft("gauntlet_wall_edge_top_left")
        .AddWallEdgeTopRight("gauntlet_wall_edge_top_right")
        .AddWallEdgeBottomLeft("gauntlet_wall_edge_bottom_left")
        .AddWallEdgeBottomRight("gauntlet_wall_edge_bottom_right")
        .AddWallBottom("gauntlet_wall_bottom_c_001", new(){ // NOTE: neighbors only work for face walls, apparently
          animFrames          = ["gauntlet_wall_bottom_c_002", "gauntlet_wall_bottom_c_003", "gauntlet_wall_bottom_c_004"],
          fps                 = 8.0f,
          neighborN           = "gauntlet_wall_top_c_001",
          neighborNAnimFrames = ["gauntlet_wall_top_c_002", "gauntlet_wall_top_c_003", "gauntlet_wall_top_c_004"],
          loopType            = SimpleTilesetAnimationSequence.TilesetSequencePlayStyle.SIMPLE_LOOP,
          loopDelayMin        = 0.0f,
          loopDelayMax        = 0.1f,
          randomStartFrame    = true,
          weight              = 0.25f,
        })

      // ceilings (mandatory)
        .AddCeilingCenter("gauntlet_ceiling_center")
        .AddCeilingBottom("gauntlet_ceiling_bottom")
        .AddCeilingLeft("gauntlet_ceiling_left")
        .AddCeilingRight("gauntlet_ceiling_right")
        .AddCeilingTop("gauntlet_ceiling_top")
        .AddCeilingJunction("gauntlet_ceiling_junction")
        .AddCeilingJointTopLeft("gauntlet_ceiling_joint_top_left")
        .AddCeilingJointTopRight("gauntlet_ceiling_joint_top_right")
        .AddCeilingJointBottomLeft("gauntlet_ceiling_joint_bottom_left")
        .AddCeilingJointBottomRight("gauntlet_ceiling_joint_bottom_right")
        .AddCeilingBottomLeft("gauntlet_ceiling_bottom_left")
        .AddCeilingBottomRight("gauntlet_ceiling_bottom_right")
        .AddCeilingTopLeft("gauntlet_ceiling_top_left")
        .AddCeilingTopRight("gauntlet_ceiling_top_right")
        .AddCeilingInnerBottomLeft("gauntlet_ceiling_inner_bottom_left")
        .AddCeilingInnerBottomRight("gauntlet_ceiling_inner_bottom_right")
        .AddCeilingInnerTopLeft("gauntlet_ceiling_inner_topleft")
        .AddCeilingInnerTopRight("gauntlet_ceiling_inner_topright")
        .AddCeilingInnerRight("gauntlet_ceiling_inner_right")
        .AddCeilingInnerLeft("gauntlet_ceiling_inner_left")
        .AddCeilingInnerTop("gauntlet_ceiling_inner_top")
        .AddCeilingInnerBottom("gauntlet_ceiling_inner_bottom")
        .AddCeilingTeeRight("gauntlet_ceiling_tee_right")
        .AddCeilingTeeLeft("gauntlet_ceiling_tee_left")
        .AddCeilingTeeTop("gauntlet_ceiling_tee_top")
        .AddCeilingTeeBottom("gauntlet_ceiling_tee_bottom")
        .AddCeilingRightAndTopLeft("gauntlet_ceiling_right_and_top_left")
        .AddCeilingRightAndBottomLeft("gauntlet_ceiling_right_and_bottom_left")
        .AddCeilingLeftAndTopRight("gauntlet_ceiling_left_and_top_right")
        .AddCeilingLeftAndBottomRight("gauntlet_ceiling_left_and_bottom_right")
        .AddCeilingTopAndBottomLeft("gauntlet_ceiling_top_and_bottom_left")
        .AddCeilingTopAndBottomRight("gauntlet_ceiling_top_and_bottom_right")
        .AddCeilingBottomAndTopLeft("gauntlet_ceiling_bottom_and_top_left")
        .AddCeilingBottomAndTopRight("gauntlet_ceiling_bottom_and_top_right")
        .AddCeilingDiagonalBottomLeft("gauntlet_ceiling_diagonal_bottom_left")
        .AddCeilingDiagonalTopLeft("gauntlet_ceiling_diagonal_top_left")
        .AddCeilingAllSides("gauntlet_ceiling_all_sides")
        .AddCeilingCapLeft("gauntlet_ceiling_cap_left")
        .AddCeilingCapRight("gauntlet_ceiling_cap_right")
        .AddCeilingCapTop("gauntlet_ceiling_cap_top")
        .AddCeilingCapBottom("gauntlet_ceiling_cap_bottom")
        .AddCeilingHorizontal("gauntlet_ceiling_horizontal")
        .AddCeilingVertical("gauntlet_ceiling_vertical")

      // pits (mandatory unless your floor doesn't have pits)
        .AddPitWallHighAll("gauntlet_pit_wall_high")
        .AddPitWallLow("gauntlet_pit_floor_low_a")
        .AddPitFloorHigh("gauntlet_pit_floor_low_a")
        .AddPitFloorLow("gauntlet_pit_floor_low_a")
        .AddPitWallLow("gauntlet_pit_floor_low_b")
        .AddPitFloorHigh("gauntlet_pit_floor_low_b")
        .AddPitFloorLow("gauntlet_pit_floor_low_b")
        .AddPitWallLow("gauntlet_pit_floor_low_c")
        .AddPitFloorHigh("gauntlet_pit_floor_low_c")
        .AddPitFloorLow("gauntlet_pit_floor_low_c")
        .AddPitWallLow("gauntlet_pit_floor_low_d")
        .AddPitFloorHigh("gauntlet_pit_floor_low_d")
        .AddPitFloorLow("gauntlet_pit_floor_low_d")

      // face walls (optional)
        .CreateNewFaceWall()
          .AddFaceWallTop("gauntlet_wall_top_a")
          .AddFaceWallBottom("gauntlet_wall_bottom_a")

      // big floor patterns (3x3 if corners are defined, 2x2 otherwise, optional)
        .CreateNewBigFloor()
          .AddBigFloorTopRight("gauntlet_big_floor_top_right_a")
          .AddBigFloorTopLeft("gauntlet_big_floor_top_left_a")
          .AddBigFloorBottomRight("gauntlet_big_floor_bottom_right_a")
          .AddBigFloorBottomLeft("gauntlet_big_floor_bottom_left_a")
        .CreateNewBigFloor()
          .AddBigFloorTopRight("gauntlet_big_floor_top_right_b")
          .AddBigFloorTopLeft("gauntlet_big_floor_top_left_b")
          .AddBigFloorBottomRight("gauntlet_big_floor_bottom_right_b")
          .AddBigFloorBottomLeft("gauntlet_big_floor_bottom_left_b")

      // floor borders (optional)
        .AddFloorBorderRight("gauntlet_floor_border_right")
        .AddFloorBorderLeft("gauntlet_floor_border_left")
        .AddFloorBorderTop("gauntlet_floor_border_top")
        .AddFloorBorderBottom("gauntlet_floor_border_bottom")
        .AddFloorBorderTopRight("gauntlet_floor_border_top_right")
        .AddFloorBorderTopLeft("gauntlet_floor_border_top_left")
        .AddFloorBorderBottomRight("gauntlet_floor_border_bottom_right")
        .AddFloorBorderBottomLeft("gauntlet_floor_border_bottom_left")
        .AddFloorBorderInnerTopRight("gauntlet_floor_border_inner_top_right")
        .AddFloorBorderInnerTopLeft("gauntlet_floor_border_inner_top_left")
        .AddFloorBorderInnerBottomRight("gauntlet_floor_border_inner_bottom_right")
        .AddFloorBorderInnerBottomLeft("gauntlet_floor_border_inner_bottom_left")

      // pit borders (optional)
        .AddPitBorderRight("gauntlet_floor_border_right")
        .AddPitBorderLeft("gauntlet_floor_border_left")
        .AddPitBorderTop("gauntlet_floor_border_top")
        .AddPitBorderBottom("gauntlet_floor_border_bottom")
        .AddPitBorderTopRight("gauntlet_floor_border_top_right")
        .AddPitBorderTopLeft("gauntlet_floor_border_top_left")
        .AddPitBorderBottomRight("gauntlet_floor_border_bottom_right")
        .AddPitBorderBottomLeft("gauntlet_floor_border_bottom_left")
        .AddPitBorderInnerTopRight("gauntlet_floor_border_inner_top_right")
        .AddPitBorderInnerTopLeft("gauntlet_floor_border_inner_top_left")
        .AddPitBorderInnerBottomRight("gauntlet_floor_border_inner_bottom_right")
        .AddPitBorderInnerBottomLeft("gauntlet_floor_border_inner_bottom_left")

      // // pit liners (internal borders, optional)
      //   .AddPitLinerRight("gauntlet_pit_border_right")
      //   .AddPitLinerLeft("gauntlet_pit_border_left")
      //   .AddPitLinerTop("gauntlet_pit_border_top")
      //   .AddPitLinerBottom("gauntlet_pit_border_bottom")
      //   .AddPitLinerTopRight("gauntlet_pit_border_top_right")
      //   .AddPitLinerTopLeft("gauntlet_pit_border_top_left")
      //   .AddPitLinerBottomRight("gauntlet_pit_border_bottom_right")
      //   .AddPitLinerBottomLeft("gauntlet_pit_border_bottom_left")
      //   .AddPitLinerInnerTopRight("gauntlet_pit_border_inner_top_right")
      //   .AddPitLinerInnerTopLeft("gauntlet_pit_border_inner_top_left")
      //   .AddPitLinerInnerBottomRight("gauntlet_pit_border_inner_bottom_right")
      //   .AddPitLinerInnerBottomLeft("gauntlet_pit_border_inner_bottom_left")

      // // carpets (optional)
      //   .CreateNewCarpet()
      //     .AddCarpetCenter("placeholder_carpet")
      //     .AddCarpetRight("placeholder_right_floor_border")
      //     .AddCarpetLeft("placeholder_left_floor_border")
      //     .AddCarpetTop("placeholder_top_floor_border")
      //     .AddCarpetBottom("placeholder_bottom_floor_border")
      //     .AddCarpetTopRight("placeholder_top_right_floor_border")
      //     .AddCarpetTopLeft("placeholder_top_left_floor_border")
      //     .AddCarpetBottomRight("placeholder_bottom_right_floor_border")
      //     .AddCarpetBottomLeft("placeholder_bottom_left_floor_border")
      //     .AddCarpetInnerTopRight("placeholder_top_right_floor_inner_border")
      //     .AddCarpetInnerTopLeft("placeholder_top_left_floor_inner_border")
      //     .AddCarpetInnerBottomRight("placeholder_bottom_right_floor_inner_border")
      //     .AddCarpetInnerBottomLeft("placeholder_bottom_left_floor_inner_border")

      // NOTE: define corners for 2x2 patterns, edges and center for 3x3 patterns
        // .AddCenterFloorPattern("gauntlet_center_floor_pattern_a_001")
        // .AddRightFloorPattern("gauntlet_right_floor_pattern_a_001")
        // .AddLeftFloorPattern("gauntlet_left_floor_pattern_a_001")
        // .AddTopFloorPattern("gauntlet_top_floor_pattern_a_001")
        // .AddBottomFloorPattern("gauntlet_bottom_floor_pattern_a_001")

      // unused / broken stuff
        // .RawAddTile("gauntlet_floor_d_001", dm => dm.roomCeilingBorderGrid.centerIndices) // TODO: example usage, not necessary at the moment
        // .AddTopDualFaceEdgeWall("gauntlet_top_dual_face_edge_wall_a_001") // TODO: apparently it's impossible to have a unique face wall with no walls on either side
        // .AddWallBottomBoth("gauntlet_bottom_wall_a_001") // TODO: doesn't do anything at the moment
        // .AddWallBottomLeft("gauntlet_bottom_wall_a_001") // TODO: doesn't do anything at the moment
        // .AddWallBottomRight("gauntlet_bottom_wall_a_001") // TODO: doesn't do anything at the moment
        ;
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

        // NOTE: load reward pools during floor load to account for all modded items
        var ensureLootTableLoaded = LootTable;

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
          // Lazy.DebugConsoleLog($"assembling {rooms.Count} rooms for path of {GauntletDungeon.PathNames[i]}");

          DungeonPlaceable coloredBrazierPlaceable = FloorToolbox.GenerateSimplePlaceable(GauntletDungeon.GauntletBrazierColoredPrefabs[i], 2, 2);

          PrototypeDungeonRoom pathStartRoom = CreateEmptyNorthboundRoom(12, 12);
            pathStartRoom.name = $"gauntlet_path_start_{i}";
            pathStartRoom.AddPlaceable(coloredBrazierPlaceable, offset: new Vector2(-3.0f, 4.0f));
            pathStartRoom.AddPlaceable(coloredBrazierPlaceable, offset: new Vector2(1.0f, 4.0f));

          DungeonFlowNode pathStart = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.CONNECTOR,
            overrideExactRoom  : pathStartRoom);

          PrototypeDungeonRoom pathEndRoom = CreateEmptyNorthboundRoom(24, 24);
            pathEndRoom.name = $"gauntlet_path_end_{i}";
            pathEndRoom.AddPlaceable(coloredBrazierPlaceable, offset: new Vector2(-3.0f, -12.0f));
            pathEndRoom.AddPlaceable(coloredBrazierPlaceable, offset: new Vector2(1.0f, -12.0f));

          DungeonFlowNode pathEnd = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.CONNECTOR,
            overrideExactRoom  : pathEndRoom);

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
                p.targetRoom = pathStartRoom.name;
                p.index = i;
              })
            ), offset: (((i + 2) % 8) * 45f).ToVector(HUB_PEDESTAL_RADIUS) + new Vector2(PEDESTAL_FUDGE_PLACEMENT_OFFSET, 0f)
          );
          pathEndRoom.AddPlaceable(
            FloorToolbox.GenerateSimplePlaceable(
              GauntletDungeon.GauntletGunPedestalPrefab.ClonePrefab().Attach<GauntletPedestal>(p => {
                p.targetRoom = warpHub.overrideExactRoom.name;
                p.index = i;
              })
            ), offset: new Vector2(PEDESTAL_FUDGE_PLACEMENT_OFFSET, 3f)
          );
        }

        PrototypeDungeonRoom treasureRoom = GauntletDungeon.Rooms.Find(room => room.name.Contains("gauntlet_treasure_room"));
        DungeonFlowNode treasureRoomNode = flow.CreateNode(
          roomCategory       : PrototypeDungeonRoom.RoomCategory.SECRET,
          overrideExactRoom  : treasureRoom);
        flow.AddNodeToFlow(treasureRoomNode, warpHub);

        flow.FirstNode = warpHub;

        return flow;
    }
}

/// <summary>Temporary patch to instantly load into gauntlet from main menu for tileset testing</summary>
// [HarmonyPatch(typeof(GameManager), nameof(GameManager.LoadNextLevel))]
// internal static class EasyGauntletPatch
// {
//     private static bool _FirstLoad = true;

//     private static void Prefix(GameManager __instance)
//     {
//       if (!_FirstLoad)
//         return;
//       _FirstLoad = false;
//       __instance.InjectedLevelName = GauntletDungeon.INTERNAL_NAME;
//     }
// }
