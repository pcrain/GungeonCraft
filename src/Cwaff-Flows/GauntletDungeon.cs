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
          PathRooms[i].Reverse(); // makes it easier to test later rooms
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
        dungeon.sharedSettingsPrefab = CatacombsPrefab.sharedSettingsPrefab;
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
          List<PrototypeDungeonRoom> rooms = GauntletDungeon.PathRooms[i];
          Lazy.DebugConsoleLog($"assembling {rooms.Count} rooms for path of {GauntletDungeon.PathNames[i]}");

          PrototypeDungeonRoom emptyPathStartRoom = CreateEmptyNorthboundRoom(12, 12);
            emptyPathStartRoom.name = $"gauntlet_path_start_{i}";

          DungeonFlowNode pathStart = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.CONNECTOR,
            overrideExactRoom  : emptyPathStartRoom);

          PrototypeDungeonRoom emptyPathEndRoom = CreateEmptyNorthboundRoom(12, 12);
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
            ), offset: (((i + 2) % 8) * 45f).ToVector(12f) + new Vector2(-1f, 0f)
          );
          emptyPathEndRoom.AddPlaceable(
            FloorToolbox.GenerateSimplePlaceable(
              GauntletDungeon.GauntletPedestalPrefab.ClonePrefab().Attach<GauntletPedestal>(p => {
                p.targetRoom = warpHub.overrideExactRoom.name;
                p.index = i;
              })
            ), offset: new Vector2(-1f, 3f)
          );
        }
        flow.FirstNode = warpHub;

        return flow;
    }
}

public class GauntletPedestal : MonoBehaviour, IPlayerInteractable
{
    private static Material _ScreenTransitionMaterial = null;
    private static bool _InteractedWithAnyPedestals = false;

    public string targetRoom;
    public int index;

    private RoomHandler _room;
    private SpeculativeRigidbody _body;
    private tk2dSprite _sprite;
    private tk2dSprite _gunSprite;
    private tk2dSprite _conduitSprite;
    private Vector2 _baseContentsPosition;
    private bool _isInMainHub;
    private GauntletPathData _gpd;
    private GauntletPedestal _pairedPedestal;

    private void Start()
    {
      const float _BASE_SCALE = 0.1f;

      // reset for new floor
      _InteractedWithAnyPedestals = false;

      this._body = base.gameObject.GetComponent<SpeculativeRigidbody>();
      this._sprite = base.gameObject.GetComponent<tk2dSprite>();
      this._baseContentsPosition = this._sprite.WorldTopCenter.Quantize(C.PIXEL_SIZE);
      this._room = this._baseContentsPosition.GetAbsoluteRoom();

      this._isInMainHub = !this.targetRoom.Contains("hub");

      this._gpd = GauntletPathData.Data[this.index];

      this._gunSprite = Lazy.SpriteObject(VFX.Collection, VFX.Collection.GetSpriteIdByName("gun_ferocity"));
      this._gunSprite.gameObject.transform.position = this._baseContentsPosition;
      this._gunSprite.gameObject.transform.parent = base.transform;
      this._gunSprite.HeightOffGround = 8f;
      this.ActivateConduit(!this._isInMainHub);

      if (this._isInMainHub)
      {
        const float CENTER_OFFSET = 2.0f;
        this._conduitSprite = Lazy.SpriteObject(VFX.Collection, VFX.Collection.GetSpriteIdByName("conduit"));
        this._conduitSprite.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
        Vector2 startPos = this._room.area.Center;
        Vector2 endPos = this._sprite.WorldCenter;
        Vector2 delta = endPos - startPos;
        float angle = delta.ToAngle();
        startPos += angle.ToVector(CENTER_OFFSET);
        float scale = (delta.magnitude - CENTER_OFFSET) / 16.0f;
        this._conduitSprite.transform.eulerAngles = new(0.0f, 0.0f, angle);
        this._conduitSprite.transform.localScale = new(scale, scale, 1.0f);
        this._conduitSprite.PlaceAtRotatedPositionByAnchor(startPos, Anchor.MiddleLeft);
        this._conduitSprite.usesOverrideMaterial = true;
        Color emissiveColor = this._gpd.conduitColor;
        Color baseColor = new Color(_BASE_SCALE * emissiveColor.r, _BASE_SCALE * emissiveColor.g, _BASE_SCALE * emissiveColor.b);
        Material mat = this._conduitSprite.renderer.material;
        mat.shader = CwaffShaders.ConduitShader;
        mat.SetTexture("_NoiseTex", CwaffShaders.NoiseTexture);
        mat.SetColor("_EmissiveColor", emissiveColor);
        mat.SetColor("_BaseColor", baseColor);
        mat.SetFloat("_AmpStrength", 25.0f);
        mat.SetFloat("_TimeOffset", this.index * 0.1f);
        mat.SetFloat("_EmissionStrength", 0.0f);
      }

      List<GauntletPedestal> unpairedPedestals = GauntletChallengeController.Instance._unpairedPedestals;
      if (unpairedPedestals.Find(p => p.index == this.index) is GauntletPedestal match)
      {
        this._pairedPedestal = match;
        match._pairedPedestal = this;
        unpairedPedestals.Remove(match);
      }
      else
        unpairedPedestals.Add(this);
    }

    private void ActivateConduit(bool visible)
    {
      this._gunSprite.SetUpConduitGunShaders(visible,
        accentColor: GauntletPathData.Data[(int)GauntletPath.FEROCITY].color, conduitColor: this._gpd.conduitColor, timeOffset: this.index * 0.1f);
      if (visible)
      {
        this._gunSprite.IsPerpendicular = true;
        SpriteOutlineManager.AddOutlineToSprite(this._gunSprite, Color.black, zOffset: 0.1f);
      }
      if (visible && this._conduitSprite)
      {
        Material mat = this._conduitSprite.renderer.material;
        mat.SetFloat("_EmissionStrength", 10.0f);
      }
    }

    private void MarkPathCompleted()
    {
      this.ActivateConduit(true);
      this._room.DeregisterInteractable(this);
    }

    private void Update()
    {
      float y = (0.125f * Mathf.Sin(4.0f * BraveTime.ScaledTimeSinceStartup)).Quantize(C.PIXEL_SIZE);
      this._gunSprite.PlaceAtPositionByAnchor(this._baseContentsPosition + new Vector2(0.0f, y), Anchor.LowerCenter);
      this._gunSprite.m_transform.position = this._gunSprite.m_transform.position.Quantize(C.PIXEL_SIZE);
      this._gunSprite.UpdateZDepth();
    }

    private static void StartMusic()
    {
      GameManager.Instance.DungeonMusicController.LoopMusic(musicName: "gauntlet_music",
        loopPoint: 155970, rewindAmount: (155970 - 5570));
    }

    public void Interact(PlayerController interactor)
    {
      foreach (RoomHandler room in GameManager.Instance.Dungeon.data.rooms)
      {
        if (room.GetRoomName() != this.targetRoom)
          continue;
        if (!this._isInMainHub && this._pairedPedestal)
          this._pairedPedestal.MarkPathCompleted();
        interactor.StartCoroutine(DoFancyWarp(interactor, room.area.Center + new Vector2(-0.75f, 0.0f)));
        return;
      }
      Lazy.DebugConsoleLog($"could not find warp target");
    }

    private IEnumerator DoFancyWarp(PlayerController interactor, Vector2 destination)
    {
      const float WARP_TIME = 0.85f;

      GauntletChallengeController.Instance.EndChallenge();

      interactor.SetInputOverride("gauntlet_warp");
      if (!_ScreenTransitionMaterial)
        _ScreenTransitionMaterial = new Material(CwaffShaders.ScreenWiggleShader);
      if (Pixelator.HasInstance)
          Pixelator.Instance.RegisterAdditionalRenderPass(_ScreenTransitionMaterial);
      _ScreenTransitionMaterial.SetFloat("_Speed", 100.0f);
      _ScreenTransitionMaterial.SetFloat("_Tearing", 0.0f);
      _ScreenTransitionMaterial.SetFloat("_Distortion", 0.0f);
      interactor.gameObject.Play("gauntlet_warp_sound");

      bool didWarp = false;
      for (float elapsed = 0f; elapsed < WARP_TIME; elapsed += BraveTime.DeltaTime)
      {
          float percentDone = elapsed / WARP_TIME;
          if (percentDone < 0.5f)
          {
            percentDone *= 2f;
          }
          else
          {
            if (!didWarp)
            {
              didWarp = true;
              interactor.WarpToPoint(destination);
              if (!_InteractedWithAnyPedestals)
              {
                StartMusic();
                _InteractedWithAnyPedestals = true;
              }
            }
            percentDone *= (1f - percentDone) * 2f;
          }
          float ease = Ease.InOutQuad(percentDone);
          _ScreenTransitionMaterial.SetFloat("_Amplitude", 0.5f * ease);
          yield return null;
      }
      if (Pixelator.HasInstance)
          Pixelator.Instance.DeregisterAdditionalRenderPass(_ScreenTransitionMaterial);
      interactor.ClearInputOverride("gauntlet_warp");

      if (this._isInMainHub)
      {
        GauntletChallengeController.Instance.BeginChallenge(this._gpd.path);
        FloorToolbox.ShowCustomLevelName($"Path of {this._gpd.pathName}", this._gpd.pathSubtitle);
      }
      yield break;
    }

    public void OnEnteredRange(PlayerController interactor)
    {
      SpriteOutlineManager.AddOutlineToSprite(this._sprite, Color.white, 1f);
      this._sprite.UpdateZDepth();
    }

    public void OnExitRange(PlayerController interactor)
    {
      SpriteOutlineManager.AddOutlineToSprite(this._sprite, Color.black, 1f);
    }

    public string GetAnimationState(PlayerController interactor, out bool shouldBeFlipped)
    {
      shouldBeFlipped = false;
      return string.Empty;
    }

    public float GetDistanceToPoint(Vector2 point)
    {
      if (!this._body)
        return 999f;
      return Vector2.Distance(point, point.ClosestPointOnCollider(this._body.PrimaryPixelCollider));
    }

    public float GetOverrideMaxDistance() => 2f;
}

public enum GauntletPath
{
  NONE,
  DEXTERITY,
  TEMERITY,
  FEROCITY,
  TENACITY,
  DUPLICITY,
  ALACRITY,
  ACUITY,
}

public class GauntletPathData
{
  public static readonly List<GauntletPathData> Data = [
    /*         */ new(GauntletPath.NONE,      "???",                         Lazy.IntColor(255, 255, 255)),
    /* pink    */ new(GauntletPath.DEXTERITY, "Watch Every Step",            Lazy.IntColor(255, 160, 192)),
    /* red     */ new(GauntletPath.TEMERITY,  "Look Death in the Eyes",      Lazy.IntColor(255,   0,   0), Lazy.IntColor(255,  24,  40)),
    /* orange  */ new(GauntletPath.FEROCITY,  "Hold Nothing Back",           Lazy.IntColor(255,  90,   0)),
    /* yellow  */ new(GauntletPath.TENACITY,  "Make Every Shot Count",       Lazy.IntColor(255, 191,   0), Lazy.IntColor(255, 191,  32)),
    /* green   */ new(GauntletPath.DUPLICITY, "Trust Instincts, Not Senses", Lazy.IntColor( 80, 255,  60)),
    /* blue    */ new(GauntletPath.ALACRITY,  "Waste Not a Second",          Lazy.IntColor( 57, 202, 219)),
    /* purple  */ new(GauntletPath.ACUITY,    "Let Memory Guide You",        Lazy.IntColor( 92,  92, 255)),
  ];

  public GauntletPath path;
  public string pathName;
  public string pathSubtitle;
  public Color color;
  public Color conduitColor;

  public GauntletPathData(GauntletPath path, string pathSubtitle, Color color, Color? conduitColor = null)
  {
    this.path = path;
    this.pathName = path.ToString().ToLowerInvariant().ToTitleCaseInvariant();
    this.pathSubtitle = pathSubtitle;
    this.color = color;
    this.conduitColor = conduitColor ?? color;
  }
}

public static class GauntletHelpers {
    public static bool IsInGauntlet(this GameManager gm)
    {
      return gm && gm.Dungeon is Dungeon dungeon && dungeon.name.StartsWith(GauntletDungeon.INTERNAL_NAME);
    }

    public static bool IsBuildingGauntlet(this LoopFlowBuilder builder)
    {
      return (builder.m_flow != null && builder.m_flow.name != null && builder.m_flow.name.Contains(GauntletDungeon.INTERNAL_NAME));
    }

    public static void SetUpConduitGunShaders(this tk2dBaseSprite sprite, bool visible, Color accentColor, Color conduitColor, float timeOffset = 0.0f)
    {
        sprite.usesOverrideMaterial = true;
        Material mat = sprite.renderer.material;
        mat.shader = CwaffShaders.ConduitGunShader;
        mat.SetColor("_EmissiveColor", accentColor);
        mat.SetColor("_ConduitColor", conduitColor);
        mat.SetFloat("_StrobeSpacing", sprite.GetBounds().size.x + 1.25f);
        mat.SetFloat("_StrobeWidth", 0.75f);
        mat.SetFloat("_StrobeInterval", 1.5f);
        mat.SetFloat("_TimeOffset", timeOffset);
        if (visible)
        {
          mat.SetFloat("_EmissionPower", 200.0f);
          mat.SetFloat("_Visible", 1f);
        }
        else
        {
          mat.SetFloat("_EmissionPower", 20.0f);
          mat.SetFloat("_Visible", 0f);
        }
    }

    internal static Color _CurrentGauntletShaderColor;

    internal static void ApplyGauntletShaderInternal(this tk2dBaseSprite sprite)
    {
        sprite.usesOverrideMaterial = true;
        float width = sprite.GetBounds().size.x;
        Material mat = sprite.renderer.material;
        mat.shader = CwaffShaders.ConduitGunShader;
        mat.SetFloat("_Visible", 1.0f);
        mat.SetFloat("_IsOverlay", 1f);
        mat.SetFloat("_OverlayVisibility", 0.125f);
        mat.SetFloat("_StrobeSpacing", width * 2);
        mat.SetFloat("_StrobeWidth", width * 1.25f);
        mat.SetFloat("_StrobeInterval", 1.25f);
        mat.SetFloat("_EmissionPower", 5.0f);
        mat.SetFloat("_TimeOffset", 2f * UnityEngine.Random.value);
        mat.SetTexture("_CircuitTexture", CwaffShaders.CircuitTexture);
        mat.SetColor("_ConduitColor", _CurrentGauntletShaderColor);
    }

    public static void ApplyGauntletShader(this AIActor enemy, GauntletPath path)
    {
      _CurrentGauntletShaderColor = GauntletPathData.Data[(int)path].conduitColor;
      enemy.ApplyShader(includeHands: true, includeGun: true, shaderFunc: ApplyGauntletShaderInternal);
      enemy.StartCoroutine(DelayedOutline(enemy.sprite));
      static IEnumerator DelayedOutline(tk2dBaseSprite sprite)
      {
        yield return null; // avoids a bug where the initial wave of enemies in a room don't have outlines
        SpriteOutlineManager.AddOutlineToSprite(sprite, Color.black);
      }
    }

    public static void DuplicitousAfterImageTrail(this tk2dBaseSprite sprite, Vector2 start, Vector2 end, Anchor anchor = Anchor.LowerCenter, Texture2D optionalPalette = null)
    {
      const float LIFETIME = 0.5f;

      float spriteWidth = sprite.GetBounds().size.x;
      Vector2 delta = end - start;
      float mag = delta.magnitude;
      int numSprites = Mathf.FloorToInt(mag / spriteWidth);
      Vector2 gap = delta / numSprites;
      for (int i = 0; i < numSprites; ++i)
      {
        float alpha = (float)(i + 1) / numSprites;
        tk2dBaseSprite newSprite = sprite.DuplicateInWorld(optionalPalette: optionalPalette, copyShader: true);
        newSprite.ApplyGauntletShaderInternal();
        newSprite.PlaceAtPositionByAnchor(start + i * gap, anchor);
        newSprite.StartCoroutine(Flicker(newSprite, alpha * LIFETIME, alpha));
      }

      static IEnumerator Flicker(tk2dBaseSprite sprite, float fadeTime, float startAlpha)
      {
          Material mat = sprite.renderer.material;
          // mat.SetFloat("_EmissionPower", 0.0f);
          for (float timer = fadeTime; timer >= 0; timer -= BraveTime.DeltaTime)
          {
              mat.SetFloat(CwaffVFX._FadeId, (timer / fadeTime) * startAlpha);
              yield return null;
          }
          UnityEngine.Object.Destroy(sprite.gameObject);
          yield break;
      }
    }

}

/// <summary>Adjusting the spacing between paths in the Gauntlet</summary>
[HarmonyPatch(typeof(LoopFlowBuilder), nameof(LoopFlowBuilder.AttachWarpCanvasToLayout), MethodType.Enumerator)]
internal static class LoopFlowBuilderAttachWarpCanvasToLayoutPatch
{
    [HarmonyILManipulator]
    private static void OnSpewContentsOntoGroundIL(ILContext il, MethodBase original)
    {
        ILCursor cursor = new ILCursor(il);
        Type ot = original.DeclaringType;
        if (!cursor.TryGotoNext(MoveType.Before, instr => instr.MatchStfld(ot, ot.GetEnumeratorFieldName("canvasDistanceApart"))))
            return;
        cursor.Emit(OpCodes.Ldarg_0); // LoopFlowBuilder IEnumerator class
        cursor.Emit(OpCodes.Ldfld, original.DeclaringType.GetEnumeratorField("$this")); // load actual "$this" field / LoopFlowBuilder itself
        cursor.CallPrivate(typeof(LoopFlowBuilderAttachWarpCanvasToLayoutPatch), nameof(AdjustSpacing));
    }

    private static int AdjustSpacing(int originalSpacing, LoopFlowBuilder builder)
    {
      const int GAUNTLET_PATH_SPACING = 30;
      if (builder.IsBuildingGauntlet())
        return originalSpacing + GAUNTLET_PATH_SPACING; // space the individual paths far apart on the gauntlet floor
      return originalSpacing;
    }
}

/// <summary>Disable the minimap in the Gauntlet</summary>
[HarmonyPatch(typeof(Minimap), nameof(Minimap.MinimapMode), MethodType.Getter)]
internal static class MinimapMinimapModePatch
{
    private static void Postfix(Minimap __instance, ref Minimap.MinimapDisplayMode __result)
    {
        if (GameManager.Instance.IsInGauntlet())
          __result = Minimap.MinimapDisplayMode.NEVER; // completely prevent the minimap from displaying in the gauntlet
    }
}

/// <summary>Don't show stuff on the main map in the Gauntlet</summary>
[HarmonyPatch(typeof(Minimap), nameof(Minimap.ToggleMinimap))]
internal static class MinimapToggleMinimapPatch
{
    private static void Postfix(Minimap __instance)
    {
        if (GameManager.Instance.IsInGauntlet())
          __instance.cameraRef.cullingMask = 0; // don't show anything on the main map in the gauntlet
    }
}

/// <summary>Prevent the Gauntlet from randomly replacing enemies in rooms.</summary>
[HarmonyPatch(typeof(Dungeon), nameof(Dungeon.HandleAGDInjection))]
internal static class DungeonHandleAGDInjectionPatch
{
    private static bool Prefix(Dungeon __instance)
    {
        return !GameManager.Instance.IsInGauntlet();
    }
}

/// <summary>Prevent the Rat from stealing items in the Gauntlet</summary>
[HarmonyPatch(typeof(PickupObject), nameof(PickupObject.ShouldBeTakenByRat))]
internal static class PickupObjectShouldBeTakenByRatPatch
{
    private static void Postfix(PickupObject __instance, Vector2 point, ref bool __result)
    {
      if (__result && GameManager.Instance.IsInGauntlet())
        __result = false;
    }
}

/// <summary>Disable procedural teleporter generation in the Gauntlet</summary>
[HarmonyPatch(typeof(DungeonData), nameof(DungeonData.AddProceduralTeleporters))]
internal static class DungeonDataAddProceduralTeleportersPatch
{
    private static bool Prefix(DungeonData __instance)
    {
        return !GameManager.Instance.IsInGauntlet();
    }
}

// BUG: the barter shop and Don's other pizza shop both apparently attempt to be injected on this floor...I should probably remove them from this tileset
/// <summary>Prevent any procedural room injections from happening in the Gauntlet</summary>
[HarmonyPatch(typeof(LoopFlowBuilder), nameof(LoopFlowBuilder.HandleNodeInjection), typeof(BuilderFlowNode), typeof(RuntimeInjectionMetadata), typeof(RuntimeInjectionFlags), typeof(FlowCompositeMetastructure))]
internal static class LoopFlowBuilderHandleNodeInjectionPatch1
{
    private static bool Prefix(LoopFlowBuilder __instance, BuilderFlowNode root, RuntimeInjectionMetadata sourceMetadata, RuntimeInjectionFlags injectionFlags, FlowCompositeMetastructure metastructure)
    {
        if (!__instance.IsBuildingGauntlet())
          return true;
        // if ((sourceMetadata.injectionData?.InjectionData?.Count ?? -1) < 1)
        //   return false;
        // UnityEngine.Debug.LogWarning($"injectifying a count {sourceMetadata.injectionData.InjectionData.Count} from {sourceMetadata.injectionData.name ?? "unnamed"}");
        // Lazy.DebugConsoleLog($"injectifying a count {sourceMetadata.injectionData.InjectionData.Count} from {sourceMetadata.injectionData.name ?? "unnamed"}");
        return false;
    }
}

/// <summary>Prevent any procedural room injections from happening in the Gauntlet</summary>
[HarmonyPatch(typeof(LoopFlowBuilder), nameof(LoopFlowBuilder.HandleNodeInjection), typeof(BuilderFlowNode), typeof(List<ProceduralFlowModifierData>), typeof(RuntimeInjectionFlags), typeof(FlowCompositeMetastructure))]
internal static class LoopFlowBuilderHandleNodeInjectionPatch2
{
    private static bool Prefix(LoopFlowBuilder __instance, BuilderFlowNode root, List<ProceduralFlowModifierData> flowInjectionData, RuntimeInjectionFlags injectionFlags, FlowCompositeMetastructure metastructure)
    {
        if (!__instance.IsBuildingGauntlet())
          return true;
        // if ((flowInjectionData?.Count ?? -1) < 1)
        //   return false;
        // UnityEngine.Debug.LogWarning($"injectifying b count {flowInjectionData.Count} from {flowInjectionData[0].annotation}");
        // Lazy.DebugConsoleLog($"injectifying b count {flowInjectionData.Count} from {flowInjectionData[0].annotation}");
        return false;
    }
}

/// <summary>Prevent enemies from dropping casings in the Gauntlet</summary>
[HarmonyPatch(typeof(AIActor), nameof(AIActor.HandleLootPinata))]
internal static class AIActorHandleLootPinataPatch
{
    private static bool Prefix(AIActor __instance)
    {
        return !GameManager.Instance.IsInGauntlet();
    }
}

/// <summary>Prevent room clear rewards from spawning in the Gauntlet</summary>
[HarmonyPatch(typeof(RoomHandler), nameof(RoomHandler.HandleRoomClearReward))]
internal static class RoomHandlerHandleRoomClearRewardPatch
{
    private static bool Prefix(RoomHandler __instance)
    {
        return !GameManager.Instance.IsInGauntlet();
    }
}
