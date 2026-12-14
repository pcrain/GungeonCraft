namespace CwaffingTheGungy;

[HarmonyPatch]
internal static class GauntletPatches
{
  private static bool _ProcessingDuplicitousCopy = false;
  private static bool _HandlingProjectileDamage = false;

  [HarmonyPatch(typeof(AIActor), nameof(AIActor.OnEngaged))]
  [HarmonyPrefix]
  private static void AIActorOnEngagedPrefix(AIActor __instance, bool isReinforcement, ref bool __state)
  {
    // __state indicates the enemy should not be duplicated
    __state = __instance.m_hasBeenEngaged;
  }

  private static void FerocifyBehavior(AttackBehaviorBase behavior)
  {
    if (behavior is AttackBehaviorGroup agb)
    {
      foreach (var agi in agb.AttackBehaviors)
        FerocifyBehavior(agi.Behavior);
      return;
    }
    if (behavior is not BasicAttackBehavior bab)
      return;
    bab.AttackCooldown = 0.0f;
    bab.Cooldown = 0.0f;
    bab.CooldownVariance = 0.0f;
    bab.GroupCooldown = 0.0f;
    bab.GlobalCooldown = 0.0f;
    bab.InitialCooldown = 0.0f;
    bab.InitialCooldownVariance = 0.0f;
    bab.m_cooldownTimer = 0.0f;
    bab.m_ignoreGlobalCooldown = true;
  }

  [HarmonyPatch(typeof(AIActor), nameof(AIActor.OnEngaged))]
  [HarmonyPostfix]
  private static void AIActorOnEngagedPostfix(AIActor __instance, bool isReinforcement, ref bool __state)
  {
    if (GauntletChallengeController.ActiveChallenge == GauntletPath.NONE)
      return;
    if (__instance.IsHarmlessEnemy || __instance.CompanionOwner || __instance.healthHaver is not HealthHaver hh || hh.IsBoss || hh.IsSubboss)
      return; // don't affect bosses
    __instance.ApplyGauntletShader(GauntletChallengeController.ActiveChallenge);
    switch (GauntletChallengeController.ActiveChallenge)
    {
      case GauntletPath.FEROCITY:
      {
        if (__instance.knockbackDoer is KnockbackDoer kb)
          kb.SetImmobile(true, "ferocity");
        if (__instance.behaviorSpeculator is BehaviorSpeculator bs)
        {
          bs.ImmuneToStun = true;
          bs.AttackCooldown = 0.0f;
          bs.GlobalCooldown = 0.0f;
          foreach (AttackBehaviorBase behavior in bs.AttackBehaviors)
            FerocifyBehavior(behavior);
        }
        if (__instance.aiAnimator is AIAnimator anim)
        {
          anim.SuppressHitStates = true;
          anim.HitReactChance = 0.0f;
        }
        __instance.ImmuneToAllEffects = true;
        hh.flashesOnDamage = false;
        break;
      }
      case GauntletPath.DUPLICITY:
      {
        if (__state || _ProcessingDuplicitousCopy || __instance.gameObject.GetComponent<DuplicitousEnemy>())
          return; // was already engaged or was already a duplicate
        GameManager.Instance.StartCoroutine(BecomeDuplicitous(__instance));
        break;
      }
      case GauntletPath.ALACRITY:
      {
        __instance.LocalTimeScale *= 2.0f;
        __instance.gameObject.AddComponent<AlacritousEnemy>().Setup();
        break;
      }
      default:
        break;
    }
  }

  /// <summary>Make projectiles undodgeable</summary>
  [HarmonyPatch(typeof(Projectile), nameof(Projectile.OnPreCollision))]
  [HarmonyILManipulator]
  private static void ProjectileOnPreCollisionPatchIL(ILContext il)
  {
      ILCursor cursor = new ILCursor(il);
      for (int i = 0; i < 2; ++i) // we want the second instance
        if (!cursor.TryGotoNext(MoveType.After,
          instr => instr.MatchCallvirt<tk2dSpriteAnimator>(nameof(tk2dSpriteAnimator.QueryInvulnerabilityFrame))
          ))
            return;

      cursor.Emit(OpCodes.Ldarg_3);
      cursor.CallPrivate(typeof(GauntletPatches), nameof(CheckUndodgeableProjectile));
  }

  /// <summary>Make beams undodgeable</summary>
  /// <summary>Deactivate particles systems when the projectile transform is no longer active</summary>
  [HarmonyPatch(typeof(BasicBeamController), nameof(BasicBeamController.HandleBeamFrame))]
  [HarmonyILManipulator]
  private static void BasicBeamControllerHandleBeamFramePatchIL(ILContext il)
  {
      ILCursor cursor = new ILCursor(il);
      if (!cursor.TryGotoNext(MoveType.After,
        instr => instr.MatchStloc(71),
        instr => instr.MatchLdloc(71),
        instr => instr.MatchCall<UnityEngine.Object>("op_Implicit")
        ))
        return;

      cursor.Emit(OpCodes.Ldloc, 71); // PlayerController
      cursor.CallPrivate(typeof(GauntletPatches), nameof(CheckUndodgeableBeam));
  }

  [HarmonyPatch(typeof(Projectile), nameof(Projectile.HandleDamage))]
  [HarmonyPrefix]
  private static void ProjectileHandleDamagePrefix(Projectile __instance)
  {
      _HandlingProjectileDamage = true;
  }

  [HarmonyPatch(typeof(Projectile), nameof(Projectile.HandleDamage))]
  [HarmonyPostfix]
  private static void ProjectileHandleDamagePostfix(Projectile __instance)
  {
      _HandlingProjectileDamage = false;
  }

  [HarmonyPatch(typeof(BasicBeamController), nameof(BasicBeamController.FrameUpdate))]
  [HarmonyPrefix]
  private static void BasicBeamControllerFrameUpdatePrefix(BasicBeamController __instance)
  {
      _HandlingProjectileDamage = true;
  }

  [HarmonyPatch(typeof(BasicBeamController), nameof(BasicBeamController.FrameUpdate))]
  [HarmonyPostfix]
  private static void BasicBeamControllerFrameUpdatePostfix(BasicBeamController __instance)
  {
      _HandlingProjectileDamage = false;
  }

  /// <summary>Make projectiles undodgeable</summary>
  [HarmonyPatch(typeof(tk2dSpriteAnimator), nameof(tk2dSpriteAnimator.QueryInvulnerabilityFrame))]
  [HarmonyPostfix]
  private static void tk2dSpriteAnimatorQueryInvulnerabilityFramePatchIL(tk2dSpriteAnimator __instance, ref bool __result)
  {
    if (__result && _HandlingProjectileDamage && GauntletChallengeController.ActiveChallenge == GauntletPath.TEMERITY
      && __instance.gameObject.transform.parent is Transform t && t.gameObject.GetComponent<PlayerController>())
    {
      __result = false;
    }
  }

  [HarmonyPatch(typeof(SilencerInstance), nameof(SilencerInstance.DestroyBulletsInRange))]
  [HarmonyPrefix]
  private static bool DestroyBulletsInRangePrefix()
  {
      if (GauntletChallengeController.ActiveChallenge == GauntletPath.TEMERITY)
        return false; // blanks don't work
      return true;
  }

  [HarmonyPatch(typeof(SilencerInstance), nameof(SilencerInstance.TriggerSilencer))]
  [HarmonyPrefix]
  private static void TriggerSilencerPrefix(SilencerInstance __instance, ref float maxRadius)
  {
      if (GauntletChallengeController.ActiveChallenge == GauntletPath.TEMERITY && maxRadius > 10f)
        maxRadius = 10f; // a maxRadius of 10 or less doesn't destroy projectiles immediately, only via DestroyBulletsInRange
  }

  private static bool CheckUndodgeableProjectile(bool skipCollision, SpeculativeRigidbody body)
  {
    if (GauntletChallengeController.ActiveChallenge == GauntletPath.TEMERITY && body.gameActor is PlayerController)
      return false;
    return skipCollision;
  }

  private static bool CheckUndodgeableBeam(bool skipCollision, PlayerController player)
  {
    if (GauntletChallengeController.ActiveChallenge == GauntletPath.TEMERITY && player)
      return false;
    return skipCollision;
  }

  private static IEnumerator BecomeDuplicitous(AIActor actor)
  {
    const int NUM_COPIES = 2;

    RoomHandler room = actor.ParentRoom;
    if (room == null)
    {
      Lazy.DebugConsoleLog($"tried to duplicate in invalid room!");
      yield break;
    }

    while (actor.State != AIActor.ActorState.Normal)
      yield return null;

    _ProcessingDuplicitousCopy = true;
    AIActor actorPrefab = EnemyDatabase.GetOrLoadByGuid(actor.EnemyGuid);
    for (int i = 0; i < NUM_COPIES; ++i)
    {
      IntVector2? bestSpawnLocation = null;
      for (int j = 0; j < 10 && !bestSpawnLocation.HasValue; ++j)
        bestSpawnLocation = room.GetRandomAvailableCell(actorPrefab.Clearance, actorPrefab.PathableTiles, false);
      AIActor clone = AIActor.Spawn(
          prefabActor     : actorPrefab,
          position        : bestSpawnLocation ?? room.GetRandomVisibleClearSpot(2, 2),
          source          : room,
          correctForWalls : true, //NOTE: could possibly be false, Chain Gunners don't have good offsets when spawned like this
          awakenAnimType  : AIActor.AwakenAnimationType.Spawn
          );
      if (!clone)
        continue;

      // REFACTOR: a lot of this was stripped from Replicant.Create() and should probably be reunified
      clone.PreventBlackPhantom = true;
      clone.gameObject.AddComponent<DuplicitousEnemy>().Setup(actor);
      clone.SkipOnEngaged();
      clone.SpawnInInstantly();
      if (GameManager.Instance.PrimaryPlayer is PlayerController p1 && p1.specRigidbody)
          clone.specRigidbody.RegisterSpecificCollisionException(p1.specRigidbody);
      if (GameManager.Instance.CurrentGameType == GameManager.GameType.COOP_2_PLAYER)
          if (GameManager.Instance.SecondaryPlayer is PlayerController p2 && p2.specRigidbody)
              clone.specRigidbody.RegisterSpecificCollisionException(p2.specRigidbody);
      clone.specRigidbody.CollideWithOthers = false;
      clone.specRigidbody.Initialize();
      if (clone.healthHaver)
      {
        clone.healthHaver.SetHealthMaximum(999999f);
        clone.healthHaver.FullHeal();
        clone.healthHaver.vulnerable = false;
      }

      clone.ApplyGauntletShader(GauntletPath.DUPLICITY);
      actor.sprite.DuplicitousAfterImageTrail(actor.sprite.WorldBottomCenter, clone.sprite.WorldBottomCenter, optionalPalette: actor.optionalPalette);
    }

    _ProcessingDuplicitousCopy = false;
    yield break;
  }

  /// <summary>Prevent duplicitous enemies' beams from hitting the player</summary>
  [HarmonyPatch(typeof(AIBeamShooter), nameof(AIBeamShooter.LateUpdate))]
  internal static class AIBeamShooterLateUpdatePatch
  {
      private static void Postfix(AIBeamShooter __instance)
      {
        if (__instance.m_laserBeam && GauntletChallengeController.ActiveChallenge == GauntletPath.DUPLICITY && __instance.m_laserBeam.HitsPlayers)
          if (__instance.gameObject.GetComponent<DuplicitousEnemy>())
            __instance.m_laserBeam.HitsPlayers = false;
      }
  }
}

/// <summary>Adjusting the spacing between paths in the Gauntlet</summary>
[HarmonyPatch(typeof(LoopFlowBuilder), nameof(LoopFlowBuilder.AttachWarpCanvasToLayout), MethodType.Enumerator)]
internal static class LoopFlowBuilderAttachWarpCanvasToLayoutPatch
{
    private static bool _PlacedGauntletEntranceThisFloor = false;

    [HarmonyILManipulator]
    private static void OnSpewContentsOntoGroundIL(ILContext il, MethodBase original)
    {
        ILCursor cursor = new ILCursor(il);
        Type ot = original.DeclaringType;
        if (!cursor.TryGotoNext(MoveType.Before, instr => instr.MatchStfld(ot, ot.GetEnumeratorFieldName("canvasDistanceApart"))))
            return;
        cursor.Emit(OpCodes.Ldarg_0); // LoopFlowBuilder IEnumerator class
        cursor.Emit(OpCodes.Ldfld, ot.GetEnumeratorField("$this")); // load actual "$this" field / LoopFlowBuilder itself
        cursor.Emit(OpCodes.Ldarg_0); // LoopFlowBuilder IEnumerator class
        cursor.Emit(OpCodes.Ldfld, ot.GetEnumeratorField("externalNode"));
        cursor.Emit(OpCodes.Ldarg_0); // LoopFlowBuilder IEnumerator class
        cursor.Emit(OpCodes.Ldfld, ot.GetEnumeratorField("internalNode"));
        cursor.CallPrivate(typeof(LoopFlowBuilderAttachWarpCanvasToLayoutPatch), nameof(AdjustSpacing));
    }

    private static int AdjustSpacing(int originalSpacing, LoopFlowBuilder builder, BuilderFlowNode externalNode, BuilderFlowNode internalNode)
    {
      const int GAUNTLET_PATH_SPACING = 30;
      if (internalNode != null && internalNode.instanceRoom != null && internalNode.instanceRoom.area != null && internalNode.instanceRoom.area.prototypeRoom != null)
      {
        string roomName = internalNode.instanceRoom.area.prototypeRoom.name;
        if (roomName == GauntletDungeon._GRAND_ENTRANCE_ROOM_NAME)
        {
          Lazy.DebugConsoleLog($"placing warp wing for {roomName}");
          _PlacedGauntletEntranceThisFloor = true; // make sure we have ample space all around the entrance
          CwaffEvents.OnFloorEnded -= OnFloorEnded;
          CwaffEvents.OnFloorEnded += OnFloorEnded;
        }
      }
      if (_PlacedGauntletEntranceThisFloor || builder.IsBuildingGauntlet())
        return originalSpacing + GAUNTLET_PATH_SPACING; // space the individual paths far apart on the gauntlet floor
      return originalSpacing;
    }

    private static void OnFloorEnded()
    {
        CwaffEvents.OnFloorEnded -= OnFloorEnded;
        _PlacedGauntletEntranceThisFloor = false;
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

/// <summary>Destroy other Gauntlet reward pedestals when one has been selected</summary>
[HarmonyPatch(typeof(RewardPedestal), nameof(RewardPedestal.Interact))]
internal static class RewardPedestalInteractPatch
{
    private static void Prefix(RewardPedestal __instance, PlayerController player)
    {
        if (!__instance.pickedUp && __instance.gameObject.GetComponent<YouMayChooseOnlyOne>() is YouMayChooseOnlyOne ymcoo)
          ymcoo.OneHasBeenChosen();
    }
}

/// <summary>Prevent wall mimcs from spawning in the Gauntlet</summary>
[HarmonyPatch(typeof(Dungeon), nameof(Dungeon.PlaceWallMimics))]
internal static class DungeonPlaceWallMimicsPatch
{
    private static bool Prefix(Dungeon __instance)
    {
      return !GameManager.Instance.IsInGauntlet();
    }
}

/// <summary>Make beams that collide with walls spawn projectiles during tenacity challenge.</summary>
[HarmonyPatch(typeof(BasicBeamController), nameof(BasicBeamController.FindBeamTarget))]
internal static class BasicBeamControllerFindBeamTargetPatch
{
    private const float _MIN_BEAM_PROJ_SPEED = 10.0f;
    private const float _MAX_BEAM_PROJ_SPEED = 70.0f;

    private static float _TenaciousBeamNextTime = 0.0f;

    private static void Postfix(BasicBeamController __instance, Vector2 origin, Vector2 direction, float distance, int collisionMask,
      Vector2 targetPoint, Vector2 targetNormal, SpeculativeRigidbody hitRigidbody, PixelCollider hitPixelCollider,
      List<PointcastResult> boneCollisions, Func<SpeculativeRigidbody, bool> rigidbodyExcluder,
      SpeculativeRigidbody[] ignoreRigidbodies, ref bool __result)
    {

      if (!__result)
        return; // no collisions with walls or otherwise, nothing to do
      if (hitRigidbody)
        return; // hit something, nothing to do
      if (GauntletChallengeController.ActiveChallenge != GauntletPath.TENACITY)
        return; // challenge not active, nothing to do
      if (__instance.Owner is not PlayerController player)
        return; // owner isn't a player, nothing to do
      if (targetNormal.x == 0 && targetNormal.y == 0)
        return; // no wall collision either, nothing to do
      float now = BraveTime.ScaledTimeSinceStartup;
      if (now < _TenaciousBeamNextTime)
        return;
      if (__instance.projectile is not Projectile proj)
        return;
      // delay the next projectile spawn until a reasonable amount of time based on the beam's tick damage
      _TenaciousBeamNextTime = now + Mathf.Clamp(5f / Mathf.Max(1f, proj.baseData.damage), 0.1f, 1.0f);
      // do adjust for turbo mode in this version since the projectile hasn't spawned yet
      GauntletChallengeController.SpawnTenaciousProjectile(player, targetPoint,
        Mathf.Clamp(proj.baseData.speed, _MIN_BEAM_PROJ_SPEED, _MAX_BEAM_PROJ_SPEED), 1, adjustForTurboMode: true);
    }
}

/// <summary>Detect when mastery rounds have spawned in via a reward pedestal</summary>
[HarmonyPatch(typeof(RewardPedestal), nameof(RewardPedestal.DetermineContents))]
internal static class RewardPedestalDetermineContentsPatch
{
    private static void Postfix(RewardPedestal __instance)
    {
      if (!__instance.contents || __instance.contents.GetComponent<BasicStatPickup>() is not BasicStatPickup bsp)
        return;
      if (!bsp.IsMasteryToken)
        return;
      if (__instance.gameObject.GetComponent<GauntletEntrancePedestal>())
        return; // exclude the entrance pedestal itself
      CwaffRunData.Instance.masteryRoundAbandoned = __instance.contents.PickupObjectId;
    }
}

/// <summary>Detect when mastery rounds have been taken from a reward pedestal</summary>
[HarmonyPatch(typeof(RewardPedestal), nameof(RewardPedestal.Interact))]
internal static class RewardPedestalInteractPostfixPatch
{
    private static void Postfix(RewardPedestal __instance)
    {
      if (!__instance.contents || __instance.contents.PickupObjectId != CwaffRunData.Instance.masteryRoundAbandoned)
        return;
      CwaffRunData.Instance.masteryRoundAbandoned = -1;
    }
}

/// <summary>Make sure enemies like Minelets reapply their gauntlet shaders after un-transforming</summary>
[HarmonyPatch(typeof(TransformBehavior), nameof(TransformBehavior.EndState))]
internal static class TransformBehaviorEndStatePatch
{
    private static void Postfix(TransformBehavior __instance)
    {
      GauntletPath path = GauntletChallengeController.ActiveChallenge;
      if (path != GauntletPath.NONE && __instance.m_aiActor is AIActor actor)
        actor.ApplyGauntletShader(path);
    }
}

/// <summary>Make MakeLookLikeEnemyBullet() apply gauntlet shaders during temerity challenge</summary>
[HarmonyPatch(typeof(Projectile), nameof(Projectile.MakeLookLikeEnemyBullet))]
internal static class ProjectileMakeLookLikeEnemyBulletPatch
{
    private static bool Prefix(Projectile __instance)
    {
      if (GauntletChallengeController.ActiveChallenge == GauntletPath.TEMERITY)
      {
        __instance.gameObject.GetOrAddComponent<EnemyProjectileTemerifier>();
        return false;
      }
      return true;
    }
}

/// <summary>Prevent Gauntlet's secret reward room from opening until we manually open it.</summary>
[HarmonyPatch(typeof(SecretRoomManager), nameof(SecretRoomManager.InitializeForStyle))]
internal static class SecretRoomManagerInitializeForStylePatch
{
    private static void Prefix(SecretRoomManager __instance)
    {
        if (__instance.room == null || __instance.room.GetRoomName() != "gauntlet_treasure_room")
          return;

        __instance.revealStyle = SecretRoomManager.SecretRoomRevealStyle.FireplacePuzzle;
        GauntletChallengeController.TreasureRoom = __instance.room;
    }
}

/// <summary>Silence the usual reveal sounds when opening the door</summary>
[HarmonyPatch(typeof(SecretRoomManager), nameof(SecretRoomManager.OpenDoor))]
internal static class SecretRoomManagerOpenDoorPatch
{
  [HarmonyILManipulator]
  private static void SecretRoomManagerOpenDoorPatchIL(ILContext il)
  {
      ILCursor cursor = new ILCursor(il);
      ILLabel skipSoundsLabel = cursor.DefineLabel();
      cursor.Emit(OpCodes.Ldarg_0); // SecretRoomManager
      cursor.CallPrivate(typeof(SecretRoomManagerOpenDoorPatch), nameof(IsGauntletTreasureRoom));
      cursor.Emit(OpCodes.Brtrue, skipSoundsLabel);
      if (!cursor.TryGotoNext(MoveType.Before,
        instr => instr.MatchLdarg(0),
        instr => instr.MatchLdcI4(1)
        ))
        return;
      cursor.MarkLabel(skipSoundsLabel);
  }

  private static bool IsGauntletTreasureRoom(SecretRoomManager manager)
  {
    return manager.room != null && manager.room.GetRoomName() == "gauntlet_treasure_room";
  }
}

/// <summary>Handle dynamically placing the Tattered Note onto the shop table</summary>
[HarmonyPatch]
internal static class ShopSubsidiaryZoneHandleSetupPatch
{
    private const float _TATTERED_NOTE_SPAWN_CHANCE = 0.01f;

    private static bool _TriedToFillSlot = false;

    private static void ClearEmptySlotData() => _TriedToFillSlot = false;

    [HarmonyPatch(typeof(ShopSubsidiaryZone), nameof(ShopSubsidiaryZone.HandleSetup), typeof(BaseShopController), typeof(RoomHandler), typeof(List<GameObject>), typeof(List<ShopItemController>))]
    [HarmonyILManipulator]
    private static void ShopSubsidiaryZoneHandleSetupPatchIL(ILContext il)
    {
        ILCursor cursor = new ILCursor(il);
        cursor.CallPrivate(typeof(ShopSubsidiaryZoneHandleSetupPatch), nameof(ClearEmptySlotData));
        if (!cursor.TryGotoNext(MoveType.After,
          instr => instr.MatchLdloc(4),
          instr => instr.MatchAdd()
          ))
            return;

        cursor.Emit(OpCodes.Ldarg_0); // ShopSubsidiaryZone this
        cursor.Emit(OpCodes.Ldarg_3); // List<GameObject> shopItemObjects
        cursor.CallPrivate(typeof(ShopSubsidiaryZoneHandleSetupPatch), nameof(FillInEmptySlotWithTatteredNote));
    }

    private static int FillInEmptySlotWithTatteredNote(int slot, ShopSubsidiaryZone zone, List<GameObject> shopItemObjects)
    {
      if (_TriedToFillSlot || !zone.IsShopRoundTable || shopItemObjects[slot] != null)
        return slot;
      _TriedToFillSlot = true;
    #if !DEBUG
      if (UnityEngine.Random.value > _TATTERED_NOTE_SPAWN_CHANCE)
        return slot;
    #endif
      // Lazy.DebugConsoleLog($"filling slot {slot}");
      shopItemObjects[slot] = Lazy.Pickup<TatteredNote>().gameObject;
      return slot;
    }
}
