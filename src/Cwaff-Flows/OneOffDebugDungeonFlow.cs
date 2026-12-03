namespace CwaffingTheGungy;

public static class OneOffDebugDungeonFlow {

    private static DungeonFlow _CurrentCustomDebugFlow = null;
    private static readonly string DEBUG_FLOW_NAME = "cwaff_debug_flow";
    private static int _TempFlowCounter = 0;

    public static void TestSingleRoom(PrototypeDungeonRoom theRoom)
    {
        _CurrentCustomDebugFlow = CreateFlowWithSingleTestRoom(theRoom);
        _CurrentCustomDebugFlow.name = DEBUG_FLOW_NAME;

        string floorName = $"{DEBUG_FLOW_NAME}_{++_TempFlowCounter}";
        DungeonFactoryData dd = new(
          dungeonKey              : floorName,
          floorName               : "Debug Room Test",
          floorNameShort          : "Debug",
          levelSubtitle           : theRoom.name,
          flows                   : [],
          priceMultiplier         : 1.5f,
          enemyHealthMultiplier   : 2.0f,
          bossDpsCap              : 78.0f,
          baseDungeon             : GlobalDungeonData.ValidTilesets.CASTLEGEON)
        {
          // we need to tweak the Dungeon a bit after Alexandria processes it
          dungeonPostProcessor = OneOffDungeonGenerator,
        };
        RegisterCustomDungeon(dd);
        GameManager.Instance.LoadCustomLevel(floorName);
    }

    private static void OneOffDungeonGenerator(DungeonFactoryData dfd, Dungeon dungeon)
    {
        dungeon.PatternSettings = new SemioticDungeonGenSettings()
        {
            flows               = new() { _CurrentCustomDebugFlow },
            mandatoryExtraRooms = new(),
            optionalExtraRooms  = new(),
        };
    }

    private static DungeonFlow CreateFlowWithSingleTestRoom(PrototypeDungeonRoom theRoom)
    {
        DungeonFlow flow = ScriptableObject.CreateInstance<DungeonFlow>();

        DungeonFlowNode entranceNode = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.ENTRANCE,
            overrideExactRoom  : CwaffDungeonPrefabs.elevator_entrance);

        DungeonFlowNode roomNode = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.CONNECTOR,
            overrideExactRoom  : theRoom);

        DungeonFlowNode exitNode = flow.CreateNode(
            roomCategory       : PrototypeDungeonRoom.RoomCategory.EXIT,
            overrideExactRoom  : CwaffDungeonPrefabs.exit_room_basic);

        flow.fallbackRoomTable   = null;
        flow.subtypeRestrictions = new();
        flow.flowInjectionData   = new();
        flow.sharedInjectionData = new();

        flow.Initialize();
        flow.AddNodeToFlow(entranceNode, null);
        flow.AddNodeToFlow(roomNode, entranceNode);
        flow.AddNodeToFlow(exitNode, roomNode);

        flow.FirstNode = entranceNode;

        return flow;
    }
}
