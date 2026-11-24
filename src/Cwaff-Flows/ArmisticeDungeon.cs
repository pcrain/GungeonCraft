namespace CwaffingTheGungy;

public class ArmisticeDungeon
{
    public const string INTERNAL_NAME    = "cg_armisticefloor";
    public const string FLOOR_NAME       = "Abbey of the True Gun?";
    public const string FLOOR_SHORT_NAME = "Abbey?";
    public const string FLOOR_SUB        = "A Timeless Place";
    public const string PREFAB_TEMPLATE  = "Base_Cathedral";

    public static void Init()
    {
        DungeonFactoryData dd = new(
          dungeonKey              : INTERNAL_NAME,
          floorName               : FLOOR_NAME,
          floorNameShort          : FLOOR_SHORT_NAME,
          levelSubtitle           : FLOOR_SUB,
          flows                   : [ArmisticeDungeonFlow.Init()],
          priceMultiplier         : 1.5f,
          enemyHealthMultiplier   : 2.0f,
          bossDpsCap              : 78.0f,
          dungeonPrefabTemplate   : PREFAB_TEMPLATE)
        {
          // we need to tweak the Dungeon a bit after Alexandria processes it
          dungeonPostProcessor = ArmisticeGeonPostProcessor,
          // include this for custom floor audio (we need to prevent music from playing manually so our hook can properly loop it)
          musicEventName = "fakedummymusiceventthatdoesntexist",
        };
        RegisterCustomDungeon(dd);

        CwaffDungeons.Register(internalName: INTERNAL_NAME, floorName: FLOOR_NAME, floorMusic: "clocktowers", loopPoint: 210239, rewindAmount: 182080);
    }

    public static void ArmisticeGeonPostProcessor(DungeonFactoryData dfd, Dungeon dungeon)
    {
        Dungeon MinesDungeonPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_Mines");
        Dungeon CatacombsPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_Catacombs");
        // Dungeon RatDungeonPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_ResourcefulRat");
        Dungeon AbbeyDungeonPrefab = CwaffDungeons.GetOrLoadByName_Orig("Base_Cathedral");
        DungeonMaterial FinalScenario_MainMaterial = UnityEngine.Object.Instantiate(AbbeyDungeonPrefab.roomMaterialDefinitions[0]);
        FinalScenario_MainMaterial.supportsPits = true;
        FinalScenario_MainMaterial.doPitAO = false;
        // FinalScenario_MainMaterial.pitsAreOneDeep = true;
        FinalScenario_MainMaterial.useLighting = true;
        // FinalScenario_MainMaterial.supportsLavaOrLavalikeSquares = true;
        FinalScenario_MainMaterial.lightPrefabs.elements[0].rawGameObject = MinesDungeonPrefab.roomMaterialDefinitions[0].lightPrefabs.elements[0].rawGameObject;
        FinalScenario_MainMaterial.roomFloorBorderGrid = MinesDungeonPrefab.roomMaterialDefinitions[0].roomFloorBorderGrid;
        FinalScenario_MainMaterial.pitLayoutGrid = MinesDungeonPrefab.roomMaterialDefinitions[0].pitLayoutGrid;
        FinalScenario_MainMaterial.pitBorderFlatGrid = MinesDungeonPrefab.roomMaterialDefinitions[0].pitBorderFlatGrid;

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

        dungeon.roomMaterialDefinitions = new DungeonMaterial[] {
            FinalScenario_MainMaterial,
            FinalScenario_MainMaterial,
            FinalScenario_MainMaterial,
            FinalScenario_MainMaterial,
            FinalScenario_MainMaterial,
            FinalScenario_MainMaterial,
            FinalScenario_MainMaterial
        };

        //more variable we can copy from other floors, or make our own
        dungeon.doorObjects = CatacombsPrefab.doorObjects;
        dungeon.oneWayDoorObjects = MinesDungeonPrefab.oneWayDoorObjects;
        dungeon.oneWayDoorPressurePlate = MinesDungeonPrefab.oneWayDoorPressurePlate;
        dungeon.phantomBlockerDoorObjects = MinesDungeonPrefab.phantomBlockerDoorObjects;
        dungeon.SecretRoomSimpleTriggersFacewall = new List<GameObject>() { CatacombsPrefab.SecretRoomSimpleTriggersFacewall[0] };
        dungeon.SecretRoomSimpleTriggersSidewall = new List<GameObject>() { CatacombsPrefab.SecretRoomSimpleTriggersSidewall[0] };
        dungeon.SecretRoomComplexTriggers = new List<ComplexSecretRoomTrigger>(0);
        dungeon.SecretRoomDoorSparkVFX = CatacombsPrefab.SecretRoomDoorSparkVFX;
        dungeon.SecretRoomHorizontalPoofVFX = CatacombsPrefab.SecretRoomHorizontalPoofVFX;
        dungeon.SecretRoomVerticalPoofVFX = CatacombsPrefab.SecretRoomVerticalPoofVFX;
        dungeon.sharedSettingsPrefab = CatacombsPrefab.sharedSettingsPrefab;
        dungeon.PlayerIsLight = true;
        dungeon.PlayerLightColor = CatacombsPrefab.PlayerLightColor;
        dungeon.PlayerLightIntensity = 4;
        dungeon.PlayerLightRadius = 4;

        //include this for custom floor audio (we need to prevent music from playing manually so our hook can properly loop it)
        dungeon.musicEventName = "fakedummymusiceventthatdoesntexist";

        CatacombsPrefab = null;
        // RatDungeonPrefab = null;
        MinesDungeonPrefab = null;
        AbbeyDungeonPrefab = null;
    }
}

public class ArmisticeDungeonFlow
{
    public static DungeonFlow Init()
    {
        DungeonFlow flow = ScriptableObject.CreateInstance<DungeonFlow>();

        DungeonFlowNode startNode = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.CONNECTOR,
            overrideExactRoom  : CwaffDungeonPrefabs.elevator_entrance);

        DungeonFlowNode bossNode = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.CONNECTOR,
            overrideExactRoom  : ArmisticeBoss.ArmisticeBossRoom);

        DungeonFlowNode endNode = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.EXIT,
            overrideExactRoom  : CwaffDungeonPrefabs.exit_room_basic);

        flow.name = $"{ArmisticeDungeon.INTERNAL_NAME}_flow";
        flow.fallbackRoomTable = CwaffDungeonPrefabs.SewersRoomTable;
        flow.subtypeRestrictions = new List<DungeonFlowSubtypeRestriction>(0);
        flow.flowInjectionData = new List<ProceduralFlowModifierData>(0);
        flow.sharedInjectionData = new List<SharedInjectionData>(0);

        flow.Initialize();
        flow.AddNodeToFlow(startNode, null);
        flow.AddNodeToFlow(bossNode, startNode);
        flow.AddNodeToFlow(endNode, bossNode);

        flow.FirstNode = startNode;

        return flow;
    }
}
