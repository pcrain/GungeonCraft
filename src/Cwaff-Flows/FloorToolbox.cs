namespace CwaffingTheGungy;

/// <summary>Helper class for stitching together rooms for flows, with some handy documentation to boot.</summary>
public static class FloorToolbox
{
  /// <summary>Create a basic DungeonFlowNode with sane default values (documented for posterity)</summary>
  public static DungeonFlowNode CreateNode(this DungeonFlow parentFlow,
    PrototypeDungeonRoom.RoomCategory roomCategory = PrototypeDungeonRoom.RoomCategory.NORMAL,
    PrototypeDungeonRoom overrideExactRoom = null,
    GenericRoomTable overrideRoomTable = null,
    bool isWarpWingEntrance = false,
    bool handlesOwnWarping = false,
    DungeonFlowNode.ForcedDoorType forcedDoorType = DungeonFlowNode.ForcedDoorType.NONE,
    DungeonFlowNode.ForcedDoorType loopForcedDoorType = DungeonFlowNode.ForcedDoorType.NONE,
    bool nodeExpands = false,
    string initialChainPrototype = "n",
    List<ChainRule> chainRules = null,
    int minChainLength = 3,
    int maxChainLength = 8,
    int minChildrenToBuild = 1,
    int maxChildrenToBuild = 1,
    bool canBuildDuplicateChildren = false,
    string loopTargetNodeGuid = null,
    bool loopTargetIsOneWay = false)
  {
    return new DungeonFlowNode(parentFlow) {
      // (UNUSED) does absolutely nothing
      isSubchainStandin         = false,
      // this mostly does nothing. this is mostly an artifact of old Gungeon generation code, and types other than ROOM are basically never used by the game.
      //   for reference, of the 788 vanilla nodes, 786 are of type ROOM, 2 are of type SELECTOR, and 0 are of type SUBCHAIN
      //   the 2 SELECTOR nodes remaining in game are both in the mines and AFAICT are both used to select from one of two child nodes
      //   TODO: figure out if there's anything special about those two vanilla SELECTOR nodes
      // the type of the node that determines how the DungeonFlow processes it as a child once its parent has been processed. can be one of the following:
      //   ROOM     - a normal room node. this node is inserted directly into the DungeonFlow's current subchain after its parent with chance percentChance
      //   SUBCHAIN - (UNUSED) a node that starts a new subchain of nodes, selected at random from all current DungeonFlow nodes whose subchainIdentifier is contained in this node's subchainIdentifiers list
      //   SELECTOR - a node that branches off somewhere between minChildrenToBuild and maxChildrenToBuild nodes, all of whose immediate parents becomes this node
      nodeType                  = DungeonFlowNode.ControlNodeType.ROOM,
      // the category of the rooms this node is allowed to place. can be one of the following:
      //   CONNECTOR - like NORMAL, but absolutely required to have at least two exits (i.e., cannot be the end of a chain, and failure to find an exit results in flow building failure)
      //   HUB       - like NORMAL, but generally has more than 2 entrances / exits. these rooms are generally larger and are targeted by room injection data more frequently
      //   NORMAL    - a normal room with no special properties
      //   BOSS      - identifies a boss room. the canonical way to determine if a player is in a boss room is to check for this category
      //   REWARD    - one of the (usually) two rooms on the floor that spawns with a single chest in it.
      //   SPECIAL   - a room that does not neatly qualify as one of the other categories (e.g., shops, NPCs, etc)
      //   SECRET    - a room that is hidden until revealed by a blank in an adjacent room
      //   ENTRANCE  - the floor entrance room
      //   EXIT      - the floor exit room
      roomCategory              = roomCategory, // NOTE: default is CONNECTOR, but NORMAL is probably more sane
      // the chance for the node to branch off of its parent. in theory, if this is less than 1, the node has the chance to just not get added and end a subchain immediately
      // (UNUSED) in practice, all vanilla nodes have a percentChance of 1 and using this is probably buggy
      percentChance             = 1f,
      // can be MANDATORY or OPTIONAL, and in theory, OPTIONAL nodes are...optoinal
      // (UNUSED) in practice, all vanilla nodes are MANDATORY and using this is probably buggy
      priority                  = DungeonFlowNode.NodePriority.MANDATORY,
      // if non-null, this node will always contain overrideExactRoom and no other room
      overrideExactRoom         = overrideExactRoom,
      // if non-null, and if overrideExactRoom is null, uses the specified room table to choose a weighted room.
      // if both this and overrideExactRoom are null, chooses DungeonFlowBuilder.m_flow.fallbackRoomTable
      overrideRoomTable         = overrideRoomTable,
      // (UNUSED) always false in practice. in theory, it ensures subchains always end with this node, but using it is probably buggy
      capSubchain               = false,
      // (UNUSED) in theory, a string identifier indicating the subchain this node is part of. in practice, only relevant to the unused SUBCHAIN nodeType. using it is probably buggy
      subchainIdentifier        = null,
      // (UNUSED) in theory, determines whether maxCopiesOfSubchain is used
      limitedCopiesOfSubchain   = false,
      // (UNUSED) in theory, determines the max number of times the subchain corresponding to this node can be injected. in practice, only relevant to the unused SUBCHAIN nodeType. using it is probably buggy
      maxCopiesOfSubchain       = 1,
      // (UNUSED) only relevant for the also-unused subchainIdentifier field, see notes there
      subchainIdentifiers       = null,
      // (UNUSED) always false in practice. in theory, it determines whether the node is capped by a node with capSubchain == true, but using it is probably buggy
      receivesCaps              = false,
      // if true, indicates that this room is the start of a warp wing disconnected from the rest of the floor (e.g., Breach shops, R&G Helicopter Agunim Room, Metal Gear RAT room, etc.)
      isWarpWingEntrance        = isWarpWingEntrance,
      // if false, indicates that a warp wing entrance should have procedurally-generated exits -- see AttachWarpCanvasToLayout()
      handlesOwnWarping         = handlesOwnWarping,
      // optionally forces the node's exits to have a specific door type. can be one of the following:
      // NONE    - exits are not forced to be any specific type
      // LOCKED  - exits are forced to be locked
      // ONE_WAY - exits are forced to be one-way doors // TODO: verify whether the one-way exits are inbound or outbound
      forcedDoorType            = forcedDoorType,
      // (UNUSED) does absolutely nothing
      loopForcedDoorType        = loopForcedDoorType,
      // if true, this node calls EvolveChainToCompletion() expands into an entire chain of additional nodes depending on initialChainPrototype, chainRules, minChainLength, and maxChainLength
      nodeExpands               = nodeExpands,
      // a string of characters indicating the initial nodes for a chain
      // letters are as follows (see DungeonFlow.GetCategoryFromChar()):
      //  'c' : CONNECTOR
      //  'n' : NORMAL
      //  'b' : BOSS
      //  'r' : REWARD
      //  's' : SPECIAL
      //  'h' : HUB
      //  't' : SECRET
      //  'e' : ENTRANCE
      //  'x' : EXIT
      initialChainPrototype     = initialChainPrototype,
      // if nodeExpands is true, contains a list of ChainRules for expanding the node.
      // each ChainRule has the following fields:
      //   form      - a string of characters the ChainRule is looking for in the current node expansion (e.g., "n")
      //   target    - the string of character that `form` transforms into, if found in the current node expansion (e.g., "nn")
      //   weight    - the weight of this particular rule, determining how likely it will be selected if multiple rules are viable at any given expansion step
      //   mandatory - (UNUSED) in theory, forces certain form -> target expansions to happen. in practice, it's unused, and looks buggy from a source code reading
      chainRules                = chainRules ?? new List<ChainRule>(0), // NOTE: technically defaults to null, but everything will break if we leave it null
      // if nodeExpands is true, indicates the minimum number of nodes the current node can expand to
      minChainLength            = minChainLength,
      // if nodeExpands is true, indicates the maximum number of nodes the current node can expand to
      maxChainLength            = maxChainLength,
      // (BARELY USED) if nodeType is SELECTOR, determines the minimum number of children nodes to be selected from the pool of all available children nodes
      minChildrenToBuild        = minChildrenToBuild,
      // (BARELY USED) if nodeType is SELECTOR, determines the maximum number of children nodes to be selected from the pool of all available children nodes
      maxChildrenToBuild        = maxChildrenToBuild,
      // if true and if nodeType is SELECTOR, allows the same child node to be selected multiple times
      canBuildDuplicateChildren = canBuildDuplicateChildren,
      // the GUID of this node's parent. automatically set by AddNodeToFlow()
      parentNodeGuid            = null,
      // the GUID of the node we're looping back into, if applicable
      loopTargetNodeGuid        = loopTargetNodeGuid,
      // if true, indicates a one-way door should be created from thie node to the node identified by loopTargetNodeGuid
      loopTargetIsOneWay        = loopTargetIsOneWay,

      // ***fields automatically set up by the DungeonFlowNode constructor***
      // the GUIDs of all of this node's children. automatically populated by AddNodeToFlow()
      // childNodeGuids            = new List<string>(0),
      // a unique GUID for this node. best if dynamically generated, though can be manually set
      // guidAsString              = Guid.NewGuid().ToString(),
      // the DungeonFlow this node is part of
      // flow                      = parentFlow,
    };
  }

  public static DungeonPlaceable GenerateSimplePlaceable(this GameObject prefab, int width = 1, int height = 1)
  {
    DungeonPlaceable contents = ScriptableObject.CreateInstance<DungeonPlaceable>();
    contents.width = width;
    contents.height = height;
    contents.respectsEncounterableDifferentiator = true;
    contents.variantTiers = [new(){
      percentChance = 1.0f,
      prerequisites = [],
      nonDatabasePlaceable = prefab,
    }];
    return contents;
  }

  /// <summary>Add a placeable to the room relative to the room's center</summary>
  public static void AddPlaceable(this PrototypeDungeonRoom room, DungeonPlaceable placeable, Vector2 offset = default)
  {
      Vector2 roomCenter = new Vector2(0.5f * room.Width, 0.5f * room.Height);
      if (room.placedObjects == null) { room.placedObjects = new List<PrototypePlacedObjectData>(); }
      if (room.placedObjectPositions == null) { room.placedObjectPositions = new List<Vector2>(); }

      IntVector2 pixelOffset = (16.0f * offset).ToIntVector2();

      PrototypePlacedObjectData newData = new PrototypePlacedObjectData() {
          placeableContents     = placeable,
          nonenemyBehaviour     = null,
          spawnChance           = 1.0f,
          unspecifiedContents   = null,
          enemyBehaviourGuid    = string.Empty,
          contentsBasePosition  = roomCenter,
          xMPxOffset            = pixelOffset.x,
          yMPxOffset            = pixelOffset.y,
          fieldData             = new List<PrototypePlacedObjectFieldData>(0),
          instancePrerequisites = new DungeonPrerequisite[0],
          linkedTriggerAreaIDs  = new List<int>(0),
      };

      room.placedObjects.Add(newData);
      room.placedObjectPositions.Add(roomCenter);
  }

  /// <summary>Add a placeable to the room relative to the room's center</summary>
  public static void AddPlaceable(this PrototypeDungeonRoom room, GameObject prefab, int width = 1, int height = 1, Vector2 offset = default)
  {
    room.AddPlaceable(placeable: GenerateSimplePlaceable(prefab: prefab, width: width, height: height), offset: offset);
  }

  public class TeleporterPlaceable : MonoBehaviour, IPlaceConfigurable
  {
    public RoomHandler sourceRoom;
    public RoomHandler destinationRoom;

    public void ConfigureOnPlacement(RoomHandler room)
    {
      if (room == null)
        return;
      this.sourceRoom = room;
      this.destinationRoom = room.parentRoom;
      if (this.destinationRoom != null)
        Lazy.DebugConsoleLog($"placing teleporter in room {room.GetRoomName()} from room {this.destinationRoom.GetRoomName()} at {base.transform.position}");
      else
        Lazy.DebugConsoleLog($"placing teleporter in room {room.GetRoomName()} at {base.transform.position}");
    }
  }

  public class PlayerSpawnPointPlaceable : MonoBehaviour, IPlaceConfigurable
  {
    public Vector2 offset;

    public void ConfigureOnPlacement(RoomHandler room)
    {
      new GameObject("PlayerSpawnPoint").transform.position = base.transform.position.XY() + this.offset;
    }
  }

  public static DungeonPlaceable GetTeleporterPlaceable()
  {
    return GenerateSimplePlaceable(new GameObject("teleporter", typeof(TeleporterPlaceable)));
  }

  public static void AddWarpNode(this DungeonFlow parentFlow, DungeonFlowNode targetNode, DungeonFlowNode parentNode)
  {
    List<DungeonFlowNode> nodes = [targetNode, parentNode];
    foreach (DungeonFlowNode node in nodes)
    {
      node.isWarpWingEntrance = true;
      node.handlesOwnWarping = true;
      PrototypeDungeonRoom room = node.overrideExactRoom;
      room.AddPlaceable(GetTeleporterPlaceable());
    }
    parentFlow.AddNodeToFlow(targetNode, parentNode);
  }

  public static void AddSpawnPoint(this DungeonFlowNode node, Vector2 offsetFromCenter)
  {
    node.overrideExactRoom.AddPlaceable(
      new GameObject("ThingThatPlacesThePlayerSpawnPoint")
        .Attach<PlayerSpawnPointPlaceable>(p => p.offset = offsetFromCenter).RegisterPrefab(),
      offset: offsetFromCenter);
  }
}

/* NOTES:
  several classes / functions are artifacts of old Gungeon generation logic and go completely unused, including the following (and probably a lot more)
  the ENTIRETY of the DungeonChain class
  in DungeonFlowBuilder:
    Build()
    BuildNode()
    HandleNodeChildren()
  in DungeonFlow:
    GetNodeChildrenToBuild()
*/
