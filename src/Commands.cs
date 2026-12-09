namespace CwaffingTheGungy;

public class Commands
{
    internal static bool _DebugStealth    = false;
    internal static bool _DebugCameraLock = false;

    internal static Action _OnDebugKeyPressed = null;

    private static bool _Wiggling = false;
    private static int _WaterLayer = -1;

    internal static GameObject _CommandObject = null;

    public static void Init()
    {
        if (!C.DEBUG_BUILD)
            return; // do nothing in non-debug builds

        ETGModConsole.Commands.AddGroup("ee", delegate (string[] args)
        {
          if (args.Length != 6)
          {
            Lazy.DebugConsoleLog($"need 6 args");
            return;
          }
          GauntletDungeon.GauntletGrandEntranceController.UpdateShaders(
            float.Parse(args[0]),
            float.Parse(args[1]),
            float.Parse(args[2]),
            float.Parse(args[3]),
            float.Parse(args[4]),
            float.Parse(args[5])
            );
        });
        ETGModConsole.Commands.AddGroup("gg", delegate (string[] args)
        {
            DebrisObject debris = LootEngine.SpawnItem(
                PickupObjectDatabase.GetById(Lazy.PickupId<Acuity>()).gameObject,
                // PickupObjectDatabase.GetById(IDs.Pickups["bubblebeam"]).gameObject,
                GameManager.Instance.PrimaryPlayer.CenterPosition,
                Vector2.zero,
                0);
            MasteryRitualComponent.PrepareDroppedItemForMasteryRitual(debris.GetComponent<DebrisObject>());
            // ETGModConsole.Log("<size=100><color=#ff0000ff>Please specify a command. Type 'nn help' for a list of commands.</color></size>", false);
        });
        ETGModConsole.Commands.AddGroup("xx", delegate (string[] args)
        {
          foreach(AIActor enemy in GameManager.Instance.PrimaryPlayer.CurrentRoom.GetActiveEnemies(RoomHandler.ActiveEnemyType.All))
            enemy.ApplyGauntletShader(GauntletPath.ALACRITY);
        });
        ETGModConsole.Commands.AddGroup("cc", delegate (string[] args)
        {
            GauntletChallengeController.Instance.BeginChallenge(GauntletPath.TEMERITY);
            GameManager.Instance.PrimaryPlayer.gameObject.Play("gauntlet_warp_sound");
        });
        // Base command for doing whatever I'm testing at the moment
        ETGModConsole.Commands.AddGroup("hh", delegate (string[] args)
        {
            // GameManager.Instance.PrimaryPlayer.HealthAndArmorSwapped ^= true;
            // IncredibleItems.SpawnPaperChest();

            // AIActor enemyPrefab = ChewToy.ShmuppyEnemyPrefab;
            // IntVector2? randomAvailableCell = GameManager.Instance.PrimaryPlayer.CurrentRoom.GetRandomAvailableCell(new IntVector2?(enemyPrefab.Clearance), new Dungeonator.CellTypes?(enemyPrefab.PathableTiles), false);
            // if (randomAvailableCell.HasValue)
            // {
            //     AIActor aIActor = AIActor.Spawn(enemyPrefab, randomAvailableCell.Value, GameManager.Instance.PrimaryPlayer.CurrentRoom, true, AIActor.AwakenAnimationType.Default, true);
            //     aIActor.HandleReinforcementFallIntoRoom(0);
            // }

            // Minimap.Instance.RevealAllRooms(false);
            // UnityEngine.Object.Instantiate(Don._NPC.gameObject,
            //   GameManager.Instance.PrimaryPlayer.CurrentRoom.GetRandomVisibleClearSpot(1, 1).ToVector3(), Quaternion.identity);

            EmissionTester.UpdateFromFile();
            return;

            // if (!_CommandObject)
            // {
            //   _CommandObject = new GameObject("shinigami");
            //   tk2dSprite newSprite = _CommandObject.AddComponent<tk2dSprite>();
            //   newSprite.SetSprite(VFX.Collection, DeathNote._ReaperVFX.GetComponent<tk2dSprite>().spriteId);
            //   newSprite.PlaceAtPositionByAnchor(GameManager.Instance.BestActivePlayer.CenterPosition, Anchor.LowerCenter);
            //   newSprite.usesOverrideMaterial = true;
            //   Material newMat = newSprite.renderer.material;

            //   newMat.shader = ShaderCache.Acquire("Brave/LitCutoutUber_ColorEmissive");

            //   newMat.DisableKeyword("BRIGHTNESS_CLAMP_OFF");
            //   newMat.EnableKeyword("BRIGHTNESS_CLAMP_ON");
            //   newMat.DisableKeyword("EMISSIVE_OFF");
            //   newMat.EnableKeyword("EMISSIVE_ON");
            //   newMat.DisableKeyword("TINTING_OFF");
            //   newMat.EnableKeyword("TINTING_ON");
            //   newMat.DisableKeyword("PALETTE_ON");
            //   newMat.EnableKeyword("PALETTE_OFF");

            //   newMat.SetFloat("_Cutoff", 0.5f);
            //   newMat.SetFloat("_EmissiveColorPower", 6.7f);
            //   newMat.SetFloat("_EmissiveGlowToggle", 0f);
            //   newMat.SetFloat("_EmissivePower", 1.55f);
            //   newMat.SetFloat("_EmissiveThresholdSensitivity", 0.5f);
            //   newMat.SetFloat("_Perpendicular", 1f);
            //   newMat.SetFloat("_RectangleAmount", 0f);
            //   newMat.SetFloat("_ValueMaximum", 0.97f);
            //   newMat.SetFloat("_ValueMinimum", 0.7f);
            //   // Color eyeColor = new Color(176f/255f, 40f/255f, 32f/255f);
            //   Color eyeColor = Color.red;
            //   newMat.SetColor("_EmissiveColor", eyeColor);
            // }
            // tk2dSprite sprite = _CommandObject.GetComponent<tk2dSprite>();
            // Material mat = sprite.renderer.material;
            // try
            // {
            //   float glowAmount = args.Length > 0 ? float.Parse(args[0]) : 1.55f;
            //   float glowColorPower = args.Length > 1 ? float.Parse(args[1]) : 6.7f;
            //   float sensitivity = args.Length > 2 ? float.Parse(args[2]) : 0.5f;
            //   mat.SetFloat("_EmissivePower", glowAmount);
            //   mat.SetFloat("_EmissiveColorPower", glowColorPower);
            //   mat.SetFloat("_EmissiveThresholdSensitivity", sensitivity);
            // }
            // catch (Exception e)
            // {
            //   Lazy.DebugConsoleLog($"COMMAND ERROR: {e.Message}");
            // }
        });
        ETGModConsole.Commands.AddGroup("oo", delegate (string[] args)
        {//
            Lazy.CreateHoveringGun(GameManager.Instance.PrimaryPlayer);
        });
        ETGModConsole.Commands.AddGroup("zz", delegate (string[] args)
        {
            PlayerController pc = GameManager.Instance.PrimaryPlayer;
            tk2dMeshSprite ms = Lazy.CreateMeshSpriteObject(pc.sprite, pc.sprite.WorldTopCenter, pointMesh: true);
            ms.renderer.material.shader = CwaffShaders.ShatterShader;  // CwaffShaders.WiggleShader;
            ms.renderer.material.SetFloat("_Progressive", 1f);
            ms.renderer.material.SetFloat("_Amplitude", 10f);
            ms.gameObject.AddComponent<Distortyboi>().Setup(ms.renderer.material);
        });
        ETGModConsole.Commands.AddGroup("tt", delegate (string[] args)
        {
            PlayerController pc = GameManager.Instance.PrimaryPlayer;
        });
        ETGModConsole.Commands.AddGroup("ww", delegate (string[] args)
        {//
            CwaffShaders._WiggleMat ??= new Material(CwaffShaders.ScreenWiggleShader);
            if (_WaterLayer < 0)
                _WaterLayer = 1 << LayerMask.NameToLayer("Water");
            _Wiggling = !_Wiggling;
            if (_Wiggling)
            {
                Pixelator.Instance.RegisterAdditionalRenderPass(CwaffShaders._WiggleMat);
                GameManager.Instance.PrimaryPlayer.ToggleShadowVisiblity(false);
                SpriteOutlineManager.ToggleOutlineRenderers(GameManager.Instance.PrimaryPlayer.sprite, false);
            }
            else
            {
                Pixelator.Instance.DeregisterAdditionalRenderPass(CwaffShaders._WiggleMat);
            }
        });
        // Shader tests
        ETGModConsole.Commands.AddGroup("shiny", delegate (string[] args)
        {
            tk2dBaseSprite s = GameManager.Instance.PrimaryPlayer.sprite;
            SpriteOutlineManager.RemoveOutlineFromSprite(s);
            s.usesOverrideMaterial = true;
            Material m = s.renderer.material;
            m.shader = CwaffShaders.EmissiveAlphaShader;
            // m.SetFloat(CwaffVFX._EmissivePowerId, 50f);
            // m.SetFloat(CwaffVFX._FadeId, 0.01f);
            float power = 100f;
            if (args.Length >= 1)
                power = float.Parse(args[0]);
            float alpha = 0.5f;
            if (args.Length >= 2)
                alpha = float.Parse(args[1]);

            ETGModConsole.Log($"testing custom shader power {power} alpha {alpha}");
            m.SetFloat(CwaffVFX._EmissivePowerId, power);
            m.SetFloat(CwaffVFX._FadeId, alpha);
        });
        ETGModConsole.Commands.AddGroup("shader", delegate (string[] args)
        {
            if (args == null || args.Length < 1)
            {
                ETGModConsole.Log($"need a shader name and property and value");
                return;
            }
            try
            {
                tk2dBaseSprite s = GameManager.Instance.PrimaryPlayer.sprite;
                s.usesOverrideMaterial = true;
                Material m = s.renderer.material;
                if (args.Length == 2 && args[0].StartsWithInvariant("_"))
                {
                    if (args[0] == "_OverrideColor")
                    {
                        m.SetVector(args[0], new Vector4(1.0f,1.0f,0.0f,1.0f));
                    }
                    else
                    {
                        ETGModConsole.Log($"Setting property {args[0]} of current shader to {args[1]}");
                        m.SetFloat(args[0], float.Parse(args[1]));
                    }
                }
                else
                {
                    ETGModConsole.Log($"Setting shader to {args[0]}");
                    m.shader = ShaderCache.Acquire(args[0]);
                }
            }
            catch(Exception ex) {
                ETGModConsole.Log($"something went wrong D: {ex}");
            }
        });
        ETGModConsole.Commands.AddGroup("ss", delegate (string[] args)
        {
            // GameManager.Instance.LoadCustomLevel(SansDungeon.INTERNAL_NAME);
            // GameManager.Instance.LoadCustomLevel(ArmisticeDungeon.INTERNAL_NAME);
            GameManager.Instance.LoadCustomLevel(GauntletDungeon.INTERNAL_NAME);
        });
        ETGModConsole.Commands.AddGroup("nukefloor", delegate (string[] args)
        {
            NukeFloor();
        });
        ETGModConsole.Commands.AddGroup("coords", delegate (string[] args)
        {
          Vector2 coords = GameManager.Instance.PrimaryPlayer.specRigidbody.UnitBottomCenter;
          Lazy.DebugLog($"player is at {coords.x}, {coords.y}");
        });
        ETGModConsole.Commands.AddGroup("conduit", delegate (string[] args)
        {
          GameObject conduitPrefab = VFX.Create("conduit");
          GameObject conduit = UnityEngine.Object.Instantiate(conduitPrefab, GameManager.Instance.PrimaryPlayer.CenterPosition, Quaternion.identity);
          Material mat = conduit.GetComponent<tk2dSprite>().renderer.material;
          mat.shader = CwaffShaders.ConduitShader;
          mat.SetTexture("_NoiseTex", CwaffShaders.NoiseTexture);
        });
        ETGModConsole.Commands.AddGroup("pp", delegate (string[] args) // TODO: this command breaks the game on floor load for some reason???
        {
          PlayerController player = GameManager.Instance.PrimaryPlayer;
          GameObject pedestal = UnityEngine.Object.Instantiate(GauntletDungeon.GauntletEntrancePedestalPrefab, player.CenterPosition + new Vector2(0f, 2.0f), Quaternion.identity);
          pedestal.GetComponent<GauntletEntrancePedestal>().Setup((int)Items.MasterRound4);
        });
    }

    internal static void NukeFloor()
    {
        GameManager.Instance.StartCoroutine(NukeFloor_CR());

        static IEnumerator NukeFloor_CR()
        {
            // nuke all rooms
            List<RoomHandler> rooms = GameManager.Instance.Dungeon.data.rooms;
            List<AIActor> enemiesToKill = new();
            for (int i = 0; i < rooms.Count; i++)
            {
                RoomHandler room = rooms[i];
                if (room == null)
                    continue;
                room.ClearReinforcementLayers();
                room.GetActiveEnemies(RoomHandler.ActiveEnemyType.All, ref enemiesToKill);
                for (int k = 0; k < enemiesToKill.Count; k++)
                    if (enemiesToKill[k])
                        enemiesToKill[k].enabled = true;
                yield return null;
                for (int j = 0; j < enemiesToKill.Count; j++)
                    if (enemiesToKill[j])
                        UnityEngine.Object.Destroy(enemiesToKill[j].gameObject);
            }
            Lazy.DebugLog($"floor nuked");
        }
    }

    [HarmonyPatch]
    private class DebugInputPatch // handle debug input
    {
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.Update))]
        static bool Prefix(GameManager __instance)
        {
            if (!C.DEBUG_BUILD)
                return true; // disable debug keys in non-debug builds
            if (!Input.GetKey(KeyCode.RightControl))
                return true; // all debug keys require left control to be held

            PlayerController player = __instance.PrimaryPlayer;
            if (Input.GetKeyDown(KeyCode.S)) // debug stealth
            {
                _DebugStealth = !_DebugStealth;
                player.SetIsStealthed(_DebugStealth, "Debug stealth");
            }

            if (Input.GetKeyDown(KeyCode.C)) // debug camera lock
            {
                _DebugCameraLock = !_DebugCameraLock;
                GameManager.Instance.MainCameraController.OverridePosition = GameManager.Instance.MainCameraController.previousBasePosition;
                GameManager.Instance.MainCameraController.SetManualControl(_DebugCameraLock, true);
            }

            if (Input.GetKeyDown(KeyCode.M)) // acquire mastery token for current gun
            {
                player.AcquireMastery(player.CurrentGun);
                if (player.CurrentGun && player.CurrentGun.gameObject.GetComponent<CwaffGun>() is CwaffGun cg)
                    cg.OnSwitchedToThisGun(); //NOTE: remove this if this causes problems
            }

            if (Input.GetKeyDown(KeyCode.B)) // toggle constructor profiler
            {
                ConstructorProfiler.Toggle();
            }

            if (Input.GetKeyDown(KeyCode.E)) // throw an error immediately
            {
                player.GetComponent<Projectile>().DieInAir();
            }

            if (Input.GetKeyDown(KeyCode.Z)) // set ammo to 1 / max
            {
                Gun gun = player.CurrentGun;
                if (gun.CurrentAmmo > 1)
                    gun.CurrentAmmo = 1;
                else
                    gun.CurrentAmmo = gun.AdjustedMaxAmmo;
            }

            if (Input.GetKeyDown(KeyCode.Alpha0)) // call debug events
            {
                if (_OnDebugKeyPressed != null)
                    _OnDebugKeyPressed();
            }

            if (Input.GetKeyDown(KeyCode.Alpha9)) // toggle HUD
            {
                if (!GameUIRoot.Instance.CoreUIHidden.HasOverride("CG_DEBUG"))
                {
                    GameUIRoot.Instance.HideCoreUI("CG_DEBUG");
                    GameUIRoot.Instance.ToggleLowerPanels(false, false, "CG_DEBUG");
                    Minimap.Instance.ToggleMinimap(false);
                    GameUIRoot.Instance.PauseMenuPanel.GetComponent<PauseMenuController>().ForceHideMetaCurrencyPanel();
                }
                else
                {
                    GameUIRoot.Instance.ShowCoreUI("CG_DEBUG");
                    GameUIRoot.Instance.ToggleLowerPanels(true, false, "CG_DEBUG");
                    Minimap.Instance.ToggleMinimap(false);
                    GameUIRoot.Instance.PauseMenuPanel.GetComponent<PauseMenuController>().ForceRevealMetaCurrencyPanel();
                }
            }

            if (Input.GetKeyDown(KeyCode.Alpha8))
            {
                PrototypeDungeonRoom room = FloorPuzzleRoomController._FloorPuzzleRooms[0];
                // PrototypeDungeonRoom room = ShufflePuzzleRoomController._ShufflePuzzleRooms[0];
                // WeightedRoomCollection winchesterRooms = GameManager.Instance.GlobalInjectionData.entries[0].injectionData.InjectionData[0].roomTable.includedRooms;
                // PrototypeDungeonRoom room = winchesterRooms.elements[1].room;
                if (room != null)
                {
                    System.Console.WriteLine($"generating debug flow with room {room.name}");
                    OneOffDebugDungeonFlow.TestSingleRoom(room);
                    // GameManager.Instance.LoadCustomLevel(GauntletDungeon.INTERNAL_NAME);
                }
                else
                    System.Console.WriteLine($"attempted to generate null room");
                // OneOffDebugDungeonFlow.TestSingleRoom(LoadHelper.LoadAssetFromAnywhere<PrototypeDungeonRoom>("Shrine_DemonFace_Room"));
            }

            return true;
        }
    }
}

// A slightly rewritten version of old Anywhere Mod by stellatedHexahedron
//   blatantly stolen from Apache by me o:
public class FlowCommands {
    private static List<string> knownFlows = new List<string>();
    private static List<string> knownTilesets = new List<string>();
    private static List<string> knownScenes = new List<string>();

    private static string[] ReturnMatchesFromList(string matchThis, List<string> inThis) {
        List<string> result = new List<string>();
        string matchString = matchThis.ToLower();
        foreach (string text in inThis) {
            string textString = text.ToLower();
            bool flag = StringAutocompletionExtensions.AutocompletionMatch(textString, matchString);
            if (flag) { result.Add(textString); }
        }
        return result.ToArray();
    }

    public static void Install() {
        foreach (GameLevelDefinition dungeonFloors in GameManager.Instance.dungeonFloors) {
            if (dungeonFloors.dungeonPrefabPath != null && dungeonFloors.dungeonPrefabPath != string.Empty) {
                knownTilesets.Add(dungeonFloors.dungeonPrefabPath.ToLower());
            }
            if (dungeonFloors.dungeonSceneName != null && dungeonFloors.dungeonSceneName != string.Empty) {
                knownScenes.Add(dungeonFloors.dungeonSceneName.ToLower());
            }
        }

        foreach (GameLevelDefinition customFloors in GameManager.Instance.customFloors) {
            if (customFloors.dungeonPrefabPath != null && customFloors.dungeonPrefabPath != string.Empty) {
                knownTilesets.Add(customFloors.dungeonPrefabPath.ToLower());
            }
            if (customFloors.dungeonSceneName != null && customFloors.dungeonSceneName != string.Empty) {
                knownScenes.Add(customFloors.dungeonSceneName.ToLower());
            }
        }

        ETGModConsole.Commands.AddUnit("load_flow", new Action<string[]>(LoadFlowFunction), new AutocompletionSettings(delegate(int index, string input) {
            if (index == 0) {
                return ReturnMatchesFromList(input.ToLower(), knownFlows);
            } else if (index == 1) {
                return ReturnMatchesFromList(input.ToLower(), knownTilesets);
            } else if (index == 2) {
                return ReturnMatchesFromList(input.ToLower(), knownScenes);
            } else {
                return new string[0];
            }
        }));
    }

    public static void LoadFlowFunction(string[] args) {
        if (args == null | args.Length == 0 | args[0].ToLower() == "help") {
        ETGModConsole.Log("WARNING: this command can crash gungeon! \nIf the game hangs on loading screen, use console to load a different level!\nUsage: load_flow [FLOW NAME] [TILESET NAME]. [TILESET NAME] is optional. Press tab for a list of each.\nOnce you run the command and you press escape, you should see the loading screen. If nothing happens when you use the command, the flow you tried to load doesn't exist or the path to it needs to be manually specified. Example: \"load_flow NPCParadise\".\nIf it hangs on loading screen then the tileset you tried to use doesn't exist, is no longer functional, or the flow uses rooms that are not compatible with the chosen tileset.\nAlso, you should probably know that if you run this command from the breach, the game never gives you the ability to shoot or use active items, so you should probably start a run first.");
        } else if (args != null && args.Length > 3) {
            ETGModConsole.Log("ERROR: Too many arguments specified! DungoenFlow name, dungoen prefab name, and dungoen scene name are the expected arguments!");
        } else {
            bool tilesetSpecified = args.Length > 1;
            bool sceneSpecified = args.Length > 2;

            if (tilesetSpecified && !knownTilesets.Contains(args[1]) && DungeonDatabase.GetOrLoadByName(args[1])) {
                knownTilesets.Add(args[1]);
            }

            bool invalidTileset = tilesetSpecified && !knownTilesets.Contains(args[1]);
            string flowName = args[0].Replace('-', ' ');

            if (invalidTileset) {
                ETGModConsole.Log("Not a valid tileset!");
            } else {
                try {
                    string LogMessage = ("Attempting to load Dungeon Flow \"" + args[0] + "\"");

                    if (tilesetSpecified) { LogMessage += (" with tileset \"" + args[1] + "\""); }
                    if (sceneSpecified) { LogMessage += (" and scene \"" + args[2] + "\""); }
                    LogMessage += ".";
                    // ETGModConsole.Log("Attempting to load Dungeon Flow \"" + args[0] + (tilesetSpecified ? ("\" with tileset \"" + args[1]) : string.Empty) + "\"" + (sceneSpecified ? ("\" and scene " + args[2]) : string.Empty) + ".");
                    ETGModConsole.Log(LogMessage);
                    if (args.Length == 1) {
                        GameManager.Instance.LoadCustomFlowForDebug(flowName);
                    } else if (args.Length == 2) {
                        string tilesetName = args[1];
                        GameManager.Instance.LoadCustomFlowForDebug(flowName, tilesetName);
                    } else if (args.Length == 3) {
                        string tilesetName = args[1];
                        string sceneName = args[2];
                        GameManager.Instance.LoadCustomFlowForDebug(flowName, tilesetName, sceneName);
                    } else {
                        ETGModConsole.Log("If you're trying to go nowhere, you're succeeding.");
                    }
                } catch (Exception ex) {
                    ETGModConsole.Log("WHOOPS! Something went wrong! Most likely you tried to load a broken flow, or the tileset is incomplete and doesn't have the right tiles for the flow.");
                    ETGModConsole.Log("In order to get the game back into working order, the mod is now loading NPCParadise, with the castle tileset.");
                    Debug.Log("WHOOPS! Something went wrong! Most likely you tried to load a broken flow, or the tileset is incomplete and doesn't have the right tiles for the flow.");
                    Debug.Log("In order to get the game back into working order, the mod is now loading NPCParadise, with the castle tileset.");
                    Debug.LogException(ex);
                    GameManager.Instance.LoadCustomFlowForDebug("npcparadise", "Base_Castle", "tt_castle");
                }
            }
        }
    }
}
