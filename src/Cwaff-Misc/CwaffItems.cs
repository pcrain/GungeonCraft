namespace CwaffingTheGungy;

public interface ICwaffItem
{
  public void OnFirstPickup(PlayerController player);
}

public abstract class CwaffPassive : PassiveItem, ICwaffItem
{
  public override void Pickup(PlayerController player)
  {
    if (!this.m_pickedUpThisRun) // must come before base.Pickup()
      OnFirstPickup(player);
    base.Pickup(player);
  }

  public virtual void OnFirstPickup(PlayerController player)
  {

  }
}

public abstract class CwaffActive: PlayerItem, ICwaffItem
{
  public override void Pickup(PlayerController player)
  {
    if (!this.m_pickedUpThisRun) // must come before base.Pickup()
      OnFirstPickup(player);
    base.Pickup(player);
  }

  public virtual void OnFirstPickup(PlayerController player)
  {

  }
}

public abstract class CwaffGun: GunBehaviour, ICwaffItem, IGunInheritable/*, ILevelLoadedListener*/
{
  private const string _DEFAULT_BARREL_OFFSET = "__default";
  private static Dictionary<string, Dictionary<string, List<Vector3>>> _BarrelOffsetCache = new();

  private bool                              _hasReloaded               = true;  // whether we have finished reloading
  private bool                              _usesDynamicBarrelPosition = false; // whether the gun uses dynamic barrel offsets
  private Dictionary<string, List<Vector3>> _barrelOffsets             = null;  // list of dynamic barrel offsets for each of a gun's animations
  private Vector3                           _defaultBarrelOffset       = Vector3.zero; // the default barrel offset for guns with dynamic offsets
  private ModuleShootData                   _cachedShootData           = null; // cached firing data for getting info on extant beams, etc.
  private int                               _cachedMasteryTokenId      = -2;   // cached mastery token id
  private tk2dSprite                        _masterySprite             = null; // attached sprite for mastery shader effects
  private int                               _lastSpinupFrame           = 0;    // frame we last decremented spinup time, to avoid double-counting

  protected float                           _spinupRemaining           = 0.0f; // the remaining time a gun must spin up before firing

  public  bool                              hideAmmo                   = false;  // whether our ammo display is visible
  public  bool                              suppressReloadLabel        = false;  // whether to suppress reload label when out of ammo
  public  float                             percentSpeedWhileFiring    = 1.0f;   // max relative speed the player can move while firing the gun
  public  float                             percentSpeedWhileCharging  = 1.0f;   // max relative speed the player can move while charging the gun
  public  float                             percentSpeedWhileReloading = 1.0f;   // max relative speed the player can move while reloading the gun
  public  float                             percentSpeedWhileHolding   = 1.0f;   // max relative speed the player can move while holding the gun normally
  public  bool                              preventRollingWhenCharging = false;  // whether holding the gun prevents the player from dodge rolling
  public  bool                              preventDuctTape            = false;  // whether we should forcibly prevent this gun from being duct taped
  public  float                             spinupTime                 = 0.0f;   // the amount of time it takes an automatic weapon to start firing
  public  string                            spinupSound                = null;   // the sound to play while an automatic gun is spinning up
  public  bool                              continuousFireAnimation    = false;  // if true, don't restart shooting animation when firing bullet
  public  bool                              useSmoothReload            = false;  // if true, synchronize reload animation with reload speed
  public  float                             smoothReloadOffset         = 0f;     // time between reloading finishing visually and functionally
  public  bool                              canAttackWhileRolling      = false;  // if true, allows the player to fire the gun while dodge rolling
  public  bool                              preventVolleyModifications = false;  // if true, prevents gun from applying volley modifications (e.g. Scattershot)
  public  bool                              suppressReloadAnimations   = false;  // if true, suppresses all reload animations for the gun from auto-playing
  public  bool                              suppressFireAnimations     = false;  // if true, suppresses all fire animations for the gun from auto-playing
  public  bool                              manuallyHandleCooldown     = false;  // if true, we manually handle cooldown and prohibit calling TriggerModuleCooldown()

  public  bool                              Mastered {get; private set;}         // whether the gun has been mastered

  public static void SetUpDynamicBarrelOffsets(Gun gun)
  {
    var d = _BarrelOffsetCache[gun.GetUnmodifiedDisplayName()] = new();
    //WARNING: can't do idle animation since it breaks loading with trimmed sprites
    SetUpDefaultDynamicBarrelOffset(d, gun);
    SetUpDynamicBarrelOffsetsForAnimation(d, gun, gun.chargeAnimation);
    SetUpDynamicBarrelOffsetsForAnimation(d, gun, gun.reloadAnimation);
    SetUpDynamicBarrelOffsetsForAnimation(d, gun, gun.shootAnimation);
    SetUpDynamicBarrelOffsetsForAnimation(d, gun, gun.shootAnimation);
  }

  private static void SetUpDefaultDynamicBarrelOffset(Dictionary<string, List<Vector3>> d, Gun gun)
  {
    d[_DEFAULT_BARREL_OFFSET] = new(){ gun.barrelOffset.localPosition };
  }

  internal static void SetUpDynamicBarrelOffsetsForExtraAnimation(Gun gun, string anim)
  {
    SetUpDynamicBarrelOffsetsForAnimation(_BarrelOffsetCache[gun.GetUnmodifiedDisplayName()], gun, anim);
  }

  private static void SetUpDynamicBarrelOffsetsForAnimation(Dictionary<string, List<Vector3>> d, Gun gun, string anim)
  {
    if (!string.IsNullOrEmpty(anim))
      d[anim] = gun.GetBarrelOffsetsForAnimation(anim);
  }

  private void Start()
  {
    // Load dynamic barrel offsets if we have any registered
    if (_BarrelOffsetCache.TryGetValue(this.gun.GetUnmodifiedDisplayName(), out var barrelOffsets))
    {
      this._usesDynamicBarrelPosition = true;
      this._barrelOffsets             = barrelOffsets;
      this._defaultBarrelOffset       = barrelOffsets[_DEFAULT_BARREL_OFFSET][0];
    }
  }

  internal bool CanBeMastered()
  {
    if (this._cachedMasteryTokenId < -1)
      this._cachedMasteryTokenId = this.gun.MasteryTokenId();
    return this._cachedMasteryTokenId >= 0;
  }

  internal void DoMasteryChecks(PlayerController player)
  {
    bool wasMastered = this.Mastered;
    if (this._cachedMasteryTokenId < -1)
      this._cachedMasteryTokenId = this.gun.MasteryTokenId();
    bool isMastered = this.Mastered = (player && player.HasPassive(this._cachedMasteryTokenId));
    if (wasMastered == isMastered)
      return;

    OnMasteryStatusChanged();
    if (isMastered)
      SetUpMasteryShaders();
  }

  private void SetUpMasteryShaders()
  {
    if (this._masterySprite)
      return;
    if (this.gun.gameObject.transform.Find("mastery renderer") is Transform t)
      this._masterySprite = t.gameObject.GetComponent<tk2dSprite>();
    else
      this._masterySprite = new GameObject("mastery renderer", typeof(tk2dSprite)).GetComponent<tk2dSprite>();
    this.gun.sprite.AttachRenderer(this._masterySprite);
    this._masterySprite.SetSprite(this.gun.sprite.collection, this.gun.sprite.spriteId);
    this._masterySprite.usesOverrideMaterial = true;
    Transform baseTransform = this.gun.sprite.transform;
    Transform newTransform = this._masterySprite.transform;
    newTransform.position = baseTransform.position;
    newTransform.rotation = baseTransform.rotation;
    newTransform.parent = baseTransform;
    AddMasteryShaders(this._masterySprite.renderer.material);
    UpdateMasteryShaders();
  }

  private static void AddMasteryShaders(Material mat)
  {
    mat.shader = CwaffShaders.ElectricShader;
    mat.SetColor("_ZapColor", new Color(1.0f, 0.3f, 0.0f, 1.0f));
    mat.SetFloat("_Fade", 0.0f);
    mat.SetFloat("_NoiseOffset", 0.75f);
    mat.SetTexture("_ShaderTex", CwaffShaders.NoiseTexture);
    mat.SetFloat("_Strength", 2.0f);
    mat.SetFloat("_Size", 8.0f);
    mat.SetFloat(CwaffVFX._EmissivePowerId, 2f);
  }

  private void UpdateMasteryShaders()
  {
    if (!this._masterySprite)
      return;
    if (!this.gun.sprite.renderer.enabled)
    {
      this._masterySprite.renderer.enabled = false;
      return;
    }
    this._masterySprite.renderer.enabled = true;
    this._masterySprite.SetSprite(this.gun.sprite.collection, this.gun.sprite.spriteId);
    Transform baseTransform = this.gun.sprite.transform;
    Transform newTransform = this._masterySprite.transform;
    newTransform.position = baseTransform.position;
    newTransform.rotation = baseTransform.rotation;
    newTransform.localScale = baseTransform.localScale;
    this._masterySprite.FlipY = this.gun.sprite.FlipY;
  }

  public override void OnDestroy()
  {
    if (this.PlayerOwner is PlayerController player)
    {
      player.GunChanged -= this.OnGunsChanged;
      player.OnTriedToInitiateAttack -= this.OnTriedToInitiateAttack;
    }
    base.OnDestroy();
    if (this._masterySprite)
    {
      this._masterySprite.transform.parent = null;
      if (this.gun && this.gun.sprite)
        this.gun.sprite.DetachRenderer(this._masterySprite);
      UnityEngine.Object.Destroy(this._masterySprite.gameObject);
    }
  }

  /// <summary>Called when the player obtains or loses a mastery for the gun</summary>
  public virtual void OnMasteryStatusChanged()
  {
  }

  /// <summary>Called whenever the player attempts to throw the gun. Returns true if throwing the gun should be allowed.</summary>
  public virtual bool OnAttemptedGunThrow()
  {
    return true;
  }

  /// <summary>Called when determining what to play for the shoot animation</summary>
  public virtual void OverrideShootAnimation(ref string overrideAnimation)
  {
  }

  /// <summary>Called in HandleSpecificInitialGunShoot() when determining if a module should be allowed to fire</summary>
  public virtual bool IsModuleActive(ProjectileModule module)
  {
    return true;
  }

  /// <summary>Called any time a gun is picked up by a player during a run</summary>
  public override void OnPlayerPickup(PlayerController player)
  {
    if (!this.EverPickedUp)
      OnFirstPickup(player);
    base.OnPlayerPickup(player);

    player.GunChanged -= this.OnGunsChanged;
    player.GunChanged += this.OnGunsChanged;

    DoMasteryChecks(player);
  }

  /// <summary>Called the first time a gun is picked up by a player during a run</summary>
  public virtual void OnFirstPickup(PlayerController player)
  {
    //NOTE: fix a vanilla issue where guns' associatedItemChanceMods data is ignored
    if (this.gun.associatedItemChanceMods != null)
      foreach(LootModData mod in this.gun.associatedItemChanceMods)
        player.lootModData.Add(mod);
  }

  /// <summary>
  /// OnGunsChanged() is called when the player changes the current gun.
  /// </summary>
  /// <param name="previous">The previous current gun.</param>
  /// <param name="current">The new current gun.</param>
  /// <param name="newGun">True if the gun was changed because player picked up a new gun.</param>
  public void OnGunsChanged(Gun previous, Gun current, bool newGun)
  {
    if (previous != this.gun && current == this.gun)
        this.OnSwitchedToThisGun();
    if (previous == this.gun && current != this.gun)
        this.OnSwitchedAwayFromThisGun();
    DoMasteryChecks(this.PlayerOwner);
  }

  /// <summary>
  /// OnTriedToInitiateAttack() is called when the player tries to initiate an attack with this gun.
  /// </summary>
  public virtual void OnTriedToInitiateAttack(PlayerController player)
  {

  }

  // NOTE: unused for now, uncomment this and patch below if needed
  /// <summary>
  /// DetermineTieredModule() is called for guns with ModulesAreTiers == true before any attack is fired to determine the module to use
  /// Return >= 0 to select a specific tier, or -1 to keep the current tier
  /// </summary>
  // public virtual int DetermineTierForAttack(PlayerController player, ProjectileVolleyData volley)
  // {
  //   return -1;
  // }

  /// <summary>
  /// OnSwitchedToThisGun() when the player switches to this behaviour's affected gun.
  /// </summary>
  public virtual void OnSwitchedToThisGun()
  {
    this.gun.PreventNormalFireAudio = true;
    if (gun.spriteAnimator.GetClipByName(gun.shootAnimation) is tk2dSpriteAnimationClip clip)
      this.gun.OverrideNormalFireAudioEvent = clip.frames[0].eventAudio;
    if (this.PlayerOwner is PlayerController player)
    {
      player.OnTriedToInitiateAttack -= this.OnTriedToInitiateAttack;
      player.OnTriedToInitiateAttack += this.OnTriedToInitiateAttack;
    }
  }

  /// <summary>
  /// OnSwitchedToThisGun() when the player switches away from this behaviour's affected gun.
  /// </summary>
  public virtual void OnSwitchedAwayFromThisGun()
  {
    foreach (CwaffReticle ret in base.gameObject.GetComponents<CwaffReticle>())
      ret.HideImmediately();
    if (this.PlayerOwner is PlayerController player)
      player.OnTriedToInitiateAttack -= this.OnTriedToInitiateAttack;
  }

  public override void OnDroppedByPlayer(PlayerController player)
  {
      base.OnDroppedByPlayer(player);
      foreach (CwaffReticle ret in base.gameObject.GetComponents<CwaffReticle>())
        ret.HideImmediately();
      player.GunChanged -= this.OnGunsChanged;
      player.OnTriedToInitiateAttack -= this.OnTriedToInitiateAttack;
  }

  public override void Update()
  {
    base.Update();
    if (this.gun && !this.gun.IsReloading)
        this._hasReloaded = true;
    if (this._usesDynamicBarrelPosition)
      AdjustBarrelPosition();
    UpdateMasteryShaders();
  }

  private void AdjustBarrelPosition()
  {
    if (!this.gun || this.gun.spriteAnimator is not tk2dSpriteAnimator animator)
      return;
    if (animator.currentClip is not tk2dSpriteAnimationClip clip)
      return;
    if (this._barrelOffsets.TryGetValue(clip.name, out List<Vector3> offsets) && clip.frames.Length > 0)
      this.gun.barrelOffset.localPosition = offsets[Mathf.Clamp(animator.CurrentFrame, 0, clip.frames.Length - 1)];
    else
      this.gun.barrelOffset.localPosition = this._defaultBarrelOffset;
    if (this.gun.sprite.FlipY)
      this.gun.barrelOffset.localPosition = this.gun.barrelOffset.localPosition.WithY(-this.gun.barrelOffset.localPosition.y);
  }

  public override void OnReloadPressed(PlayerController player, Gun gun, bool manual)
  {
    if (this._hasReloaded && gun.IsReloading)
    {
      OnActualReload(player, gun, manual);
      this._hasReloaded = false;
    }
    if (!player.AcceptingNonMotionInput || gun.IsReloading)
      return;

    if (manual && (gun.ClipShotsRemaining >= Mathf.Min(gun.ClipCapacity, gun.CurrentAmmo)))
      OnFullClipReload(player, gun);
  }

  /// <summary>Called when the player actually initiates an ammo-repleneshing reload</summary>
  public virtual void OnActualReload(PlayerController player, Gun gun, bool manual)
  {
  }

  /// <summary>Called when the player manually initiates a reload with a full clip</summary>
  public virtual void OnFullClipReload(PlayerController player, Gun gun)
  {
  }

  /// <summary>Called when the player attempts to manually initiate a reload</summary>
  public virtual bool OnManualReloadAttempted(PlayerController player)
  {
    return true; // true -> allow reload | false -> prevent reload
  }

  /// <summary>Determines the fire rate of the gun.</summary>
  public virtual float GetDynamicFireRate() => 1.0f;

  /// <summary>Use Natascha's custom rate of fire spinup code</summary>
  /// <remarks>Only works if GainsRateOfFireAsContinueAttack is true</remarks>
  [HarmonyPatch(typeof(Gun), nameof(Gun.HandleModuleCooldown), MethodType.Enumerator)]
  private class DynamicSpinupPatch
  {
      [HarmonyILManipulator]
      private static void DynamicSpinupIL(ILContext il, MethodBase original)
      {
          ILCursor cursor = new ILCursor(il);
          Type ot = original.DeclaringType;

          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchAdd())) // immediately after the first add is where we're looking for
              return;

          cursor.Emit(OpCodes.Ldarg_0);  // load enumerator type
          cursor.Emit(OpCodes.Ldfld, ot.GetEnumeratorField("$this")); // load actual "$this" field
          cursor.CallPrivate(typeof(DynamicSpinupPatch), nameof(ModifyRateOfFire));
      }

      private static float ModifyRateOfFire(float oldFireRate, Gun gun)
      {
          return oldFireRate * ((gun.GetComponent<CwaffGun>() is CwaffGun cg) ? cg.GetDynamicFireRate() : 1f);
      }
  }

  /// <summary>Query whether the gun is currently spinning up</summary>
  protected bool IsSpinningUp() => _spinupRemaining < spinupTime && _spinupRemaining > 0;
  /// <summary>Query whether the gun has been spun up</summary>

  protected bool IsSpunUp() => _spinupRemaining <= 0;

  /// <summary>Determines an additional dynamic accuracy multiplier for the gun.</summary>
  public virtual float GetDynamicAccuracy() => 1.0f;

  // NOTE: called by patch in CwaffPatches
  internal static float ModifyAccuracy(float oldSpread, Gun gun)
  {
      return oldSpread * ((gun.GetComponent<CwaffGun>() is CwaffGun cg) ? cg.GetDynamicAccuracy() : 1f);
  }

  // public void BraveOnLevelWasLoaded()
  // {
  // }

  protected void ClearCachedShootData() => this._cachedShootData = null;

  protected BeamController GetExtantBeam()
  {
      if (this._cachedShootData == null)
      {
          if (!this.gun || !this.gun.IsFiring || this.gun.m_moduleData == null || this.gun.DefaultModule == null)
              return null;
          if (!this.gun.m_moduleData.TryGetValue(this.gun.DefaultModule, out ModuleShootData data))
              return null;
          this._cachedShootData = data;
      }
      return this._cachedShootData.beam;
  }

  private static bool CheckHideAmmo(bool oldValue, Gun gun)
  {
    if (oldValue)
      return true;
    if (gun.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg)
      return false;
    return cg.hideAmmo;
  }

  /// <summary>Completely hides a gun's ammo like blasphemy</summary>
  [HarmonyPatch]
  private class GameUIAmmoControllerUpdateUIGunPatch
  {
      /// <summary>Actually hide the gun's ammo</summary>
      [HarmonyPatch(typeof(GameUIAmmoController), nameof(GameUIAmmoController.UpdateUIGun))]
      [HarmonyILManipulator]
      private static void GameUIAmmoControllerUpdateUIGunIL(ILContext il)
      {
          ILCursor cursor = new ILCursor(il);
          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdfld<Gun>("IsHeroSword")))
              return;

          cursor.Emit(OpCodes.Ldloc_0);
          cursor.CallPrivate(typeof(CwaffGun), nameof(CheckHideAmmo));
      }
  }

  /// <summary>Assorted patches for UpdateAmmoUIForModule</summary>
  [HarmonyPatch(typeof(GameUIAmmoController), nameof(GameUIAmmoController.UpdateAmmoUIForModule))]
  private class UpdateAmmoUIForModulePatch
  {
      [HarmonyILManipulator]
      private static void UpdateAmmoUIForModuleIL(ILContext il)
      {
          ILCursor cursor = new ILCursor(il);

          /// Allow the ammo display to show more than 125 shots for non-beam weapons</summary>
          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdcI4(125)))
            return;
          cursor.Emit(OpCodes.Ldarg, 8); // load currentGun
          cursor.CallPrivate(typeof(UpdateAmmoUIForModulePatch), nameof(CheckGun));

          // Prevent VFX from playing on ammo bar while disabled and lagging the game
          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchCallvirt<Gun>("get_IsReloading")))
            return;
          cursor.Emit(OpCodes.Ldarg, 8); // load currentGun
          cursor.CallPrivate(typeof(CwaffGun), nameof(CheckHideAmmo));
      }

      private static int CheckGun(int oldCount, Gun gun)
      {
        if (gun && gun.gameObject.GetComponent<CwaffGun>())
          return 500;
        return oldCount;
      }
  }

  /// <summary>Thrown guns don't count as dropped or destroyed, leading to bugs with certain guns that handle cleanup when dropped, so handle it manually</summary>
  [HarmonyPatch(typeof(Gun), nameof(Gun.ThrowGun))]
  private class ThrowGunCountsAsDroppedGunPatch
  {
      static void Prefix(Gun __instance)
      {
        if ((__instance.GetComponent<CwaffGun>() is CwaffGun cg) && (cg.PlayerOwner is PlayerController player))
          cg.OnDroppedByPlayer(player);
      }
  }

  /// <summary>Patch for detecting whether a secondary reload button is pressed</summary>
  [HarmonyPatch(typeof(PlayerController), nameof(PlayerController.HandlePlayerInput))]
  private class SecondaryReloadPatch
  {
      [HarmonyILManipulator]
      private static void SecondaryReloadIL(ILContext il)
      {
          ILCursor cursor = new ILCursor(il);
          if (!cursor.TryGotoNext(MoveType.After,
              instr => instr.MatchLdfld<GungeonActions>("ReloadAction"),
              instr => instr.MatchCallvirt<InControl.OneAxisInputControl>("get_WasPressed")))
              return;
          cursor.Emit(OpCodes.Ldarg_0);
          cursor.CallPrivate(typeof(SecondaryReloadPatch), nameof(CheckSecondaryReload));
      }

      private static bool CheckSecondaryReload(bool oldValue, PlayerController player)
      {
        return oldValue || player.SecondaryReloadPressed();
      }
  }

  /// <summary>Patch to prevent dodge rolls when holding a specific gun</summary>
  [HarmonyPatch(typeof(PlayerController), nameof(PlayerController.HandleStartDodgeRoll))]
  private class PlayerControllerHandleStartDodgeRollPatch
  {
      static bool Prefix(PlayerController __instance, Vector2 direction, ref bool __result)
      {
          if (__instance.CurrentGun is not Gun gun)
            return true; // call the original method
          if (gun.GetComponent<CwaffGun>() is not CwaffGun cg)
            return true; // call the original method
          if ((gun.IsCharging && cg.preventRollingWhenCharging) || (gun.IsReloading && cg.percentSpeedWhileReloading == 0.0f))
          {
            __result = false; // change the original result
            return false;    // skip the original method
          }
          return true; // call the original method
      }
  }

  /// <summary>Patch to prevent movement when holding a specific gun</summary>
  [HarmonyPatch(typeof(PlayerController), nameof(PlayerController.HandlePlayerInput))]
  private class PlayerControllerAdjustInputVectorInHandlePlayerInputPatch
  {
      [HarmonyILManipulator]
      private static void HandlePlayerInputIL(ILContext il)
      {
          ILCursor cursor = new ILCursor(il);
          if (!cursor.TryGotoNext(MoveType.AfterLabel,
            instr => instr.MatchLdarg(0),
            instr => instr.MatchLdloc(0),
            instr => instr.MatchCall<PlayerController>(nameof(PlayerController.HandleStartDodgeRoll))
            ))
            return;

          cursor.Emit(OpCodes.Ldarg, 0); // PlayerController
          cursor.Emit(OpCodes.Ldloca, 0); // vector (speed)
          cursor.CallPrivate(typeof(PlayerControllerAdjustInputVectorInHandlePlayerInputPatch), nameof(AdjustMovementSpeed));
      }

      private static void AdjustMovementSpeed(PlayerController p, ref Vector2 vec)
      {
          if (p.CurrentGun is not Gun gun || gun.GetComponent<CwaffGun>() is not CwaffGun cg)
            return;
          if (gun.IsCharging || cg._spinupRemaining != cg.spinupTime)
            vec = cg.percentSpeedWhileCharging * vec;
          if (gun.IsReloading)
            vec = cg.percentSpeedWhileReloading * vec;
          else if (gun.IsFiring)
            vec = cg.percentSpeedWhileFiring * vec;
          else
            vec = cg.percentSpeedWhileHolding * vec;
      }
  }

  /// <summary>Patch to prevent guns from being thrown and handle attack events when out of ammo</summary>
  [HarmonyPatch(typeof(Gun), nameof(Gun.PrepGunForThrow))]
  private class GunPrepGunForThrowPatch
  {
      static bool Prefix(Gun __instance)
      {
          if (__instance.gameObject.GetComponent<CwaffGun>() is CwaffGun cg)
            if (!cg.OnAttemptedGunThrow())
              return false;
          return !__instance.gameObject.GetComponent<Unthrowable>();
      }
  }

  /// <summary>Patch to prevent guns from flashing the reload label</summary>
  [HarmonyPatch(typeof(GameUIRoot), nameof(GameUIRoot.InformNeedsReload))]
  private class GameUIRootInformNeedsReloadPatch
  {
      static bool Prefix(GameUIRoot __instance, PlayerController attachPlayer, Vector3 offset, float customDuration, string customKey)
      {
        if (attachPlayer && attachPlayer.CurrentGun is Gun gun && gun.gameObject.GetComponent<CwaffGun>() is CwaffGun cg)
          return !cg.suppressReloadLabel; // skip the original method if we are suppressing reload labels
        return true;     // call the original method
      }
  }

  // REFACTOR: this should allow individual guns to opt out and be relocated to Alexandria eventually
  /// <summary>Patch to prevent duct tape from duct taping multiple modules at once or from using our dummy audio switch data.</summary>
  [HarmonyPatch(typeof(DuctTapeItem), nameof(DuctTapeItem.CombineVolleys))]
  private class DuctTapeItemCombineVolleysPatch
  {
      [HarmonyILManipulator]
      private static void DuctTapeItemCombineVolleysIL(ILContext il)
      {
          ILCursor cursor = new ILCursor(il);
          ILLabel loopEnd = null;
          for (int i = 0; i < 2; ++i) // we're interested in the target of the SECOND occurrence of brfalse
            if (!cursor.TryGotoNext(MoveType.After,
              instr => instr.MatchLdfld<ProjectileModule>("runtimeGuid"),
              instr => instr.MatchBrfalse(out loopEnd) ))
                return;

          cursor.Index = 0;
          if (!cursor.TryGotoNext(MoveType.Before,
            instr => instr.MatchCallvirt<Gun>("get_RawSourceVolley"),
            instr => instr.MatchLdfld<ProjectileVolleyData>("projectiles") ))
              return;

          // arg1 == mergeGun is already on the stack and needs to be restored after branch
          cursor.Emit(OpCodes.Ldloc_1); // load i
          cursor.CallPrivate(typeof(DuctTapeItemCombineVolleysPatch), nameof(ShouldDuctTapeModule));
          cursor.Emit(OpCodes.Brfalse, loopEnd); // skip the current loop iteration
          cursor.Emit(OpCodes.Ldarg_1); // restore mergeGun on stack if we don't skip the current loop iteration

          // prevent duct tape guns from using our dummy audio switch data from Banana
          cursor.Index = 0;
          while (cursor.TryGotoNext(MoveType.After,
            instr => instr.MatchLdfld<Gun>("gunSwitchGroup"),
            instr => instr.MatchCall<string>(nameof(string.IsNullOrEmpty)) ))
          {
            cursor.Emit(OpCodes.Ldarg_1); // mergeGun
            cursor.CallPrivate(typeof(DuctTapeItemCombineVolleysPatch), nameof(CheckNullOrEmptySwitchGroup));
          }
      }

      private static bool ShouldDuctTapeModule(Gun gun, int i)
      {
        if (!gun.Volley || !gun.Volley.ModulesAreTiers || gun.CurrentStrengthTier == i)
          return true;
        if (!gun.gameObject.GetComponent<CwaffGun>())
          return true; // don't affect vanilla guns
        return false;
      }

      private static bool CheckNullOrEmptySwitchGroup(bool wasNullOrEmpty, Gun mergeGun)
      {
        if (mergeGun.gunSwitchGroup == "Banana" && mergeGun.GetComponent<CwaffGun>())
          return true; // we use the Banana switch group as a dummy switch group without reload or charge sounds, but it still has a fire sound, so suppress it
        return wasNullOrEmpty;
      }
  }

  [HarmonyPatch]
  private static class DuctTapeBannedGunsPatch
  {
    [HarmonyPatch(typeof(DuctTapeItem), nameof(DuctTapeItem.IsGunValid))]
    [HarmonyPostfix]
    private static void DuctTapeItemIsGunValidPatch(DuctTapeItem __instance, Gun g, Gun excluded, ref bool __result)
    {
      if (__result && g.gameObject.GetComponent<CwaffGun>() is CwaffGun cg && cg.preventDuctTape)
        __result = false;
    }
  }

  /// <summary>Allow automatic guns to have a spin up time</summary>
  [HarmonyPatch]
  private class GunHandleInitialGunShootPatch
  {
      [HarmonyPatch(typeof(Gun), nameof(Gun.HandleInitialGunShoot), typeof(ProjectileModule), typeof(ProjectileData), typeof(GameObject))]
      [HarmonyPatch(typeof(Gun), nameof(Gun.HandleInitialGunShoot), typeof(ProjectileVolleyData), typeof(ProjectileData), typeof(GameObject))]
      [HarmonyILManipulator]
      private static void GunHandleInitialGunShootIL(ILContext il)
      {
          ILCursor cursor = new ILCursor(il);
          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdfld<ModuleShootData>(nameof(ModuleShootData.onCooldown))))
            return;
          cursor.Emit(OpCodes.Ldarg_0);
          cursor.CallPrivate(typeof(GunHandleInitialGunShootPatch), nameof(HandleAutomaticGunWindup));
      }

      private static bool HandleAutomaticGunWindup(bool wasOnCooldown, Gun gun)
      {
        if (wasOnCooldown)
          return true;
        if (gun.CurrentOwner is not PlayerController player)
          return false;
        if (gun.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg)
          return false;
        if (cg.spinupTime <= 0.0f)
          return false; // don't have spin up
        BraveInput currentBraveInput = BraveInput.GetInstanceForPlayer(player.PlayerIDX);
        if (currentBraveInput.GetButtonDown(GungeonActions.GungeonActionType.Shoot))
        {
          // System.Console.WriteLine($"consuming fire");
          currentBraveInput.ConsumeButtonDown(GungeonActions.GungeonActionType.Shoot);
        }
        int curFrame = Time.frameCount;
        if (curFrame > cg._lastSpinupFrame)
        {
          cg._spinupRemaining = Mathf.Max(cg._spinupRemaining - BraveTime.DeltaTime, 0f);
          cg._lastSpinupFrame = curFrame;
        }
        if (!string.IsNullOrEmpty(cg.spinupSound))
          cg.LoopSoundIf(cg._spinupRemaining > 0, cg.spinupSound);
        // System.Console.WriteLine($"on cooldown? {cg._spinupRemaining > 0}");
        return cg._spinupRemaining > 0;
      }
  }

  /// <summary>Reset spinup for automatic guns</summary>
  [HarmonyPatch]
  private class PlayerControllerHandleGunFiringInternalPatch
  {
      [HarmonyPatch(typeof(PlayerController), nameof(PlayerController.HandleGunFiringInternal))]
      [HarmonyPrefix]
      static void HandleGunFiringInternalPrefix(PlayerController __instance, Gun targetGun, BraveInput currentBraveInput, bool isSecondary)
      {
        if (!targetGun || targetGun.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg)
          return;

        if (currentBraveInput.GetButtonUp(GungeonActions.GungeonActionType.Shoot))
        {
          currentBraveInput.ConsumeButtonUp(GungeonActions.GungeonActionType.Shoot);
          // System.Console.WriteLine($"resetting spinup");
          cg._spinupRemaining = cg.spinupTime;
        }
      }

      [HarmonyPatch(typeof(PlayerController), nameof(PlayerController.HandleGunFiringInternal))]
      [HarmonyILManipulator]
      private static void PlayerControllerHandleGunFiringInternalIL(ILContext il)
      {
          ILCursor cursor = new ILCursor(il);
          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchCallvirt<BraveInput>(nameof(BraveInput.GetButtonDown))))
            return;
          cursor.Emit(OpCodes.Ldarg_1); // Gun
          cursor.CallPrivate(typeof(PlayerControllerHandleGunFiringInternalPatch), nameof(HandleAutomaticGunWindup));
      }

      private static bool HandleAutomaticGunWindup(bool wasFiring, Gun gun)
      {
        if (!gun || gun.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg || cg.spinupTime <= 0.0f)
          return wasFiring; // no adjustment
        if (gun.CurrentOwner is not PlayerController player)
          return wasFiring; // no adjustment

        BraveInput currentBraveInput = BraveInput.GetInstanceForPlayer(player.PlayerIDX);
        if (currentBraveInput.GetButtonDown(GungeonActions.GungeonActionType.Shoot))
        {
          // System.Console.WriteLine($"consuming fire");
          currentBraveInput.ConsumeButtonDown(GungeonActions.GungeonActionType.Shoot);
        }

        bool isFiring = wasFiring || currentBraveInput.GetButton(GungeonActions.GungeonActionType.Shoot);
        if (!isFiring)
          cg._spinupRemaining = cg.spinupTime;
        return isFiring;
      }
  }

  //REFACTOR: i think i reinvented Gun::usesContinuousFireAnimation here ...but why???
  /// <summary>Allow guns to not reset their shooting animation with every bullet fired, and to have custom shoot animations</summary>
  [HarmonyPatch]
  private class GunShootAnimationPatch
  {
      [HarmonyPatch(typeof(Gun), nameof(Gun.HandleShootAnimation))]
      [HarmonyILManipulator]
      private static void GunShootAnimationIL(ILContext il)
      {
          // Patch 1: check for continuous fire animation
          ILCursor cursor = new ILCursor(il);
          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdcI4(1)))
            return;
          cursor.Emit(OpCodes.Ldarg_0);
          cursor.CallPrivate(typeof(GunShootAnimationPatch), nameof(CheckShouldRestartShootAnimation));

          // Patch 2: allow custom shoot animations for normal projectiles
          cursor.Index = 0;
          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdloc(0)))
            return;
          cursor.Emit(OpCodes.Ldarg_0); // gun
          cursor.CallPrivate(typeof(GunShootAnimationPatch), nameof(HandleCustomShootAnimation));
      }

      [HarmonyPatch(typeof(Gun), nameof(Gun.HandleSpecificInitialGunShoot))]
      [HarmonyILManipulator]
      private static void GunHandleSpecificInitialGunShootIL(ILContext il)
      {
          // Patch 1: allow custom shoot animations for beam projectiles
          ILCursor cursor = new ILCursor(il);
          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdfld<Gun>("shootAnimation")))
            return;
          cursor.Emit(OpCodes.Ldarg_0); // gun
          cursor.CallPrivate(typeof(GunShootAnimationPatch), nameof(HandleCustomShootAnimation));
      }

      private static bool CheckShouldRestartShootAnimation(bool shouldRestart, Gun gun)
      {
          if (gun.gameObject.GetComponent<CwaffGun>() is CwaffGun cg)
            return !cg.continuousFireAnimation;
          return shouldRestart;
      }

      private static string HandleCustomShootAnimation(string overrideAnimation, Gun gun)
      {
          if (gun.gameObject.GetComponent<CwaffGun>() is CwaffGun cg)
            cg.OverrideShootAnimation(ref overrideAnimation);
          return overrideAnimation;
      }

      /// <summary>Check if we should prevent next reload</summary>
      [HarmonyPatch(typeof(Gun), nameof(Gun.Reload))]
      [HarmonyPrefix]
      private static bool GunReloadPatch(Gun __instance)
      {
          if (__instance.GunPlayerOwner() is not PlayerController player)
            return true; // non-player
          if (player.m_activeActions == null || !player.m_activeActions.ReloadAction.WasPressed)
            return true; // automatic reload
          if (__instance.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg)
            return true; // no override
          return cg.OnManualReloadAttempted(player);
      }
  }

  /// <summary>Allow guns to have smooth reload animations tied to the actual reload rate.</summary>
  [HarmonyPatch]
  private static class SmoothReloadAnimationPatch
  {
      [HarmonyPatch(typeof(Gun), nameof(Gun.HandleReload))]
      [HarmonyPostfix]
      private static void UpdateReloadSpeed(Gun __instance)
      {
        if (__instance.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg || !cg.useSmoothReload)
          return;
        if (__instance.spriteAnimator.GetClipByName(__instance.reloadAnimation) is not tk2dSpriteAnimationClip reloadClip)
          return;
        reloadClip.fps = (float)reloadClip.frames.Length / Mathf.Max(0.1f, __instance.AdjustedReloadTime - cg.smoothReloadOffset);
        // Lazy.DebugLog($"set reload fps to {reloadClip.fps}");
      }
  }

  // HACK: harmony doesn't recognize the above prefix patch for HandleReload if we don't patch Reload() as well due to a bug with Harmony leaving an older version of the call
  // see discussion in MTG discord: https://discord.com/channels/998556124250898523/1011409820617810011/1308804511770345534
  [HarmonyPatch(typeof(Gun), nameof(Gun.Reload))]
  private static class GunReloadPostfixToAppeaseTheHarmonyOverlords { public static void Postfix() { } }

  /// <summary>Make sure mastery shader renderer is disabled with the gun's renderer</summary>
  [HarmonyPatch(typeof(Gun), nameof(Gun.OnDisable))]
  [HarmonyPostfix]
  private static void GunOnDisablePatch(Gun __instance)
  {
    if (__instance.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg)
      return;
    if (cg._masterySprite && cg._masterySprite.renderer.enabled)
      cg._masterySprite.renderer.enabled = false;
  }

  // NOTE: this is buggy as-is, and doing this any more robustly is just a lot of effort and headaches that's not worth it D:
  /// <summary>Render mastery shaders over mastered guns</summary>
  // [HarmonyPatch(typeof(AmmonomiconPokedexEntry), nameof(AmmonomiconPokedexEntry.UpdateEncounterState))]
  // [HarmonyPatch(typeof(AmmonomiconPokedexEntry), nameof(AmmonomiconPokedexEntry.UpdateSynergyHighlights))]
  // [HarmonyPostfix]
  // private static void AmmonomiconPokedexEntryUpdateEncounterStatePatch(AmmonomiconPokedexEntry __instance)
  // {
  //   if (__instance.linkedEncounterTrackable is not EncounterDatabaseEntry entry)
  //     return;
  //   if (entry.pickupObjectId < 1)
  //     return;
  //   if (PickupObjectDatabase.GetById(entry.pickupObjectId) is not PickupObject pickup)
  //     return;
  //   if (pickup.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg)
  //     return;
  //   if (!__instance.m_childSprite)
  //     return;
  //   __instance.ChangeOutlineColor(Color.magenta);
  //   // __instance.m_childSprite.usesOverrideMaterial = true;
  //   // AddMasteryShaders(__instance.m_childSprite.renderer.material);
  // }

  /// <summary>Preclude all volley modications for certain guns</summary>
  [HarmonyPatch]
  private static class PrecludeVolleyModificationPatch
  {
    [HarmonyPatch(typeof(PlayerStats), nameof(PlayerStats.RebuildGunVolleys))]
    [HarmonyILManipulator]
    private static void PlayerStatsRebuildGunVolleysPatchIL(ILContext il)
    {
        ILCursor cursor = new ILCursor(il);

        // first, find the target of continue
        if (!cursor.TryGotoNext(MoveType.AfterLabel,
          instr => instr.MatchLdloc((byte)0),
          instr => instr.MatchLdcI4(1),
          instr => instr.MatchAdd(),
          instr => instr.MatchStloc(0))
          ) // Gun gun
          return;
        ILLabel loopContinue = cursor.MarkLabel();

        //then , actually figure out which guns we need to skip
        cursor.Index = 0;
        if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchStloc(1))) // Gun gun
          return;

        cursor.Emit(OpCodes.Ldloc_S, (byte)1); // Gun gun
        cursor.CallPrivate(typeof(PrecludeVolleyModificationPatch), nameof(ShouldPrecludeVolleyModification));
        cursor.Emit(OpCodes.Brtrue, loopContinue);
    }

    private static bool ShouldPrecludeVolleyModification(Gun gun)
    {
      return gun && gun.gameObject.GetComponent<CwaffGun>() is CwaffGun cg && cg.preventVolleyModifications;
    }
  }

  /// <summary>Selectively disable a gun's ProjectileModule from shooting</summary>
  [HarmonyPatch]
  internal static class GunHandleSpecificInitialGunShootPatch
  {
      [HarmonyPatch(typeof(Gun), nameof(Gun.HandleSpecificInitialGunShoot))]
      [HarmonyPatch(typeof(Gun), nameof(Gun.HandleSpecificContinueGunShoot))]
      private static bool Prefix(Gun __instance, ProjectileModule module, ref bool __result)
      {
          if (__instance.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg || cg.IsModuleActive(module))
            return true; // call the original method
          __result = false;
          return false;
      }
  }

  /// <summary>Suppress calls to TriggerModuleCooldown() if we're handling them manually</summary>
  [HarmonyPatch(typeof(Gun), nameof(Gun.TriggerModuleCooldown))]
  internal static class GunTriggerModuleCooldownPatch
  {
      private static bool Prefix(Gun __instance, ProjectileModule mod)
      {
          if (__instance.gameObject.GetComponent<CwaffGun>() is CwaffGun cg && cg.manuallyHandleCooldown)
            return false; // skip original method
          return true; // call the original method
      }
  }

  // NOTE: unused for now, uncomment if needed
  /// <summary>Patch HandleInitialGunShoot() and HandleContinueGunShoot() to select modules </summary>
  // [HarmonyPatch]
  // internal static class GunAttackPatch
  // {
  //     [HarmonyPatch(typeof(Gun), nameof(Gun.HandleInitialGunShoot), typeof(ProjectileVolleyData), typeof(ProjectileData), typeof(GameObject))]
  //     [HarmonyPatch(typeof(Gun), nameof(Gun.HandleContinueGunShoot), typeof(ProjectileVolleyData), typeof(bool), typeof(ProjectileData))]
  //     private static void Prefix(Gun __instance, ProjectileVolleyData Volley)
  //     {
  //         if (!Volley.ModulesAreTiers)
  //           return;
  //         if (__instance.CurrentOwner is not PlayerController player)
  //           return;
  //         if (__instance.gameObject.GetComponent<CwaffGun>() is not CwaffGun cg)
  //           return;
  //         int tier = cg.DetermineTierForAttack(player, Volley);
  //         if (tier >= 0 && tier != __instance.CurrentStrengthTier)
  //           __instance.CurrentStrengthTier = tier;
  //     }
  // }
}

public abstract class CwaffBlankModificationItem: BlankModificationItem, ICwaffItem
{
  // public abstract string ItemName         { get; }
  // public abstract string ShortDescription { get; }
  // public abstract string LongDescription  { get; }
  // public abstract string Lore             { get; }

  public virtual void OnFirstPickup(PlayerController player)
  {

  }
}

public abstract class CwaffDodgeRollItem : CustomDodgeRollItem, ICwaffItem
{
  public virtual void OnFirstPickup(PlayerController player)
  {

  }
}

public abstract class CwaffDodgeRollActiveItem : CustomDodgeRollActiveItem, ICwaffItem
{
  public virtual void OnFirstPickup(PlayerController player)
  {

  }
}

public abstract class CwaffCompanion : CompanionItem, ICwaffItem
{
  public override void Pickup(PlayerController player)
  {
    if (!this.m_pickedUpThisRun) // must come before base.Pickup()
      OnFirstPickup(player);
    base.Pickup(player);
  }

  public virtual void OnFirstPickup(PlayerController player)
  {

  }
}

public interface ICustomBlankDoer
{
  public void OnCustomBlankedProjectile(Projectile p);

  [HarmonyPatch(typeof(SilencerInstance), nameof(SilencerInstance.ProcessBlankModificationItemAdditionalEffects))]
  private static class AmmoAmmoletProcessBlankModificationPatch
  {
      static void Postfix(SilencerInstance __instance, BlankModificationItem bmi, Vector2 centerPoint, PlayerController user)
      {
          if (bmi is not ICustomBlankDoer customBlankDoer)
              return;

          __instance.UsesCustomProjectileCallback = true;
          __instance.OnCustomBlankedProjectile += customBlankDoer.OnCustomBlankedProjectile;
      }
  }
}

/// <summary>Dummy class to prevent guns from being thrown</summary>
public class Unthrowable : MonoBehaviour {}
