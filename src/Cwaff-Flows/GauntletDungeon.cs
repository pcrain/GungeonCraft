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
    public static List<PrototypeDungeonRoom> Rooms = new();
    public static List<List<PrototypeDungeonRoom>> PathRooms = new();
    public static List<string> PathNames = new();

    private static tk2dSpriteCollectionData _GauntletCollection;
    private static int _GauntletEntranceFacadeSpriteId;
    private static int _GauntletEntranceArchSpriteId;

    public static void Init()
    {
        GauntletGun.InitAllGuns(); // TODO: relocate
        SetupPrefabs();
        LoadGauntletRooms();

        // register Gauntlet entrance
        // TODO: make these use more efficient methods
        _GauntletCollection = SpriteBuilder.ConstructCollection(new GameObject().RegisterPrefab(false, false, true), $"{C.MOD_NAME}_Gauntlet_Collection");
        Texture2D gauntletEntranceFacade = ResourceExtractor.GetTextureFromResource($"{C.MOD_INT_NAME}/Resources/gauntlet_grand_entrance_facade_floor.png");
        _GauntletEntranceFacadeSpriteId = SpriteBuilder.AddSpriteToCollection(gauntletEntranceFacade, _GauntletCollection, "gauntlet_grand_entrance_facade_floor");
        Texture2D gauntletEntranceArch = ResourceExtractor.GetTextureFromResource($"{C.MOD_INT_NAME}/Resources/gauntlet_grand_entrance_facade_archway.png");
        _GauntletEntranceArchSpriteId = SpriteBuilder.AddSpriteToCollection(gauntletEntranceArch, _GauntletCollection, "gauntlet_grand_entrance_facade_archway");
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
        };
        RegisterCustomDungeon(dd);

        CwaffDungeons.Register(internalName: INTERNAL_NAME, floorName: FLOOR_NAME, floorMusic: "nomusic", loopPoint: 210239, rewindAmount: 182080);
    }

    internal class GauntletGrandEntranceController : MonoBehaviour
    {
      private const float _ARCH_OFFSET = 18.0f - 0.5f; // 18 tiles above bottom, 0.5 tiles for the stairs to join up

      internal static Vector2 _RoomWarpPoint;
      internal static List<Material> _ShaderMats;

      internal static void UpdateShaders(float count, float spacing, float width, float speed, float strength, float sentitivity)
      {
        foreach (Material mat in _ShaderMats)
        {
          mat.SetFloat("_StrobeCount",   count);
          mat.SetFloat("_StrobeSpacing", spacing);
          mat.SetFloat("_StrobeWidth",   width);
          mat.SetFloat("_StrobeSpeed",   speed);
          mat.SetFloat("_Strength",      strength);
          mat.SetFloat("_Sensitivity",   sentitivity);
        }
      }

      private void Start()
      {
        RoomHandler room = base.transform.position.GetAbsoluteRoom();
        if (room == null)
          return;

        _RoomWarpPoint = new Vector2(room.area.UnitCenter.x, room.area.UnitBottom + 2f);
        Lazy.DebugConsoleLog($"GauntletGrandEntranceController spawned at {_RoomWarpPoint} in room {(room.GetRoomName() ?? "none")}");

        tk2dSprite sprite = new GameObject().AddComponent<tk2dSprite>();
        sprite.SetSprite(_GauntletCollection, _GauntletEntranceFacadeSpriteId);
        sprite.PlaceAtPositionByAnchor(new Vector2(_RoomWarpPoint.x, room.area.UnitBottom), Anchor.LowerCenter);
        // sprite.UpdateZDepth();
        sprite.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
        sprite.UpdateZDepth();
        sprite.usesOverrideMaterial = true;
        sprite.renderer.material.shader = CwaffShaders.GauntletEntranceStrobeShader;

        float archY = room.area.UnitBottom + _ARCH_OFFSET;

        tk2dSprite sprite2 = new GameObject().AddComponent<tk2dSprite>();
        sprite2.IsPerpendicular = true;
        sprite2.SetSprite(_GauntletCollection, _GauntletEntranceArchSpriteId);
        sprite2.PlaceAtPositionByAnchor(new Vector2(_RoomWarpPoint.x, archY), Anchor.LowerCenter);
        sprite2.HeightOffGround = -20.0f;
        // sprite2.UpdateZDepth();
        sprite2.gameObject.SetLayerRecursively(LayerMask.NameToLayer("FG_Critical"));
        sprite2.UpdateZDepth();
        sprite2.usesOverrideMaterial = true;
        sprite2.renderer.material.shader = CwaffShaders.GauntletEntranceStrobeShader;

        _ShaderMats = [sprite.renderer.material, sprite2.renderer.material];
        foreach (Material mat in _ShaderMats)
        {
          mat.SetFloat("_StrobeCount", 0.5f);
          mat.SetFloat("_StrobeSpacing", 0.75f);
          mat.SetFloat("_StrobeWidth", 1.0f);
          mat.SetFloat("_StrobeSpeed", 2.0f);
          mat.SetFloat("_Strength", 2.0f);
          mat.SetFloat("_Sensitivity", 0.1f);
        }

        float floorLeft = _RoomWarpPoint.x - 6.0f;
        float floorRight = _RoomWarpPoint.x + 6.0f;
        float roomBottom = room.area.UnitBottom;
        Lazy.PlaceInvisibleWall(bottomLeft: new Vector2(floorLeft,  archY), topRight: new Vector2(floorRight, archY + 1.0f));
        Lazy.PlaceInvisibleWall(bottomLeft: new Vector2(floorLeft - 1f,  roomBottom), topRight: new Vector2(floorLeft, archY));
        Lazy.PlaceInvisibleWall(bottomLeft: new Vector2(floorRight,  roomBottom), topRight: new Vector2(floorRight + 1.0f, archY));
      }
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
      injector.PreventInjectionOfFailedPrerequisites = false;
      injector.IsNPCCell = false;
      injector.IgnoreUnmetPrerequisiteEntries = false;
      injector.OnlyOne = false;
      injector.ChanceToSpawnOne = 1.0f;
      injector.AttachedInjectionData = [];
      injector.InjectionData = [ new ProceduralFlowModifierData() {
        annotation = _GRAND_ENTRANCE_ROOM_NAME,
        DEBUG_FORCE_SPAWN = false,
        OncePerRun = true,
        placementRules = [ProceduralFlowModifierData.FlowModifierPlacementType.NO_LINKS],
        roomTable = null,
        exactRoom = grandEntranceRoom,
        IsWarpWing = true,
        RequiresMasteryToken = false,
        chanceToLock = 0.0f,
        selectionWeight = 1.0f,
        chanceToSpawn = 1.0f,
        RequiredValidPlaceable = null,
        prerequisites = [],
        CanBeForcedSecret = true,
        RandomNodeChildMinDistanceFromEntrance = 0,
        exactSecondaryRoom = null,
        framedCombatNodes = 0,
      }];
      return injector;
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
