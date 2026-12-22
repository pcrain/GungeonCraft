namespace CwaffingTheGungy;

/// <summary>A centralized collection of generally-useful extensions methods</summary>
public static class Extensions
{
  /// <summary>Add an expiration timer to a GameObject</summary>
  public static void ExpireIn(this GameObject self, float seconds, float fadeFor = 0f, float startAlpha = 1f, bool shrink = false, bool pooledDupe = false)
  {
    self.GetOrAddComponent<Expiration>().ExpireIn(seconds, fadeFor, startAlpha, shrink, pooledDupe);
  }

  /// <summary>Insets the borders of a rectangle by a specified amount on each side</summary>
  public static Rect Inset(this Rect self, float topInset, float rightInset, float bottomInset, float leftInset)
  {
    // ETGModConsole.Log($"  old bounds are {self.xMin},{self.yMin} to {self.xMax},{self.yMax}");
    Rect r = new Rect(self.x + leftInset, self.y + bottomInset, self.width - leftInset - rightInset, self.height - bottomInset - topInset);
    // ETGModConsole.Log($"  new bounds are {r.xMin},{r.yMin} to {r.xMax},{r.yMax}");
    return r;
  }

  /// <summary>Insets the borders of a rectangle by a specified amount on each axis</summary>
  public static Rect Inset(this Rect self, float xInset, float yInset)
  {
    return self.Inset(yInset,xInset,yInset,xInset);
  }

  /// <summary>Insets the borders of a rectangle by a specified amount on all sides</summary>
  public static Rect Inset(this Rect self, float inset)
  {
    return self.Inset(inset,inset,inset,inset);
  }

  /// <summary>Get a random point on the perimeter of a rectangle</summary>
  public static Vector2 RandomPointOnPerimeter(this Rect self)
    { return self.PointOnPerimeter(UnityEngine.Random.Range(0.0f,1.0f)); }

  /// <summary>Get a given point on the perimeter of a rectangle scales from 0 to 1 (counterclockwise from bottom-left)</summary>
  public static Vector2 PointOnPerimeter(this Rect self, float t)
  {
    // ETGModConsole.Log($"bounds are {self.xMin},{self.yMin} to {self.xMax},{self.yMax}");
    float half  = self.width + self.height;
    float point = t*2.0f*half;
    Vector2 retPoint;
    if (point < self.width) // bottom edge
      retPoint = new Vector2(self.xMin + point, self.yMin);
    else if (point < half) // right edge
      retPoint = new Vector2(self.xMax, self.yMin + point-self.width);
    else if (point-half < self.width) // top edge
      retPoint = new Vector2(self.xMax - (point-half), self.yMax);
    else
      retPoint = new Vector2(self.xMin, self.yMax - (point-half-self.width)); // left edge
    // ETGModConsole.Log($"  chose point {retPoint.x},{retPoint.y}");
    return retPoint;
  }

  /// <summary>Given a position, find the closest corresponding point on the perimeter of a rectangle and return an offset between 0 and 1.</summary>
  public static float InversePointOnPerimeter(this Rect self, Vector2 p)
  {
    float half = self.width + self.height;
    Vector2 rectPoint = BraveMathCollege.ClosestPointOnRectangle(p, self.min, self.size);
    if (rectPoint.y == self.yMin) // bottom edge
      return 0.5f * ((rectPoint.x - self.xMin) / half);
    if (rectPoint.x == self.xMax) // right edge
      return 0.5f * (((rectPoint.y - self.yMin) + self.width) / half);
    if (rectPoint.y == self.yMax) // top edge
      return 0.5f + 0.5f * ((self.xMax - rectPoint.x) / half);
    return 0.5f + 0.5f * (((self.yMax - rectPoint.y) + self.width) / half); // left edge
  }


  /// <summary>Given an angle and wall Rect, determine the intersection point from a ray cast from self to theWall</summary>
  public static Vector2 RaycastToWall(this Vector2 self, float angle, Rect theWall)
  {
    Vector2 intersection = Vector2.positiveInfinity;
    if(!BraveMathCollege.LineSegmentRectangleIntersection(self + 1000f * angle.ToVector(), self, theWall.position, theWall.position + theWall.size, ref intersection))
    {
      // ETGModConsole.Log("no intersection found");
    }
    return intersection;
  }

  /// <summary>Register a game object as a prefab</summary>
  public static GameObject RegisterPrefab(this GameObject self, bool deactivate = true, bool markFake = true, bool dontUnload = true, bool activate = false)
  {
    if (activate)
      self.gameObject.SetActive(true); //activate the object upon request
    else if (deactivate)
      self.gameObject.SetActive(false); //make sure we aren't an active game object
    if (markFake)
      FakePrefab.MarkAsFakePrefab(self.gameObject); //mark the object as a fake prefab
    if (dontUnload)
      UnityEngine.Object.DontDestroyOnLoad(self); //make sure the object isn't destroyed when loaded as a prefab
    return self;
  }

  /// <summary>Register a game object as a prefab, with generic support</summary>
  public static T RegisterPrefab<T>(this T self, bool deactivate = true, bool markFake = true, bool dontUnload = true) where T : Component
  {
    self.gameObject.RegisterPrefab(deactivate, markFake, dontUnload);
    return self;
  }

  /// <summary>Instantiate a prefab and clone it as a new prefab</summary>
  public static GameObject ClonePrefab(this GameObject self, bool deactivate = true, bool markFake = true, bool dontUnload = true)
  {
    return UnityEngine.Object.Instantiate(self).RegisterPrefab(deactivate, markFake, dontUnload).gameObject;
  }

  // WARNING: the old version of this method using Instantiate<T> (where T isn't GameObject) completely breaks if UnityEngine.CoreModule.MTGAPIPatcher.mm.dll is missing.
  // this should never happen if modded gungeon is installed properly, but has caused headache-inducing issues in the past, so be warned: https://github.com/pcrain/GungeonCraft/issues/8
  /// <summary>Instantiate a prefab and clone it as a new prefab, with generic support</summary>
  public static T ClonePrefab<T>(this T self, bool deactivate = true, bool markFake = true, bool dontUnload = true) where T : Component
  {
    bool wasActive = self.gameObject.activeSelf;
    if (wasActive)
      self.gameObject.SetActive(false); // prevent Awake() and friends from being called
    T t = UnityEngine.Object.Instantiate(self.gameObject).RegisterPrefab(deactivate, markFake, dontUnload).GetComponent<T>();
    if (wasActive)
      self.gameObject.SetActive(true);
    return t;
  }

  /// <summary>Convert degrees to a Vector2 angle</summary>
  public static Vector2 ToVector(this float self, float magnitude = 1f)
  {
    float f = self * ((float)Math.PI / 180f);
    return new Vector2(magnitude * Mathf.Cos(f), magnitude * Mathf.Sin(f));
  }

  /// <summary>Convert degrees to a Vector3 angle</summary>
  public static Vector3 ToVector3(this float self, float magnitude = 1f)
  {
    float f = self * ((float)Math.PI / 180f);
    return new Vector3(magnitude * Mathf.Cos(f), magnitude * Mathf.Sin(f), 0f);
  }

  /// <summary>Rotate a Vector2 by specified number of degrees</summary>
  public static Vector2 Rotate(this Vector2 self, float rotation)
  {
    Vector3 v = (Quaternion.Euler(0f, 0f, rotation) * self);
    return new Vector2(v.x, v.y);
  }

  /// <summary>Clamp a floating point number between -absoluteMax and absoluteMax</summary>
  public static float ClampAbsolute(this float self, float absoluteMax)
  {
    return (self < -absoluteMax) ? -absoluteMax : (self > absoluteMax) ? absoluteMax : self;
  }

  /// <summary>Clamp a floating point angle in degrees to [-180,180]</summary>
  public static float Clamp180(this float self)
  {
    self %= 360f;
    if (self < -180f)
      self += 360f;
    else if (self > 180f)
      self -= 360f;
    return self;
  }

  /// <summary>Clamp a floating point angle in degrees to [0,360]</summary>
  public static float Clamp360(this float self)
  {
    self %= 360f;
    if (self < 0f)
      self += 360f;
    return self;
  }

  /// <summary>Determine the relative angle (in degrees) between two angles</summary>
  public static float RelAngleTo(this float angle, float other)
  {
    float f = (other - angle) % 360f;
    if (f < -180f)
      f += 360f;
    else if (f > 180f)
      f -= 360f;
    return f;
  }

  /// <summary>Determine the absolute angle (in degrees) between two angles</summary>
  public static float AbsAngleTo(this float angle, float other)
  {
    float f = (other - angle) % 360f;
    if (f < -180f)
      f += 360f;
    else if (f > 180f)
      f -= 360f;
    return (f < 0) ? -f : f;
  }

  /// <summary>Determine whether an angle is within a degree tolerance of a floating point angle</summary>
  public static bool IsNearAngle(this float angle, float other, float tolerance)
  {
    float f = (other - angle) % 360f;
    if (f < -180f)
      f += 360f;
    else if (f > 180f)
      f -= 360f;
    return -tolerance <= f && f <= tolerance;
  }

  /// <summary>Determine whether a Vector is within a degree tolerance of a floating point angle</summary>
  public static bool IsNearAngle(this Vector2 v, float other, float tolerance)
  {
    float f = (other - (Mathf.Atan2(v.y, v.x) * 57.29578f)) % 360f;
    if (f < -180f)
      f += 360f;
    else if (f > 180f)
      f -= 360f;
    return -tolerance <= f && f <= tolerance;
  }

  /// <summary>Get a bullet's direction to the primary player</summary>
  public static float DirToNearestPlayer(this Bullet self)
  {
    Vector2 v = (GameManager.Instance.GetPlayerClosestToPoint(self.Position).CenterPosition - self.Position);
    return Mathf.Atan2(v.y, v.x) * 57.29578f;
  }

  /// <summary>Get a bullet's current velocity (because Velocity doesn't work)</summary>
  public static Vector2 RealVelocity(this Bullet self)
  {
    return (self.Speed / C.PIXELS_PER_CELL) * self.Direction.ToVector();
  }

  /// <summary>Get a Quaternion representing an angle rotated on the Z axis</summary>
  public static Quaternion EulerZ(this float self)
  {
    return Quaternion.Euler(0f, 0f, self);
  }

  /// <summary>Get a Quaternion representing a vector rotated on the Z axis</summary>
  public static Quaternion EulerZ(this Vector2 self)
  {
    return Quaternion.Euler(0f, 0f, Mathf.Atan2(self.y, self.x) * 57.29578f);
  }

  /// <summary>Loop a gun's animation</summary>
  public static Gun LoopAnimation(this Gun gun, string animationName, int loopStart = 0)
  {
    gun.GetComponent<tk2dSpriteAnimator>().GetClipByName(animationName).wrapMode = tk2dSpriteAnimationClip.WrapMode.LoopSection;
    gun.GetComponent<tk2dSpriteAnimator>().GetClipByName(animationName).loopStart = loopStart;
    return gun;
  }

  /// <summary>Set a projectile's horizontal impact VFX</summary>
  public static Projectile SetHorizontalImpactVFX(this Projectile p, VFXPool vfx)
  {
    p.hitEffects.tileMapHorizontal = vfx;  // necessary
    p.hitEffects.deathTileMapHorizontal = vfx; // optional
    return p;
  }

  /// <summary>Set a gun's horizontal impact VFX</summary>
  public static void SetHorizontalImpactVFX(this Gun gun, VFXPool vfx)
  {
    foreach (ProjectileModule mod in gun.Volley.projectiles)
      foreach (Projectile p in mod.projectiles)
        p.SetHorizontalImpactVFX(vfx);
  }

  /// <summary>Set a projectile's vertical impact VFX</summary>
  public static Projectile SetVerticalImpactVFX(this Projectile p, VFXPool vfx)
  {
    p.hitEffects.tileMapVertical = vfx;  // necessary
    p.hitEffects.deathTileMapVertical = vfx; // optional
    return p;
  }

  /// <summary>Set a gun's vertical impact VFX</summary>
  public static void SetVerticalImpactVFX(this Gun gun, VFXPool vfx)
  {
    foreach (ProjectileModule mod in gun.Volley.projectiles)
      foreach (Projectile p in mod.projectiles)
        p.SetVerticalImpactVFX(vfx);
  }

  /// <summary>Set a projectile's enemy impact VFX</summary>
  public static Projectile SetEnemyImpactVFX(this Projectile p, VFXPool vfx)
  {
    p.hitEffects.enemy = vfx;  // necessary
    p.hitEffects.deathEnemy = vfx; // optional
    return p;
  }

  /// <summary>Set a gun's enemy impact VFX</summary>
  public static void SetEnemyImpactVFX(this Gun gun, VFXPool vfx)
  {
    foreach (ProjectileModule mod in gun.Volley.projectiles)
      foreach (Projectile p in mod.projectiles)
        p.SetEnemyImpactVFX(vfx);
  }

  /// <summary>Set a projectile's midair impact / death VFX</summary>
  public static Projectile SetAirImpactVFX(this Projectile p, GameObject vfx, bool alwaysUseMidair = false)
  {
    p.hitEffects.suppressMidairDeathVfx = false;
    p.hitEffects.overrideMidairDeathVFX = vfx;
    p.hitEffects.alwaysUseMidair = alwaysUseMidair;
    return p;
  }

  /// <summary>Set a projectile's midair impact / death VFX</summary>
  public static Projectile SetAirImpactVFX(this Projectile p, VFXPool vfx, bool alwaysUseMidair = false)
  {
    p.hitEffects.suppressMidairDeathVfx = false;
    p.hitEffects.overrideMidairDeathVFX = vfx.effects[0].effects[0].effect;
    p.hitEffects.alwaysUseMidair = alwaysUseMidair;
    return p;
  }

  /// <summary>Set a gun's midair impact / death VFX</summary>
  public static void SetAirImpactVFX(this Gun gun, VFXPool vfx)
  {
    foreach (ProjectileModule mod in gun.Volley.projectiles)
      foreach (Projectile p in mod.projectiles)
        p.SetAirImpactVFX(vfx);
  }

  /// <summary>Set a projectile's impact VFX across the board</summary>
  public static Projectile SetAllImpactVFX(this Projectile p, VFXPool vfx)
  {
    p.SetHorizontalImpactVFX(vfx);
    p.SetVerticalImpactVFX(vfx);
    p.SetEnemyImpactVFX(vfx);
    p.SetAirImpactVFX(vfx);
    return p;
  }

  /// <summary>Set a gun's impact VFX across the board</summary>
  public static void SetAllImpactVFX(this Gun gun, VFXPool vfx)
  {
    foreach (ProjectileModule mod in gun.Volley.projectiles)
      foreach (Projectile p in mod.projectiles)
        p.SetAllImpactVFX(vfx);
  }

  /// <summary>Clear a projectile's impact VFX across the board</summary>
  public static Projectile ClearAllImpactVFX(this Projectile p)
  {
    p.hitEffects.alwaysUseMidair = true;
    p.hitEffects.suppressMidairDeathVfx = true;
    p.hitEffects.HasProjectileDeathVFX = false;
    p.hitEffects.tileMapHorizontal.type = VFXPoolType.None;
    p.hitEffects.tileMapVertical.type = VFXPoolType.None;
    p.hitEffects.overrideEarlyDeathVfx = null;
    p.hitEffects.enemy = null;
    p.hitEffects.deathEnemy = null;
    p.hitEffects.deathAny = null;
    p.hitEffects.tileMapHorizontal.effects = null;
    p.hitEffects.tileMapVertical.effects = null;
    return p;
  }

  /// <summary>Clear a gun's impact VFX across the board</summary>
  public static void ClearAllImpactVFX(this Gun gun)
  {
    foreach (ProjectileModule mod in gun.Volley.projectiles)
      foreach (Projectile p in mod.projectiles)
        p.ClearAllImpactVFX();
  }

  /// <summary>Copy a projectile's impact VFX from another projectile's across the board</summary>
  public static Projectile CopyAllImpactVFX(this Projectile p, Projectile otherP)
  {
    ProjectileImpactVFXPool v = p.hitEffects = new();
    ProjectileImpactVFXPool o = otherP.hitEffects;
    v.alwaysUseMidair               = o.alwaysUseMidair;
    v.tileMapHorizontal             = o.tileMapHorizontal;
    v.deathTileMapHorizontal        = o.deathTileMapHorizontal;
    v.tileMapVertical               = o.tileMapVertical;
    v.deathTileMapVertical          = o.deathTileMapVertical;
    v.enemy                         = o.enemy;
    v.deathEnemy                    = o.deathEnemy;
    v.suppressMidairDeathVfx        = o.suppressMidairDeathVfx;
    v.overrideMidairDeathVFX        = o.overrideMidairDeathVFX;
    v.midairInheritsRotation        = o.midairInheritsRotation;
    v.midairInheritsVelocity        = o.midairInheritsVelocity;
    v.midairInheritsFlip            = o.midairInheritsFlip;
    v.overrideMidairZHeight         = o.overrideMidairZHeight;
    v.overrideEarlyDeathVfx         = o.overrideEarlyDeathVfx;
    v.HasProjectileDeathVFX         = o.HasProjectileDeathVFX;
    v.CenterDeathVFXOnProjectile    = o.CenterDeathVFXOnProjectile;
    v.suppressHitEffectsIfOffscreen = o.suppressHitEffectsIfOffscreen;
    return p;
  }

  /// <summary>Copy a projectile's impact VFX across the board from another gun's default projectile (ItemHelper version)</summary>
  public static Projectile CopyAllImpactVFX(this Projectile p, Items other)
  {
    p.CopyAllImpactVFX((ItemHelper.Get(other) as Gun).DefaultModule.projectiles[0]);
    return p;
  }

  /// <summary>Check if an enemy is hostile</summary>
  public static bool IsHostile(this AIActor e, bool canBeDead = false, bool canBeNeutral = false)
  {
    if (!e || !e.isActiveAndEnabled)
      return false;
    HealthHaver h = e.healthHaver;
    return e && !e.IsGone && e.IsNormalEnemy && e.IsWorthShootingAt && (canBeNeutral || !e.IsHarmlessEnemy) && h && (canBeDead || h.IsAlive) && !h.isPlayerCharacter;
  }

  /// <summary>Check if an enemy is hostile and a non-boss</summary>
  public static bool IsHostileAndNotABoss(this AIActor e, bool canBeDead = false, bool canBeNeutral = false)
  {
    if (!e || !e.isActiveAndEnabled)
      return false;
    HealthHaver h = e.healthHaver;
    return e && !e.IsGone && e.IsNormalEnemy && e.IsWorthShootingAt && (canBeNeutral || !e.IsHarmlessEnemy) && h && !h.IsBoss && !h.IsSubboss &&  (canBeDead || h.IsAlive) && !h.isPlayerCharacter;
  }

  /// <summary>Check if an enemy is a boss</summary>
  public static bool IsABoss(this AIActor e, bool canBeDead = false)
  {
    if (!e || !e.isActiveAndEnabled)
      return false;
    HealthHaver h = e.healthHaver;
    return h && (h.IsBoss || h.IsSubboss) && (canBeDead || h.IsAlive);
  }

  /// <summary>Set the Alpha of a GameObject's sprite</summary>
  public static void SetAlpha(this GameObject g, float a)
  {
    if (g && g.GetComponent<Renderer>() is Renderer r)
      r.SetAlpha(a);
  }

  /// <summary>Set the Alpha of a Component's sprite (attached to the base component)</summary>
  public static void SetAlpha(this Component c, float a)
  {
    if (c && c.gameObject && c.gameObject.GetComponent<Renderer>() is Renderer r)
      r.SetAlpha(a);
  }

  /// <summary>Set the Alpha of a GameObject's sprite immediately and avoid the 1-frame opacity delay upon creation</summary>
  public static void SetAlphaImmediate(this GameObject g, float a)
  {
    if (!g || g.GetComponent<Renderer>() is not Renderer r)
      return;
    r.SetAlpha(a);
    if (g.GetComponent<tk2dSpriteAnimator>() is tk2dSpriteAnimator animator)
      animator.LateUpdate();
  }

  /// <summary>Set the Alpha of a Component's sprite immediately and avoid the 1-frame opacity delay upon creation</summary>
  public static void SetAlphaImmediate(this Component c, float a)
  {
    if (!c || !c.gameObject || c.gameObject.GetComponent<Renderer>() is not Renderer r)
      return;
    r.SetAlpha(a);
    if (c.gameObject.GetComponent<tk2dSpriteAnimator>() is tk2dSpriteAnimator animator)
      animator.LateUpdate();
  }

  /// <summary>Add emissiveness to a game object</summary>
  public static void SetGlowiness(this GameObject g, float a)
  {
    if (g.GetComponent<tk2dBaseSprite>() is tk2dBaseSprite sprite)
      sprite.SetGlowiness(a);
  }

  public static void SetGlowiness(this tk2dBaseSprite sprite, float glowAmount, Color? glowColor = null, Color? overrideColor = null, bool? clampBrightness = null, float? glowColorPower = null)
  {
    sprite.usesOverrideMaterial = true;
    Material m = sprite.renderer.material;
    if (glowColor is Color c)
    {
      m.shader = ShaderCache.Acquire("Brave/LitTk2dCustomFalloffTiltedCutoutEmissive"); //NOTE: tintable version doesn't have an _EmissiveColor property
      m.SetFloat(CwaffVFX._EmissiveColorPowerId, glowColorPower ?? 1.55f);
      m.SetColor(CwaffVFX._EmissiveColorId, c);
    }
    else
      m.shader = ShaderCache.Acquire("Brave/LitTk2dCustomFalloffTintableTiltedCutoutEmissive");
    if (clampBrightness.HasValue)
    {
      if (!clampBrightness.Value)
      {
        m.DisableKeyword("BRIGHTNESS_CLAMP_ON");
        m.EnableKeyword("BRIGHTNESS_CLAMP_OFF");
      }
      else
      {
        m.DisableKeyword("BRIGHTNESS_CLAMP_OFF");
        m.EnableKeyword("BRIGHTNESS_CLAMP_ON");
      }
    }
    m.SetFloat(CwaffVFX._EmissivePowerId, glowAmount);
    if (overrideColor is Color c2)
      m.SetColor(CwaffVFX._OverrideColorId, c2);
  }

  /// <summary>New, better version of SetGlowiness based on better understanding of shaders</summary>
  public static void MakeGlowyBetter(this tk2dBaseSprite sprite, float? glowAmount = null, Color? glowColor = null, float? glowColorPower = null,
    float sensitivity = 0.5f, Color? overrideColor = null, bool skipSetup = false)
  {
      Material newMat = sprite.renderer.material;
      if (!skipSetup)
        sprite.usesOverrideMaterial = true;
      newMat.MakeGlowyBetter(glowAmount, glowColor, glowColorPower, sensitivity, overrideColor, skipSetup);
  }

  /// <summary>New, better version of SetGlowiness based on better understanding of shaders</summary>
  public static void MakeGlowyBetter(this Material newMat, float? glowAmount = null, Color? glowColor = null, float? glowColorPower = null,
    float sensitivity = 0.5f, Color? overrideColor = null, bool skipSetup = false)
  {
      if (!skipSetup)
      {
        // copy some defaults from Gun Nut
        newMat.shader = ShaderCache.Acquire("Brave/LitCutoutUber_ColorEmissive");
        newMat.DisableKeyword("BRIGHTNESS_CLAMP_OFF");
        newMat.EnableKeyword("BRIGHTNESS_CLAMP_ON");
        newMat.DisableKeyword("EMISSIVE_OFF");
        newMat.EnableKeyword("EMISSIVE_ON");
        newMat.DisableKeyword("TINTING_OFF");
        newMat.EnableKeyword("TINTING_ON");
        newMat.DisableKeyword("PALETTE_ON");
        newMat.EnableKeyword("PALETTE_OFF");

        newMat.SetFloat(CwaffVFX._PerpendicularId, 1f);
        newMat.SetFloat(CwaffVFX._CutoffId, 0.5f);
        newMat.SetFloat(CwaffVFX._ValueMinId, 0.7f);
        newMat.SetFloat(CwaffVFX._ValueMaxId, 0.97f);
      }

      newMat.SetFloat(CwaffVFX._SensitivityId, sensitivity);
      if (glowAmount.HasValue)
        newMat.SetFloat(CwaffVFX._EmissivePowerId, glowAmount.Value);
      if (glowColorPower.HasValue)
        newMat.SetFloat(CwaffVFX._EmissiveColorPowerId, glowColorPower.Value);
      if (glowColor.HasValue)
        newMat.SetColor(CwaffVFX._EmissiveColorId, glowColor.Value);
      if (overrideColor.HasValue)
        newMat.SetColor(CwaffVFX._OverrideColorId, overrideColor.Value);
  }

  /// <summary>Randomly add or subtract an amount from an angle</summary>
  public static float AddRandomSpread(this float angle, float spread)
  {
    return angle + (Lazy.CoinFlip() ? 1f : -1f) * spread * UnityEngine.Random.value;
  }

  /// <summary>Get a list including all of a players' passives, actives, and guns</summary>
  public static IEnumerable<PickupObject> AllItems(this PlayerController player)
  {
      if (!player)
          yield break;

      foreach(PickupObject item in player.passiveItems)
          yield return item;
      foreach(PickupObject item in player.activeItems)
          yield return item;
      foreach(PickupObject item in player.inventory.AllGuns)
          yield return item;
      yield break;
  }

  /// <summary>Get a passive item owned by the player</summary>
  public static bool HasPassive<T>(this PlayerController p) where T : PassiveItem
  {
    for (int i = 0; i < p.passiveItems.Count; ++i)
      if (p.passiveItems[i] is T)
        return true;
    return false;
  }

  /// <summary>Get a passive item owned by the player</summary>
  public static bool HasPassive(this PlayerController p, int id)
  {
    for (int i = 0; i < p.passiveItems.Count; ++i)
      if (p.passiveItems[i].PickupObjectId == id)
        return true;
    return false;
  }

  /// <summary>Get an active item owned by the player</summary>
  public static bool HasActive<T>(this PlayerController p) where T : PlayerItem
  {
    for (int i = 0; i < p.activeItems.Count; ++i)
      if (p.activeItems[i] is T)
        return true;
    return false;
  }

  /// <summary>Get an active item owned by the player</summary>
  public static bool HasActive(this PlayerController p, int id)
  {
    for (int i = 0; i < p.activeItems.Count; ++i)
      if (p.activeItems[i].PickupObjectId == id)
        return true;
    return false;
  }

  /// <summary>Get a gun owned by the player</summary>
  public static bool HasGun<T>(this PlayerController p) where T : Gun
  {
    for (int i = 0; i < p.inventory.AllGuns.Count; ++i)
      if (p.inventory.AllGuns[i] is T)
        return true;
    return false;
  }

  /// <summary>Get a gun owned by the player</summary>
  public static bool HasGun(this PlayerController p, int id)
  {
    for (int i = 0; i < p.inventory.AllGuns.Count; ++i)
      if (p.inventory.AllGuns[i].PickupObjectId == id)
        return true;
    return false;
  }

  /// <summary>Get a passive item owned by the player</summary>
  public static T GetPassive<T>(this PlayerController p) where T : PassiveItem
  {
    for (int i = 0; i < p.passiveItems.Count; ++i)
      if (p.passiveItems[i] is T t)
        return t;
    return null;
  }

  /// <summary>Get a passive item owned by the player by id</summary>
  public static PassiveItem GetPassive(this PlayerController p, int id)
  {
    for (int i = 0; i < p.passiveItems.Count; ++i)
      if (p.passiveItems[i].PickupObjectId == id)
        return p.passiveItems[i];
    return null;
  }

  /// <summary>Get an active item owned by the player</summary>
  public static T GetActive<T>(this PlayerController p) where T : PlayerItem
  {
    for (int i = 0; i < p.activeItems.Count; ++i)
      if (p.activeItems[i] is T t)
        return t;
    return null;
  }

  /// <summary>Get an active item owned by the player by id</summary>
  public static PlayerItem GetActive(this PlayerController p, int id)
  {
    for (int i = 0; i < p.activeItems.Count; ++i)
      if (p.activeItems[i].PickupObjectId == id)
        return p.activeItems[i];
    return null;
  }

  /// <summary>Get a gun owned by the player</summary>
  public static T GetGun<T>(this PlayerController p) where T : GunBehaviour
  {
    for (int i = 0; i < p.inventory.AllGuns.Count; ++i)
      if (p.inventory.AllGuns[i].gameObject.GetComponent<T>() is T t)
        return t;
    return null;
  }

  /// <summary>Get a gun owned by the player by id</summary>
  public static Gun GetGun(this PlayerController p, int id)
  {
    for (int i = 0; i < p.inventory.AllGuns.Count; ++i)
      if (p.inventory.AllGuns[i].PickupObjectId == id)
        return p.inventory.AllGuns[i];
    return null;
  }

  /// <summary>Clamps a float between two numbers (default 0 and 1)</summary>
  public static float Clamp(this float f, float min = 0f, float max = 1f)
  {
    return (f < min) ? min : ((f > max) ? max : f);
  }

  /// <summary>Check the number of hits a player is away from death</summary>
  public static int NumHitsFromDeath(this PlayerController player)
  {
    float hits = player.healthHaver.Armor;
    if (!player.ForceZeroHealthState)
      hits += 2f * player.healthHaver.GetCurrentHealth();
    return Mathf.RoundToInt(hits);
  }

  /// <summary>Check if a player is in a boss room</summary>
  public static bool InBossRoom(this PlayerController player)
  {
      return player.GetAbsoluteParentRoom().area.PrototypeRoomCategory == PrototypeDungeonRoom.RoomCategory.BOSS;
  }

  /// <summary>Fisher-Yates Shuffle: https://forum.unity.com/threads/clever-way-to-shuffle-a-list-t-in-one-line-of-c-code.241052/</summary>
  public static void Shuffle<T>(this IList<T> ts) {
      var count = ts.Count;
      var last = count - 1;
      for (var i = 0; i < last; ++i) {
          var r = UnityEngine.Random.Range(i, count);
          var tmp = ts[i];
          ts[i] = ts[r];
          ts[r] = tmp;
      }
  }

  private static readonly List<int> _Indices = new();
  /// <summary>Return the elements of a ReadOnlyCollection in a random order.</summary>
  public static IEnumerable<T> InRandomOrder<T>(this ReadOnlyCollection<T> self)
  {
    int count = self.Count;
    _Indices.Clear();
    for (int i = 0; i < count; ++i)
      _Indices.Add(i);
    _Indices.Shuffle();
    foreach (int i in _Indices)
      yield return self[i];
  }

  /// <summary>Advances an IEnumerator and returns the next element, or the default if none is available.</summary>
  public static T Advance<T>(this IEnumerator<T> self)
  {
    return self.MoveNext() ? self.Current : default;
  }

  /// <summary>Copy and shuffle a list</summary>
  public static List<T> CopyAndShuffle<T>(this List<T> list)
  {
    List<T> shuffled = new();
    foreach (T item in list)
      shuffled.Add(item);
    shuffled.Shuffle();
    return shuffled;
  }

  /// <summary>Get a numerical quality for a PickupObject</summary>
  public static int QualityGrade (this PickupObject pickup)
  {
    switch (pickup.quality)
    {
      case ItemQuality.S: return 5;
      case ItemQuality.A: return 4;
      case ItemQuality.B: return 3;
      case ItemQuality.C: return 2;
      case ItemQuality.D: return 1;
      default:            return 0;
    }
  }

  /// <summary>Get the highest quality item in a list</summary>
  public static PickupObject HighestQualityItem<T>(this List<T> pickups) where T : PickupObject
  {
    if (pickups == null || pickups.Count == 0)
      return null;
    PickupObject best = pickups[0];
    foreach (PickupObject p in pickups)
    {
      if (p.QualityGrade() > best.QualityGrade())
        best = p;
    }
    return best;
  }

  /// <summary>Select a random element from an array</summary>
  public static T ChooseRandom<T>(this T[] source)
  {
      if (source.Length == 0)
        return default(T);
      return source[UnityEngine.Random.Range(0,source.Length)];
  }

  /// <summary>Select a random element from a list</summary>
  public static T ChooseRandom<T>(this List<T> source)
  {
      if (source == null || source.Count == 0)
        return default(T);
      return source[UnityEngine.Random.Range(0,source.Count)];
  }

  /// <summary>Select a random element from a ReadOnlyCollection</summary>
  public static T ChooseRandom<T>(this ReadOnlyCollection<T> source)
  {
      if (source == null || source.Count == 0)
        return default(T);
      return source[UnityEngine.Random.Range(0,source.Count)];
  }

  /// <summary>Select a random element from an enum</summary>
  public static T ChooseRandom<T>() where T : Enum
  {
      var v = Enum.GetValues(typeof (T));
      return (T) v.GetValue(UnityEngine.Random.Range(0,v.Length));
  }

  /// <summary>Check if enemies are actively spawning in a room</summary>
  public static bool NewWaveOfEnemiesIsSpawning(this RoomHandler room)
  {
    foreach (AIActor enemy in room.SafeGetEnemiesInRoom())
      if (!enemy.isActiveAndEnabled || !enemy.IsValid || !enemy.HasBeenAwoken)
        return true;
    return false;
  }

  /// <summary>Check if we have line of sight to a target from start without walls interfering</summary>
  public static bool HasLineOfSight(this Vector2 start, Vector2 target)
  {
    Vector2 dirVec = target - start;
    RaycastResult collision;
    bool collided = PhysicsEngine.Instance.Raycast(start, dirVec, dirVec.magnitude, out collision, true, false);
    RaycastResult.Pool.Free(ref collision);
    return !collided;
  }

  /// <summary>Clear a gun's default audio events</summary>
  public static Gun ClearDefaultAudio(this Gun gun)
  {
    gun.gunSwitchGroup = Items.Banana.AsGun().gunSwitchGroup; // banana has silent reload and charge audio
    gun.PreventNormalFireAudio = true;
    gun.OverrideNormalFireAudioEvent = "";
    return gun;
  }

  /// <summary>Set an audio event for a specific frame of a gun's animation</summary>
  public static Gun SetGunAudio(this Gun gun, string name = null, string audio = "", int frame = 0)
  {
    tk2dSpriteAnimationFrame aframe = gun.spriteAnimator.GetClipByName(name).frames[frame];
    aframe.triggerEvent = !string.IsNullOrEmpty(audio);
    aframe.eventAudio = audio;
    return gun;
  }

  /// <summary>Set an audio event for several frames of a gun's animation</summary>
  public static Gun SetGunAudio(this Gun gun, string name = null, string audio = "", params int[] frames)
  {
    foreach (int frame in frames)
      gun.SetGunAudio(name: name, audio: audio, frame: frame);
    return gun;
  }

  /// <summary>needs to use Alexandria version because fireaudio overrides are not serialized</summary>
  public static Gun SetFireAudio(this Gun gun, string audio = "", int frame = 0)
  {
    return gun.SetGunAudio(name: gun.shootAnimation, audio: audio, frame: frame);
  }
  public static Gun SetFireAudio(this Gun gun, string audio = "", params int[] frames)
  {
    foreach (int frame in frames)
      gun.SetFireAudio(audio: audio, frame: frame);
    return gun;
  }
  public static Gun SetReloadAudio(this Gun gun, string audio = "", int frame = 0)
  {
    return gun.SetGunAudio(name: gun.reloadAnimation, audio: audio, frame: frame);
  }
  public static Gun SetReloadAudio(this Gun gun, string audio = "", params int[] frames)
  {
    foreach (int frame in frames)
      gun.SetGunAudio(name: gun.reloadAnimation, audio: audio, frame: frame);
    return gun;
  }
  public static Gun SetChargeAudio(this Gun gun, string audio = "", int frame = 0)
  {
    return gun.SetGunAudio(name: gun.chargeAnimation, audio: audio, frame: frame);
  }
  public static Gun SetChargeAudio(this Gun gun, string audio = "", params int[] frames)
  {
    foreach (int frame in frames)
      gun.SetGunAudio(name: gun.chargeAnimation, audio: audio, frame: frame);
    return gun;
  }
  public static Gun SetIdleAudio(this Gun gun, string audio = "", int frame = 0)
  {
    return gun.SetGunAudio(name: gun.idleAnimation, audio: audio, frame: frame);
  }
  public static Gun SetIdleAudio(this Gun gun, string audio = "", params int[] frames)
  {
    foreach (int frame in frames)
      gun.SetGunAudio(name: gun.idleAnimation, audio: audio, frame: frame);
    return gun;
  }
  public static Gun SetMuzzleVFX(this Gun gun, string resPath = null, float fps = 60, bool loops = false, float scale = 1.0f, Anchor anchor = Anchor.MiddleLeft,
    bool orphaned = false, float emissivePower = -1, float emissiveColorPower = -1f, Color? emissiveColor = null, bool continuous = false, bool unlit = true,
    float lightStrength = 0f, float lightRange = 0f, Color? lightColor = null, float emissiveSensitivity = 0.5f, bool attached = true)
  {
    if (string.IsNullOrEmpty(resPath))
    {
      gun.muzzleFlashEffects = null; //.type = VFXPoolType.None;
      return gun;
    }

    gun.muzzleFlashEffects = VFX.CreatePool(resPath, fps: fps,
      loops: loops, scale: scale, anchor: anchor, alignment: VFXAlignment.Fixed, orphaned: orphaned, attached: attached, emissivePower: emissivePower, emissiveColour: emissiveColor,
      emissiveColorPower: emissiveColorPower, unlit: unlit, lightStrength: lightStrength, lightRange: lightRange, lightColor: lightColor, emissiveSensitivity: emissiveSensitivity);
    gun.usesContinuousMuzzleFlash = continuous;
    return gun;
  }

  public static Gun SetMuzzleVFX(this Gun gun, Items gunToCopyFrom, bool onlyCopyBasicEffects = true)
  {
    Gun otherGun = gunToCopyFrom.AsGun();
    if (!otherGun)
      return gun;

    gun.muzzleFlashEffects = otherGun.muzzleFlashEffects;
    if (onlyCopyBasicEffects)
      return gun;

    gun.usesContinuousMuzzleFlash  = otherGun.usesContinuousMuzzleFlash;
    gun.finalMuzzleFlashEffects    = otherGun.finalMuzzleFlashEffects;
    gun.CriticalMuzzleFlashEffects = otherGun.CriticalMuzzleFlashEffects;
    return gun;
  }

  public static Gun SetMuzzleVFX(this Gun gun, VFXPool muzzleVFX)
  {
    gun.muzzleFlashEffects = muzzleVFX;
    return gun;
  }

  public static Gun SetCasing(this Gun gun, Items otherGun)
  {
    gun.shellCasing = otherGun.AsGun().shellCasing;
    return gun;
  }

  /// <summary>Sets a gun's casing sprite to a custom sprite from the VFX collection.</summary>
  public static Gun SetCasing(this Gun gun, string spritePath)
  {
    GameObject casing = gun.shellCasing = Items.Ak47.AsGun().shellCasing.ClonePrefab();
    casing.GetComponent<tk2dBaseSprite>().SetSprite(VFX.Collection, VFX.Collection.GetSpriteIdByName(spritePath));
    return gun;
  }

  /// <summary>Hacky function for using a Gun's clip transform as its casing transform because I'm already using the casing transform as the barrel transform. ):</summary>
  public static Gun UseClipTransformForCasing(this Gun gun)
  {
    tk2dSpriteDefinition.AttachPoint[] aps = gun.AttachPointsForClip(gun.shootAnimation);
    if (aps == null)
      return gun;
    for (int i = 0; i < aps.Length; ++i)
      if (aps[i].name == "Casing")
        aps[i].name = "CasingButGone";
    for (int i = 0; i < aps.Length; ++i)
      if (aps[i].name == "Clip")
        aps[i].name = "Casing";
    return gun;
  }

  // Gets the actual rectangle corresponding to the the outermost walls of a room
  //   - Useful for boss fights
  //   - Useful for phasing checks
  /// <summary>private const int _ROOM_PIXEL_FUDGE_FACTOR = 16;</summary>
  private const int _ROOM_PIXEL_FUDGE_FACTOR = 8;
  public static Rect GetRoomPixelBorder(this RoomHandler room)
  {
    Rect roomRect = room.GetBoundingRect();
    Rect roomPixelRect = new Rect(16 * roomRect.xMin, 16 * roomRect.yMin, 16 * roomRect.width, 16 * roomRect.height);
    return roomPixelRect.Inset(1, 1, _ROOM_PIXEL_FUDGE_FACTOR, 1).Inset(8);
  }

  public static bool FullyWithinRoom(this PlayerController pc, RoomHandler room = null) //REFACTOR: can probably remove this
  {
    return pc.specRigidbody.PixelColliders[0].FullyWithin((room ?? pc.CurrentRoom).GetRoomPixelBorder());
  }

  public static bool ForceConstrainToRoom(this PlayerController pc, RoomHandler room) //REFACTOR: can probably use MovementRestrictor
  {
    // ETGModConsole.Log($"position is {pc.specRigidbody.Position.PixelPosition}");

    Position oldPosition = pc.specRigidbody.Position;
    PixelCollider collider = pc.specRigidbody.PixelColliders[0];
    // ETGModConsole.Log($"bounds are {collider.Min} to {collider.Max}");
    Rect roomRect = room.GetRoomPixelBorder();

    bool adjusted = false;
    Vector2 vector = pc.transform.position.XY();

    if (collider.MinX < roomRect.xMin)
    {
      IntVector2 force = new IntVector2(1, 0) * (int)(roomRect.xMin - collider.MinX);
      // ETGModConsole.Log($"pushing right with force {force}");
      vector += PhysicsEngine.PixelToUnit(force);
      adjusted = true;
    }
    else if (collider.MaxX > roomRect.xMax)
    {
      IntVector2 force = new IntVector2(1, 0) * (int)(roomRect.xMax - collider.MaxX);
      // ETGModConsole.Log($"pushing left with force {force}");
      vector += PhysicsEngine.PixelToUnit(force);
      adjusted = true;
    }

    if (collider.MinY < roomRect.yMin)
    {
      IntVector2 force = new IntVector2(0, 1) * (int)(roomRect.yMin - collider.MinY);
      // ETGModConsole.Log($"pushing up with force {force}");
      vector += PhysicsEngine.PixelToUnit(force);
      adjusted = true;
    }
    else if (collider.MaxY > roomRect.yMax)
    {
      IntVector2 force = new IntVector2(0, 1) * (int)(roomRect.yMax - collider.MaxY);
      // ETGModConsole.Log($"pushing down with force {force}");
      vector += PhysicsEngine.PixelToUnit(force);
      adjusted = true;
    }

    if (adjusted)
    {
      pc.transform.position = vector;
      pc.specRigidbody.Reinitialize();
    }
    return adjusted;
  }

  /// <summary>Check if a PixelColider is fully within a rectangle</summary>
  public static bool FullyWithin(this PixelCollider self, Rect other)
  {
    return new Rect(self.MinX, self.MinY, self.Dimensions.X, self.Dimensions.Y).FullyWithin(other);
  }

  /// <summary>Check if a rectangle is fully within another rectangle</summary>
  public static bool FullyWithin(this Rect self, Rect other)
  {
    bool xwithin = self.xMin > other.xMin && self.xMax < other.xMax;
    bool ywithin = self.yMin > other.yMin && self.yMax < other.yMax;
    return xwithin && ywithin;
  }

  /// <summary>Set some basic attributes for each gun</summary>
  /// <param name="gun">The gun we're setting attributes for.</param>
  /// <param name="quality">The item quality of the gun.</param>
  /// <param name="gunClass">The gun class of the gun.</param>
  /// <param name="reloadTime">The base time it takes the gun to reload.</param>
  /// <param name="ammo">The base ammo for the gun.</param>
  /// <param name="audioFrom">The gun whose audio switches we use.</param>
  /// <param name="defaultAudio">Whether we use the gun's default audio (true) or no audio at all (false) by default.</param>
  /// <param name="infiniteAmmo">Whether the gun has infinite ammo.</param>
  /// <param name="canGainAmmo">Whether the gun can gaim ammo via normal means.</param>
  /// <param name="canReloadNoMatterAmmo">Whether the gun can reload even when out of ammo.</param>
  /// <param name="doesScreenShake">Whether firing the gun does a screen shake effect.</param>
  /// <param name="idleFps">FPS for the gun's idle animation.</param>
  /// <param name="shootFps">FPS for the gun's fire animation.</param>
  /// <param name="reloadFps">FPS for the gun's reload animation.</param>
  /// <param name="chargeFps">FPS for the gun's charge animation.</param>
  /// <param name="introFps">FPS for the gun's intro animation.</param>
  /// <param name="altShootFps">FPS for the gun's alternate fire animation.</param>
  /// <param name="fireAudio">Audio for the first frame of the gun's fire animation.</param>
  /// <param name="reloadAudio">Audio for the first frame of the gun's reload animation.</param>
  /// <param name="introAudio">Audio for the first frame of the gun's intro animation.</param>
  /// <param name="loopChargeAt">Frame at which the gun's charge animation should be looped.</param>
  /// <param name="loopReloadAt">Frame at which the gun's reload animation should be looped.</param>
  /// <param name="loopFireAt">Frame at which the gun's fire animation should be looped.</param>
  /// <param name="muzzleFrom">The gun whose muzzle effects we should use.</param>
  /// <param name="modulesAreTiers">Whether the gun's currently active module corresponds to its current tier.</param>
  /// <param name="muzzleVFX">The muzzle VFX object for the gun.</param>
  /// <param name="muzzleFps">FPS for the gun's muzzle VFX.</param>
  /// <param name="muzzleScale">Scale for the gun's muzzle VFX.</param>
  /// <param name="muzzleAnchor">Anchor for the gun's muzzle VFX.</param>
  /// <param name="muzzleEmission">Emission for the gun's muzzle VFX.</param>
  /// <param name="muzzleEmissionColor">Emission color for the gun's muzzle VFX.</param>
  /// <param name="muzzleEmissionColorPower">Emissiive color power for the gun's muzzle VFX.</param>
  /// <param name="muzzleLit">Whether the gun's muzzle VFX are lit (true) or unlit (false, default).</param>
  /// <param name="muzzleLightStrength">The strength of the lighting produced by the muzzle. Note this is separate from muzzle emission.</param>
  /// <param name="muzzleLightRange">The range of the lighting produced by the muzzle.</param>
  /// <param name="muzzleLightColor">The color of the lighting produced by the muzzle.</param>
  /// <param name="carryOffset">Pixel offset for the gun's carry point relative to the player.</param>
  /// <param name="preventRotation">Whether the gun should be prevented from rotating with the player's aim direction.</param>
  /// <param name="curse">The amount of curse gained from picking up the gun.</param>
  /// <param name="continuousFire">Whether the gun uses a continuous fire animation.</param>
  /// <param name="dynamicBarrelOffsets">Whether the gun's barrel offset is updated dynamically with its animations.</param>
  /// <param name="banFromBlessedRuns">Whether the gun should be blanned from Blessed Mode's random gun selection.</param>
  /// <param name="rampUpFireRate">Whether the gun's rate of fire changes as it's continuously fired.</param>
  /// <param name="rampUpFactor">How quickly the gun's rate of fire changes as it's continuously fired.</param>
  /// <param name="suppressFireAnim">Whether the fire animation for the gun should be completely disabled.</param>
  /// <param name="suppressReloadAnim">Whether the reload animation for the gun should be completely disabled.</param>
  /// <param name="handedness">Overrides the handedness of the gun.</param>
  /// <param name="autoPlay">Whether the gun's animations should automatically play by default.</param>
  /// <param name="attacksThroughWalls">Whether the gun may be fired while pointed inside a wall.</param>
  /// <param name="suppressReloadLabel">Whether the "Reload" label should be suppressed when the current clip is empty.</param>
  /// <param name="percentSpeedWhileCharging">Speed multiplier to apply to the player while the gun is charging.</param>
  /// <param name="percentSpeedWhileReloading">Speed multiplier to apply to the player while the gun is reloading.</param>
  /// <param name="onlyUsesIdleInWeaponBox">Whether the gun should only play its idle animation in the weapon box.</param>
  /// <param name="continuousFireAnimation">Whether the gun uses a continuous fire animation [DUPLICATE HARMONY PATCH VERSION].</param>
  /// <param name="preventRollingWhenCharging">Whether dodge rolling should be disabled while the gun is charging.</param>
  /// <param name="percentSpeedWhileFiring">Speed multiplier to apply to the player while the gun is firing.</param>
  /// <param name="smoothReload">If non-negative, automatically adjusts the speed of the gun's reload animation to finish smoothReload seconds before the reload itself finishes.</param>
  /// <param name="canAttackWhileRolling">If true, the gun can be fired while dodge rolling.</param>
  /// <param name="isStarterGun">If true, the gun is marked as a starter gun for Paradox / achievement purposes.</param>
  /// <param name="preventDuctTape">If true, prevents Duct Tape from being used on this item.</param>
  /// <param name="muzzleEmissionSensitivity">The emissive sensitivity of the lighting produced by the muzzle.</param>
  /// <param name="preventVolleyModifications">If true, prevents volley modification items such as Scattershot from being applied to the gun.</param>
  /// <param name="undroppableStarter">If true, gun is undroppable as a starter item.</param>
  /// <param name="muzzleOrphaned">If true, muzzles effects remain attached to the gun; if false, muzzle effects stay where they are spawned.</param>
  /// <param name="lowersAudioWhileFiring">If true, other audio is lowered while the gun is firing.</param>
  /// <param name="manuallyHandleCooldown">If true, prevents TriggerModuleCooldown() from being called so cooldown can be manually managed.</param>
  public static Gun SetAttributes(this Gun gun, ItemQuality quality, GunClass gunClass, float reloadTime, int ammo,
    Items audioFrom = Items.Banana, bool defaultAudio = false, bool infiniteAmmo = false, bool canGainAmmo = true, bool canReloadNoMatterAmmo = false, bool? doesScreenShake = null,
    int? idleFps = null, int? shootFps = null, int? reloadFps = null, int? chargeFps = null, int? introFps = null, int? altShootFps = null, string fireAudio = null, string reloadAudio = null, string introAudio = null,
    int loopChargeAt = -1, int loopReloadAt = -1, int loopFireAt = -1, Items? muzzleFrom = null, bool modulesAreTiers = false, string muzzleVFX = null, int muzzleFps = 60,
    float muzzleScale = 1.0f, Anchor muzzleAnchor = Anchor.MiddleLeft, float muzzleEmission = -1f, Color? muzzleEmissionColor = null, float muzzleEmissionColorPower = -1f, bool muzzleLit = false, float muzzleLightStrength = 0f,
    float muzzleLightRange = 0f, Color? muzzleLightColor = null, IntVector2? carryOffset = null, bool preventRotation = false, float curse = 0f, bool continuousFire = false,
    bool dynamicBarrelOffsets = false, bool banFromBlessedRuns = false, bool rampUpFireRate = false, float rampUpFactor = 0f, bool suppressFireAnim = false, bool suppressReloadAnim = false,
    GunHandedness handedness = GunHandedness.AutoDetect, bool autoPlay = true, bool attacksThroughWalls = false, bool suppressReloadLabel = false, float percentSpeedWhileCharging = 1.0f,
    bool onlyUsesIdleInWeaponBox = false, bool continuousFireAnimation = false, bool preventRollingWhenCharging = false, float percentSpeedWhileFiring = 1.0f, float smoothReload = -1f, bool canAttackWhileRolling = false,
    bool isStarterGun = false, float percentSpeedWhileReloading = 1.0f, bool preventDuctTape = false, float muzzleEmissionSensitivity = 0.5f, bool preventVolleyModifications = false, bool undroppableStarter = false,
    bool muzzleOrphaned = false, bool lowersAudioWhileFiring = false, bool manuallyHandleCooldown = false)
  {
    CwaffGun cg = gun.gameObject.GetComponent<CwaffGun>();

    gun.quality = quality;
    gun.reloadTime = reloadTime;
    gun.gunClass = gunClass;
    gun.SetBaseMaxAmmo(ammo);
    gun.CurrentAmmo = gun.GetBaseMaxAmmo(); // necessary iff gun basemaxammo > 1000

    gun.gunHandedness = handedness;
    gun.preventRotation = preventRotation;
    gun.gunSwitchGroup = audioFrom.AsGun().gunSwitchGroup;
    gun.InfiniteAmmo = infiniteAmmo;
    gun.CanGainAmmo = canGainAmmo;
    gun.CanReloadNoMatterAmmo = canReloadNoMatterAmmo;
    gun.Volley.ModulesAreTiers = modulesAreTiers;
    gun.GainsRateOfFireAsContinueAttack = rampUpFireRate;
    gun.CanAttackThroughObjects = attacksThroughWalls;
    gun.OnlyUsesIdleInWeaponBox = onlyUsesIdleInWeaponBox;
    gun.StarterGunForAchievement = isStarterGun;
    gun.PreventStartingOwnerFromDropping = undroppableStarter;
    gun.lowersAudioWhileFiring = lowersAudioWhileFiring;
    if (rampUpFireRate)
      gun.RateOfFireMultiplierAdditionPerSecond = rampUpFactor;

    gun.doesScreenShake = doesScreenShake ?? gun.doesScreenShake;
    gun.spriteAnimator.playAutomatically = autoPlay;

    if (!defaultAudio)
      gun.ClearDefaultAudio();

    if (banFromBlessedRuns)
      gun.SetTag("exclude_blessed");

    if (continuousFire)
    {
      gun.usesContinuousFireAnimation = true;
      gun.LoopAnimation(gun.shootAnimation);
    }
    if (continuousFireAnimation)
      cg.continuousFireAnimation = true;
    if (smoothReload >= 0f) // smooth reload = synchronize reload animation speed with reload speed
    {
      cg.useSmoothReload = true;
      cg.smoothReloadOffset = smoothReload;
    }

    cg.canAttackWhileRolling = canAttackWhileRolling;
    cg.preventDuctTape = preventDuctTape;
    cg.preventVolleyModifications = preventVolleyModifications;
    cg.percentSpeedWhileCharging = percentSpeedWhileCharging;
    cg.percentSpeedWhileReloading = percentSpeedWhileReloading;
    cg.percentSpeedWhileFiring = percentSpeedWhileFiring;
    cg.manuallyHandleCooldown = manuallyHandleCooldown;
    if (dynamicBarrelOffsets)
      CwaffGun.SetUpDynamicBarrelOffsets(gun);
    if (suppressReloadLabel)
      cg.suppressReloadLabel = true;
    if (preventRollingWhenCharging)
      cg.preventRollingWhenCharging = true;

    if (curse != 0f)
      gun.AddStatToGun(StatType.Curse.Add(curse));
    if (carryOffset.HasValue)
      gun.carryPixelOffset = carryOffset.Value;

    if (idleFps.HasValue)
      gun.SetAnimationFPS(gun.GetOriginalIdleAnimationName(), idleFps.Value);
    if (shootFps.HasValue)
      gun.SetAnimationFPS(gun.shootAnimation, shootFps.Value);
    if (altShootFps.HasValue)
      gun.SetAnimationFPS(gun.alternateShootAnimation, altShootFps.Value);
    if (reloadFps is int reloadFpsValue)
    {
      if (reloadFpsValue == GunData.MATCH_ANIM)
        gun.SetAnimationFPS(gun.reloadAnimation, (int)(gun.spriteAnimator.GetClipByName(gun.reloadAnimation).frames.Length / gun.reloadTime));
      else
        gun.SetAnimationFPS(gun.reloadAnimation, reloadFpsValue);
    }
    if (chargeFps.HasValue)  gun.SetAnimationFPS(gun.chargeAnimation, chargeFps.Value);
    if (introFps.HasValue)   gun.SetAnimationFPS(gun.introAnimation, introFps.Value);
    if (fireAudio != null)   gun.SetFireAudio(fireAudio);  //NOTE: intentionally allowing empty strings here, just not null ones
    if (reloadAudio != null) gun.SetReloadAudio(reloadAudio);
    if (introAudio != null)  gun.SetGunAudio(gun.introAnimation, introAudio);
    if (loopChargeAt >= 0)   gun.LoopAnimation(gun.chargeAnimation, loopChargeAt);
    if (loopReloadAt >= 0)   gun.LoopAnimation(gun.reloadAnimation, loopReloadAt);
    if (loopFireAt >= 0)     gun.LoopAnimation(gun.shootAnimation, loopFireAt);

    if (muzzleFrom.HasValue)
      gun.SetMuzzleVFX(muzzleFrom.Value);
    else if (muzzleVFX == null)
      gun.SetMuzzleVFX();
    else
    {
      gun.SetMuzzleVFX(
        resPath            : muzzleVFX,
        fps                : muzzleFps,
        scale              : muzzleScale,
        anchor             : muzzleAnchor,
        emissivePower      : muzzleEmission,
        emissiveColor      : muzzleEmissionColor,
        emissiveColorPower : muzzleEmissionColorPower,
        emissiveSensitivity: muzzleEmissionSensitivity,
        loops              : false,
        orphaned           : muzzleOrphaned,
        continuous         : false,
        unlit              : !muzzleLit,
        lightStrength      : muzzleLightStrength,
        lightRange         : muzzleLightRange,
        lightColor         : muzzleLightColor
        );
    }

    if (suppressFireAnim)
        gun.SuppressFireAnimations();
    if (suppressReloadAnim)
        gun.SuppressReloadAnimations();

    return gun;
  }

  /// <summary>Create a prefab trail, add it to a prefab projectile, and return the projectile.</summary>
  public static Projectile AttachTrail(this Projectile target, string spriteName, int fps = -1, string startAnim = null,
    float timeTillAnimStart = -1, float cascadeTimer = -1, float softMaxLength = -1, bool destroyOnEmpty = false, GameObject dispersalPrefab = null,
    Vector2? boneSpawnOffset = null, float? emissivePower = null, float? emissiveColorPower = null, Color? emissiveColor = null, float? emissiveSensitivity = null)
  {
      CwaffTrailController trail = VFX.CreateSpriteTrailObject(
          spriteName         : spriteName,
          fps                : fps,
          startAnim          : startAnim,
          timeTillAnimStart  : timeTillAnimStart,
          cascadeTimer       : cascadeTimer,
          softMaxLength      : softMaxLength,
          destroyOnEmpty     : destroyOnEmpty,
          dispersalPrefab    : dispersalPrefab
          );
      trail.gameObject.SetActive(true); // parent projectile is deactivated, so we want to re-activate ourselves so we display correctly when the projectile becomes active
      trail.gameObject.transform.parent = target.transform;
      if (emissivePower.HasValue || emissiveColorPower.HasValue || emissiveColor.HasValue)
        trail.gameObject.GetComponent<tk2dBaseSprite>().MakeGlowyBetter(glowAmount: emissivePower, glowColorPower: emissiveColorPower, glowColor: emissiveColor,
          sensitivity: emissiveSensitivity ?? 0.5f);
      trail.boneSpawnOffset = boneSpawnOffset ?? Vector2.zero;
      return target;
  }

  /// <summary>Add an existing prefab trail to a BraveBehaviour instance and return the trail.</summary>
  public static CwaffTrailController AddTrail(this BraveBehaviour target, CwaffTrailController trail)
  {
      GameObject instantiatedTrail = UnityEngine.Object.Instantiate(trail.gameObject);
      instantiatedTrail.transform.parent = target.transform;
      return instantiatedTrail.GetComponent<CwaffTrailController>();
  }

  /// <summary>Set the rotation of a projectile manually</summary>
  public static void SetRotation(this Projectile p, float angle)
  {
    p.m_transform.eulerAngles = new Vector3(0f, 0f, angle);
  }

  /// <summary>Add a new animation to the same collection as a reference sprite</summary>
  public static tk2dSpriteAnimationClip SetUpAnimation(this tk2dBaseSprite sprite, string animationName, float fps,
    tk2dSpriteAnimationClip.WrapMode wrapMode = tk2dSpriteAnimationClip.WrapMode.Once, bool copyMaterialSettings = false)
  {
    tk2dSpriteCollectionData collection = sprite.collection;
    tk2dSpriteDefinition referenceFrameDef = collection.spriteDefinitions[sprite.spriteId];
    tk2dSpriteAnimator anim = sprite.spriteAnimator;
    List<int> spriteIds = AtlasHelper.AddSpritesToCollection(ResMap.Get(animationName), collection).AsRange();
    if (copyMaterialSettings)
    {
      Material baseMat = referenceFrameDef.material;
      foreach (int fid in spriteIds)
        collection.spriteDefinitions[fid].CopyMaterialProps(baseMat);
    }
    tk2dSpriteAnimationClip clip = SpriteBuilder.AddAnimation(anim, collection, spriteIds, animationName, wrapMode, fps);
    // Lazy.DebugConsoleLog($"  created clip with name {clip.name} in collection {collection.name}");
    return clip;
  }

  /// <summary>Adds a new animation to an AIActor's sprite collection</summary>
  public static void AddSpecialAnimation(this AIActor actor, string spriteBaseName, string animName, float fps, bool loop = true,
    bool copyMaterialSettings = true, IntVector2 pixelOffset = default)
  {
      tk2dBaseSprite sprite = actor.sprite;
      DirectionalAnimation.DirectionType dType = Lazy.AutoDetectDirectionFromSpriteName(spriteBaseName);
      if (dType == DirectionalAnimation.DirectionType.None)
      {
          Lazy.RuntimeWarn($"failed to get animations for {spriteBaseName}");
          return;
      }

      DirectionalAnimation.SingleAnimation[] sa = DirectionalAnimation.m_combined[(int)dType];
      int nanims = sa.Length;
      string[] animNames = new string[nanims];
      tk2dSpriteCollectionData coll = sprite.collection;
      sprite.aiAnimator.OtherAnimations ??= new List<AIAnimator.NamedDirectionalAnimation>();
      for (int i = 0; i < nanims; ++i)
      {
          string aname = string.IsNullOrEmpty(sa[i].suffix) ? spriteBaseName : $"{spriteBaseName}_{sa[i].suffix}";
          // Lazy.DebugConsoleLog($"got {ResMap.Get(aname).Count} frames for animation {aname}");
          tk2dSpriteAnimationClip clip = sprite.SetUpAnimation(aname, fps, true ? tk2dSpriteAnimationClip.WrapMode.Loop : tk2dSpriteAnimationClip.WrapMode.Once,
            copyMaterialSettings: copyMaterialSettings);
          animNames[i] = clip.name;
          if (pixelOffset != default)
            clip.OffsetAllFrames(new Vector2(C.PIXEL_SIZE * pixelOffset.x, C.PIXEL_SIZE * pixelOffset.y));
      }
      AIAnimator.NamedDirectionalAnimation newOtheranim = new AIAnimator.NamedDirectionalAnimation
      {
          name = animName,
          anim = new DirectionalAnimation
          {
              Prefix    = (dType == DirectionalAnimation.DirectionType.Single)
                ? spriteBaseName  // NOTE: DirectionType.Single ignores AnimNames and just uses Prefix directly for animation resolution, so we need to do this
                : animName,
              AnimNames = animNames,
              Type      = dType,
              Flipped   = new DirectionalAnimation.FlipType[nanims],
          }
      };
      sprite.aiAnimator.OtherAnimations.Add(newOtheranim);
  }

  /// <summary>Same as PlaceAtPositionByAnchor(), but adjusted for sprite's current scale</summary>
  public static void PlaceAtScaledPositionByAnchor(this tk2dBaseSprite sprite, Vector3 position, Anchor anchor)
  {
      Vector2 scale = sprite.transform.localScale.XY();
      Vector2 anchorPos = sprite.GetRelativePositionFromAnchor(anchor);
      Vector2 relativePositionFromAnchor = new Vector2(scale.x * anchorPos.x, scale.y * anchorPos.y);
      // Vector2 relativePositionFromAnchor = Vector2.Cross(sprite.transform.localScale.XY(), sprite.GetRelativePositionFromAnchor(anchor));
      sprite.transform.position = position - relativePositionFromAnchor.ToVector3ZUp();
  }

  /// <summary>Same as PlaceAtPositionByAnchor(), but adjusted for sprite's current scale and rotation</summary>
  public static void PlaceAtRotatedPositionByAnchor(this tk2dBaseSprite sprite, Vector3 position, Anchor anchor)
  {
      Vector2 scale = sprite.transform.localScale.XY();
      Vector2 anchorPos = sprite.GetRelativePositionFromAnchor(anchor);
      Vector2 relativePositionFromAnchor = sprite.transform.rotation * new Vector2(scale.x * anchorPos.x, scale.y * anchorPos.y);
      // Vector2 relativePositionFromAnchor = Vector2.Cross(sprite.transform.localScale.XY(), sprite.GetRelativePositionFromAnchor(anchor));
      sprite.transform.position = position - relativePositionFromAnchor.ToVector3ZUp();
  }

  /// <summary>Remove and return last element from list</summary>
  public static T Pop<T>(this List<T> items)
  {
    T item = items[items.Count - 1];
    items.RemoveAt(items.Count - 1);
    return item;
  }

  /// <summary>Clear out all old behaviors for a BehaviorSpeculator and restart everything</summary>
  public static void FullyRefreshBehaviors(this BehaviorSpeculator self)
  {
    self.m_behaviors.Clear();
    self.RefreshBehaviors();
  }

  /// <summary>Set up custom ammo types from default resource paths and adds it to a projectile module and returns the module.</summary>
  public static ProjectileModule SetupCustomAmmoClip(this ProjectileModule mod, GunData b)
  {
      mod.SetupCustomAmmoClip(b.gun.EncounterNameOrDisplayName.InternalName());
      return mod;
  }

  /// <summary>Set up custom ammo types from a specific resource path and adds it to a projectile module and returns the module.</summary>
  public static ProjectileModule SetupCustomAmmoClip(this ProjectileModule mod, string clipname)
  {
      mod.ammoType       = GameUIAmmoType.AmmoType.CUSTOM;
      mod.customAmmoType = Lazy.SetupCustomAmmoClip(clipname);
      return mod;
  }

  /// <summary>Check if a player will die from next hit</summary>
  public static bool PlayerWillDieFromHit(this HealthHaver hh, HealthHaver.ModifyDamageEventArgs data)
  {
    if (data == EventArgs.Empty || data.ModifiedDamage <= 0f || !hh.IsVulnerable)
      return false; // if we weren't going to take damage anyway, nothing to do
    if (hh.Armor > 1 || hh.GetCurrentHealth() > data.ModifiedDamage)
      return false; // no character is one hit from death in this situation
    if (hh.Armor == 1 && hh.GetCurrentHealth() > 0)
      return false; // we have both armor and health, so we are not the robot, and we are fine
    return true;
  }

  /// <summary>Remove a shader from a gameObject</summary>
  public static void RemoveShader(this GameObject g, Shader shader)
  {
    if (!g || g.GetComponent<MeshRenderer>() is not MeshRenderer mr)
      return;
    Material[] sharedMaterials = mr.sharedMaterials;
    List<Material> list = new List<Material>();
    for (int i = 0; i < sharedMaterials.Length; i++)
    {
      if (sharedMaterials[i].shader != shader)
        list.Add(sharedMaterials[i]);
    }
    mr.sharedMaterials = list.ToArray();
  }

  /// <summary>Add a shader to a gameObject, and return the material for that shader</summary>
  public static Material GetOrAddShader(this GameObject g, Shader shader, bool atBeginning = true)
  {
    if (!g || g.GetComponent<MeshRenderer>() is not MeshRenderer component)
      return null;
    Material[] array = component.sharedMaterials;
    for (int i = 0; i < array.Length; i++)
      if (array[i].shader == shader)
        return array[i];
    Array.Resize(ref array, array.Length + 1);
    Material material = new Material(shader);
    material.SetTexture("_MainTex", array[0].GetTexture("_MainTex"));
    if (atBeginning)
    {
      for (int i = array.Length - 1; i > 1; --i)
        array[i] = array[i - 1];
      array[1] = material;
    }
    else
      array[array.Length - 1] = material;
    component.sharedMaterials = array;
    return material;
  }


  /// <summary>Add a shader to a gameObject, and return the material for that shader</summary>
  public static Material AddShader(this Renderer renderer, Shader shader, bool atBeginning = true)
  {
    Material[] array = renderer.sharedMaterials;
    Array.Resize(ref array, array.Length + 1);
    Material material = new Material(shader);
    material.SetTexture("_MainTex", array[0].GetTexture("_MainTex"));
    if (atBeginning)
    {
      for (int i = array.Length - 1; i > 1; --i)
        array[i] = array[i - 1];
      array[1] = material;
    }
    else
      array[array.Length - 1] = material;
    renderer.sharedMaterials = array;
    return material;
  }

  /// <summary>Check if a goop position is electrificed</summary>
  public static bool IsPositionElectrified(this DeadlyDeadlyGoopManager goopManager, Vector2 position)
  {
    IntVector2 key = (position / DeadlyDeadlyGoopManager.GOOP_GRID_SIZE).ToIntVector2(VectorConversions.Floor);
    if (goopManager.m_goopedCells.TryGetValue(key, out var value) && value.remainingLifespan > goopManager.goopDefinition.fadePeriod)
      return value.IsElectrified;
    return false;
  }

  /// <summary>Returns a singleton of an empty IEnumerable when the collection being extended is empty</summary>
  public static IEnumerable<T> EmptyIfNull<T>(this IEnumerable<T> enumerable)
  {
    return enumerable ?? Enumerable.Empty<T>();
  }

  internal static  tk2dSpriteCollectionData _GunCollection = null;

  /// <summary>Get a list of barrel offsets for a gun's animation</summary>
  public static List<Vector3> GetBarrelOffsetsForAnimation(this Gun gun, string animationName)
  {
    _GunCollection ??= gun.sprite.collection;

    tk2dSpriteAnimationClip clip = gun.GetComponent<tk2dSpriteAnimator>().GetClipByName(animationName);
    List<Vector3> offsets = new(clip.frames.Length);
    for (int i = 0; i < clip.frames.Length; ++i)
    {
        int attachIndex = _GunCollection.SpriteIDsWithAttachPoints.IndexOf(clip.frames[i].spriteId);
        foreach (tk2dSpriteDefinition.AttachPoint a in _GunCollection.SpriteDefinedAttachPoints[attachIndex].attachPoints)
            if (a.name == "Casing")
                offsets.Add(a.position);
    }

    return offsets;
  }

  /// <summary>Add a component to an existing component's GameObject and return the component</summary>
  public static T AddComponent<T>(this Component component) where T : MonoBehaviour
  {
    return component.gameObject.AddComponent<T>();
  }

  /// <summary>Returns or adds a component to an existing component's GameObject and return the component</summary>
  public static T GetOrAddComponent<T>(this Component component) where T : MonoBehaviour
  {
    return (component.gameObject is not GameObject g) ? null : (g.GetComponent<T>() is not T t) ? g.AddComponent<T>() : t;
  }

  /// <summary>Get the internal name for a string</summary>
  public static string InternalName(this string s)
  {
    return s.Replace("-", "").Replace(".", "").Replace(":", "").Replace("'","").Replace(" ", "_").ToLower(); // keep in parity with SetupItem()
  }

  /// <summary>Get the internal sprite name for each gun (keep in parity with SetupItem())</summary>
  public static string InternalSpriteName(this Gun gun)
  {
    return gun.gunName.InternalName(); // keep in parity with SetupItem()
  }

  /// <summary>Force a gun to render on top of the player (call this in LateUpdate())</summary>
  public static void RenderInFrontOfPlayer(this Gun gun)
  {
    if (gun.CurrentOwner is not PlayerController pc)
      return;
    if (pc.m_currentGunAngle >= 25f && pc.m_currentGunAngle <= 155f)
      return;

    gun.GetSprite().HeightOffGround = 0.075f;
    gun.GetSprite().UpdateZDepth();
  }

  /// <summary>Set an animated projectile to play a singular frame</summary>
  public static void SetFrame(this Projectile projectile, int frame)
  {
      projectile.spriteAnimator.deferNextStartClip = true;
      projectile.spriteAnimator.SetFrame(frame);
      projectile.spriteAnimator.Stop();
  }

  /// <summary>Add strings to the global string database</summary>
  public static void SetupDBStrings(this string key, List<string> values)
  {
    StringDBTable table = ETGMod.Databases.Strings.Core;
    foreach (string v in values)
      table.AddComplex(key, v);
  }

  /// <summary>Convert a list of pickup ids to an evenly-weighted loot table</summary>
  public static GenericLootTable ToLootTable(this List<int> ids)
  {
    GenericLootTable loot = FancyShopBuilder.CreateLootTable();
    foreach (int id in ids)
        loot.AddItemToPool(id);
    return loot;
  }

  /// <summary>Shift all vectors in a list by a different vector</summary>
  public static List<Vector3> ShiftAll(this IEnumerable<Vector3> vecList, Vector3 shift)
  {
    List<Vector3> vecs = new();
    foreach (Vector3 v in vecList)
      vecs.Add(v + shift);
    return vecs;
  }

  private static FieldInfo _AlexandriaShopItemBaseShopField = null;
  /// <summary>Find a custom shop item currently under consideration by player</summary>
  public static CustomShopItemController GetTargetedItemByPlayer(this CustomShopController shop, PlayerController player)
  {
      _AlexandriaShopItemBaseShopField ??= typeof(CustomShopItemController).GetField("m_baseParentShop", BindingFlags.NonPublic | BindingFlags.Instance);
      if (player.m_lastInteractionTarget is not IPlayerInteractable target)
          return null;
      if (target is not CustomShopItemController shopItem)
          return null;
      if (((CustomShopController)_AlexandriaShopItemBaseShopField.GetValue(shopItem)) != shop)
          return null;
      return shopItem;
  }

  /// <summary>Pseudo-homing behavior</summary>
  public static Vector2 LerpDirectAndNaturalVelocity(this Vector2 position, Vector2 target, Vector2 naturalVelocity, float accel, float lerpFactor)
  {
      Vector2 towardsTarget = target - position;
      // Compute our natural velocity from accelerating towards our target
      Vector2 newNaturalVelocity = naturalVelocity + (accel * towardsTarget.normalized);
      // Compute a direct velocity from redirecting all of our momentum towards our target
      Vector2 newDirectVelocity = (naturalVelocity.magnitude + accel) * towardsTarget.normalized;
      // Take a weighted average
      return Lazy.SmoothestLerp(newDirectVelocity, newNaturalVelocity, lerpFactor);
  }

  /// <summary>Get Debris objects within a cone of vision from some reference position, optionally checking at most limit debris</summary>
  private static int _nextDebris = 0;
  public static IEnumerable<DebrisObject> DebrisWithinCone(this Vector2 start, float squareReach, float angle, float spread, int limit = -1, bool allowJunk = false)
  {
      int total = StaticReferenceManager.AllDebris.Count;
      if (total == 0)
        yield break;

      int next  = 0;
      int last  = total;
      if (limit > 0 && limit < total)
      {
        next = _nextDebris % total;
        last = (next + limit) % total;
      }

      float minAngle = angle - spread;
      float maxAngle = angle + spread;
      for (; next != last; ++next)
      {
          if (next == total)
          {
            next = 0;
            if (next == last)
              break;
          }

          DebrisObject debris = StaticReferenceManager.AllDebris[next];
          if (!debris || !debris.isActiveAndEnabled || !debris.HasBeenTriggered)
              continue; // not triggered yet
          if (debris.IsPickupObject || debris.Priority == EphemeralObject.EphemeralPriority.Critical)
            if (!allowJunk || !debris.IsPickupObject || (debris.GetComponent<PickupObject>().PickupObjectId != (int)Items.Junk))
              continue; // don't vacuum up important objects
          Vector2 debrisPos = debris.sprite ? debris.sprite.WorldCenter : debris.gameObject.transform.position.XY();
          Vector2 deltaVec = (debrisPos - start);
          if (deltaVec.sqrMagnitude > squareReach || !deltaVec.ToAngle().IsNearAngle(angle, spread))
              continue; // out of range
          yield return debris;
      }

      _nextDebris = last;
      yield break;
  }

  /// <summary>Get impact VFX from a specific Gun as a VFXPool</summary>
  public static VFXPool EnemyImpactPool(this Items item, int proj = 0)
    => item.AsGun().DefaultModule.projectiles[proj].hitEffects.enemy;
  public static VFXPool HorizontalImpactPool(this Items item, int proj = 0)
    => item.AsGun().DefaultModule.projectiles[proj].hitEffects.tileMapHorizontal;
  public static VFXPool VerticalImpactPool(this Items item, int proj = 0)
    => item.AsGun().DefaultModule.projectiles[proj].hitEffects.tileMapVertical;

  /// <summary>Get impact VFX from a specific Gun as a GameObject</summary>
  public static GameObject EnemyImpactVFX(this Items item, int proj = 0)
    => item.AsGun().DefaultModule.projectiles[proj].hitEffects.enemy.effects[0].effects[0].effect;
  public static GameObject HorizontalImpactVFX(this Items item, int proj = 0)
    => item.AsGun().DefaultModule.projectiles[proj].hitEffects.tileMapHorizontal.effects[0].effects[0].effect;
  public static GameObject VerticalImpactVFX(this Items item, int proj = 0)
    => item.AsGun().DefaultModule.projectiles[proj].hitEffects.tileMapVertical.effects[0].effects[0].effect;
  public static GameObject AirImpactVFX(this Items item, int proj = 0)
    => item.AsGun().DefaultModule.projectiles[proj].hitEffects.overrideMidairDeathVFX;

  /// <summary>Destroy a GameObject if it is non-null</summary>
  public static void SafeDestroy(this GameObject g)
  {
    if (g) UnityEngine.Object.Destroy(g);
  }

  /// <summary>Destroy a Component if it is non-null</summary>
  public static void SafeDestroy<T>(this T c) where T : Component
  {
    if (c) UnityEngine.Object.Destroy(c);
  }

  /// <summary>Destroy all GameObjects in a less</summary>
  public static void SafeDestroyAll(this List<GameObject> objects)
  {
    for (int i = 0; i < objects.Count; ++i)
      objects[i].SafeDestroy();
    objects.Clear();
  }

  /// <summary>Select an item from a weighted list of (index, weight) pairs</summary>
  public static int WeightedRandom(this List<IntVector2> weights)
  {
    int targetWeight = UnityEngine.Random.Range(0, weights.Sum(item => item.y));
    foreach (IntVector2 weight in weights)
      if ((targetWeight -= weight.y) < 0)
        return weight.x;
    return 0;
  }

  /// <summary>Select an item from a weighted list of (index, weight) pairs</summary>
  public static int WeightedRandom(this List<Vector2> weights)
  {
    float targetWeight = UnityEngine.Random.Range(0, weights.Sum(item => item.y));
    foreach (Vector2 weight in weights)
      if ((targetWeight -= weight.y) < 0)
        return (int)weight.x;
    return 0;
  }

  /// <summary>Select an item from a weighted list of (T, weight) pairs</summary>
  public static T WeightedRandom<T>(this List<Tuple<T, int>> weights)
  {
    int targetWeight = UnityEngine.Random.Range(0, weights.Sum(item => item.Second));
    foreach (Tuple<T, int> weight in weights)
      if ((targetWeight -= weight.Second) < 0)
        return weight.First;
    return weights[0].First;
  }

  /// <summary>Get the first element of a list if possible, returning null otherwise</summary>
  public static T SafeFirst<T>(this List<T> c)
  {
    return (c == null || c.Count == 0) ? default(T) : c[0];
  }

  /// <summary>Get the first element of a list if possible, returning null otherwise</summary>
  public static Projectile FirstValidChargeProjectile(this ProjectileModule mod)
  {
    List<ChargeProjectile> c = mod.chargeProjectiles;
    if (c == null)
      return null;
    foreach (ChargeProjectile cp in c)
    {
      if (cp.Projectile is Projectile p)
        return p;
    }
    return null;
  }

  /// <summary>Determine whether a SpeculativeRigidBodsy is inside a wall</summary>
  public static bool InsideWall(this SpeculativeRigidbody body)
  {
    return PhysicsEngine.Instance.OverlapCast(
      rigidbody              : body,
      overlappingCollisions  : null,
      collideWithTiles       : true,
      collideWithRigidbodies : false,
      overrideCollisionMask  : null,
      ignoreCollisionMask    : null,
      collideWithTriggers    : false,
      overridePosition       : null,
      rigidbodyExcluder      : null,
      ignoreList             : null
      );
  }

  /// <summary>Move a SpeculativeRigidBody from start towards target in steps increments, stopping if we hit a wall. Returns true iff we reach our target without a wall collision.</summary>
  public static bool MoveTowardsTargetOrWall(this SpeculativeRigidbody body, Vector2 start, Vector2 target, int steps = 10)
  {
      Vector2 delta        = (target - start);
      Vector2 step         = delta / (float)steps;
      Vector2 lastCheckPos = start;
      tk2dSprite sprite = body.GetComponent<tk2dSprite>();
      for (int i = 0; i < steps; ++i)
      {
          Vector2 checkPos = start + (i * step);
          sprite.PlaceAtPositionByAnchor(checkPos, Anchor.MiddleCenter);
          body.Reinitialize();
          if (body.InsideWall())
          {
              body.gameObject.transform.position = lastCheckPos;
              body.Reinitialize();
              return false;
          }
          lastCheckPos = checkPos;
      }
      return true;
  }

  /// <summary>End a BehaviorSpeculator's stun and reset it to a new, potentially smaller value</summary>
  public static void ResetStun(this BehaviorSpeculator bs, float duration, bool createVFX = true)
  {
      bs.EndStun();
      bs.Stun(duration: duration, createVFX: createVFX);
  }

  /// <summary>Get the player's current damage multiplier</summary>
  public static float DamageMult(this PlayerController p) => p.stats.GetStatValue(StatType.Damage);

  /// <summary>Get the player's current boss damage multiplier</summary>
  public static float BossDamageMult(this PlayerController p) => p.stats.GetStatValue(StatType.DamageToBosses);

  /// <summary>Get the player's current accuracy (spread) multiplier</summary>
  public static float AccuracyMult(this PlayerController p) => p.stats.GetStatValue(StatType.Accuracy);

  /// <summary>Get the player's current projectile speed multiplier</summary>
  public static float ProjSpeedMult(this PlayerController p) => p.stats.GetStatValue(StatType.ProjectileSpeed);

  /// <summary>Get the player's current projectile knockback (force) multiplier</summary>
  public static float KnockbackMult(this PlayerController p) => p.stats.GetStatValue(StatType.KnockbackMultiplier);

  /// <summary>Get the player's current projectile range multiplier</summary>
  public static float RangeMult(this PlayerController p) => p.stats.GetStatValue(StatType.RangeMultiplier);

  /// <summary>Get the player's current gun charge rate multiplier</summary>
  public static float ChargeMult(this PlayerController p) => p.stats.GetStatValue(StatType.ChargeAmountMultiplier);

  /// <summary>Get the player's current gun fire rate multiplier</summary>
  public static float FireRateMult(this PlayerController p) => p.stats.GetStatValue(StatType.RateOfFire);

  /// <summary>Get the player's current gun reload rate multiplier</summary>
  public static float ReloadRateMult(this PlayerController p) => p.stats.GetStatValue(StatType.ReloadSpeed);

  /// <summary>Get the player's current curse level</summary>
  public static float Curse(this PlayerController p) => p.stats.GetStatValue(StatType.Curse);

  /// <summary>Get the player's current coolness level</summary>
  public static float Coolness(this PlayerController p) => p.stats.GetStatValue(StatType.Coolness);

  /// <summary>returns true if sprite a overlaps sprite b in the world</summary>
  public static bool Overlaps(this tk2dBaseSprite a, tk2dBaseSprite b)
  {
      return IntVector2.AABBOverlap(
        posA        : a.sprite.WorldBottomLeft.ToIntVector2(),
        dimensionsA : (a.sprite.WorldTopRight - a.sprite.WorldBottomLeft).ToIntVector2(),
        posB        : b.sprite.WorldBottomLeft.ToIntVector2(),
        dimensionsB : (b.sprite.WorldTopRight - b.sprite.WorldBottomLeft).ToIntVector2()
        );
  }

  /// <summary>
  /// Given a floating point amount (e.g., 45.71), use the fractional component (e.g., .71) as the odds to return the ceiling of the
  /// amount (e.g., 48), returning the floor of the amount (e.g., 47) otherwise
  /// </summary>
  public static int RoundWeighted(this float amount)
  {
      return (UnityEngine.Random.value <= (amount - Math.Truncate(amount))
          ? Mathf.CeilToInt(amount)
          : Mathf.FloorToInt(amount));
  }

  /// <summary>
  /// Perform basic initialization of beam sprites for a projectile, override the beam controller's existing sprites if they exist
  /// </summary>
  public static BasicBeamController SetupBeamSprites(this Projectile projectile, string spriteName, int fps, int impactFps = -1,
    int endFps = -1, int startFps = -1, int chargeFps = -1, int dissipateFps = -1, int muzzleFps = -1, bool loopCharge = true)
  {
      // Fix breakage with GenerateBeamPrefab() expecting a non-null specrigidbody (no longer necessary with FixedGenerateBeamPrefab())
      // projectile.specRigidbody = projectile.gameObject.GetOrAddComponent<SpeculativeRigidbody>();

      // Create the beam itself using our resource map lookup
      //WARN: beam sprites must use the entire width / height of the canvas since bounding boxes are determined using trimmed bounds
      BasicBeamController beamComp = projectile.FixedGenerateBeamPrefab(
          beamAnimationPaths          : ResMap.Get($"{spriteName}_mid"),
          beamFPS                     : fps,
          //Impact
          impactVFXAnimationPaths     : ResMap.Get($"{spriteName}_impact", quietFailure: true),
          beamImpactFPS               : (impactFps > 0) ? impactFps : fps,
          //End
          endVFXAnimationPaths        : ResMap.Get($"{spriteName}_end", quietFailure: true),
          beamEndFPS                  : (endFps > 0) ? endFps : fps,
          //Beginning
          startVFXAnimationPaths      : ResMap.Get($"{spriteName}_start", quietFailure: true),
          beamStartFPS                : (startFps > 0) ? startFps : fps,
          //Charge
          chargeVFXAnimationPaths     : ResMap.Get($"{spriteName}_charge", quietFailure: true),
          beamChargeFPS               : (chargeFps > 0) ? chargeFps : fps,
          loopCharge                  : loopCharge,
          //Muzzle
          muzzleVFXAnimationPaths     : ResMap.Get($"{spriteName}_muzzle", quietFailure: true),
          beamMuzzleFPS               : (muzzleFps > 0) ? muzzleFps : fps,
          //Dissipate
          beamDissipateAnimationPaths : ResMap.Get($"{spriteName}_dissipate", quietFailure: true),
          beamDissipateFPS            : (dissipateFps > 0) ? dissipateFps : fps
          );

      return beamComp;
  }

  /// <summary>
  /// Get attach points for an animation clip
  /// </summary>
  public static tk2dSpriteDefinition.AttachPoint[] AttachPointsForClip(this Gun gun, string clipName, int frame = 0)
  {
      Lazy._GunSpriteCollection ??= gun.sprite.collection; // need to initialize at least once
      tk2dSpriteAnimationClip clip = gun.GetComponent<tk2dSpriteAnimator>().GetClipByName(clipName);
      if (clip == null)
          return null;
      int spriteid = clip.frames[frame].spriteId;
      int attachIndex = Lazy._GunSpriteCollection.SpriteIDsWithAttachPoints.IndexOf(spriteid);
      return Lazy._GunSpriteCollection.SpriteDefinedAttachPoints[attachIndex].attachPoints;
  }

  /// <summary>Instantiate a prefab with the specified position and rotation, optionally anchoring its sprite and clamping it to the pixel grid</summary>
  public static GameObject Instantiate(this GameObject original, Vector3? position = null, Quaternion? rotation = null, Anchor? anchor = null, bool quantize = true)
  {
    Vector3 pos = position ?? Vector3.zero;
    GameObject g = UnityEngine.Object.Instantiate(original: original, position: pos, rotation: rotation ?? Quaternion.identity);
    if (anchor.HasValue && g.GetComponent<tk2dBaseSprite>() is tk2dBaseSprite sprite)
    {
      sprite.PlaceAtPositionByAnchor(pos, anchor.Value);
      if (quantize)
        sprite.transform.position = sprite.transform.position.Quantize(0.0625f);
      if (g.GetComponent<SpeculativeRigidbody>() is SpeculativeRigidbody body)
        body.Reinitialize();
    }
    return g;
  }

  /// <summary>Pick and pause on a frame (random if frame == -1) from a tk2dSpriteAnimator</summary>
  public static void PickFrame(this tk2dSpriteAnimator animator, int frame = -1)
  {
    tk2dSpriteAnimationFrame[] frames = (animator.currentClip ?? animator.DefaultClip).frames;
    // animator.deferNextStartClip = false;
    animator.playAutomatically = false; //NOTE: necessary so pooled CwaffVFX don't always switch back to the first frame when newly-generated
    animator.SetSprite(
      spriteCollection: frames[0].spriteCollection,
      spriteId: frames[(frame >= 0) ? frame : UnityEngine.Random.Range(0, frames.Length)].spriteId);
    animator.Pause(); // stop animating immediately after creation so we can stick with our initial sprite
  }

  /// <summary>Pick and pause on a frame (random if frame == -1) from a gameObject's tk2dSpriteAnimator</summary>
  public static void PickFrame(this GameObject g, int frame = -1) => g.GetComponent<tk2dSpriteAnimator>().PickFrame(frame);

  /// <summary>Pick and pause on a frame (random if frame == -1) from a component's tk2dSpriteAnimator</summary>
  public static void PickFrame(this Component c, int frame = -1) => c.GetComponent<tk2dSpriteAnimator>().PickFrame(frame);

  /// <summary>Pick and pause on a frame (random if frame == -1) from a projectiles's tk2dSpriteAnimator</summary>
  /// <remarks>Potentially the same as the Projectile.SetFrame() extension</remarks>
  public static void PickFrame(this Projectile p, int frame = -1) => p.spriteAnimator.PickFrame(frame);

  /// <summary>Internal struct for managing rate-limited sounds.</summary>
  internal struct SoundRateData
  {
    private GameObject go;
    private string sound;
    private float nextSoundTime;

    private static readonly List<SoundRateData> _SoundTimes = new();

    internal SoundRateData(GameObject gameObject, string soundName, float next)
    {
      this.go = gameObject;
      this.sound = soundName;
      this.nextSoundTime = next;
    }

    internal static bool PlayRateLimited(GameObject g, string sound, float soundRate = 0.0f)
    {
      // clean up old sounds as we go
      int oldLength = _SoundTimes.Count;
      float now = BraveTime.ScaledTimeSinceStartup;
      int numValidSounds = oldLength;
      bool shouldPlay = true;
      for (int i = 0; i < numValidSounds; )
      {
        SoundRateData d = _SoundTimes[i];
        if (!d.go || d.nextSoundTime <= now)
        {
          _SoundTimes[i] = _SoundTimes[--numValidSounds];
          continue;
        }
        if (sound == d.sound)
          shouldPlay = false;
        ++i;
      }
      if (numValidSounds < oldLength)
        _SoundTimes.RemoveRange(numValidSounds, oldLength - numValidSounds);
      if (shouldPlay)
        _SoundTimes.Add(new SoundRateData(g, sound, now + soundRate));
      return shouldPlay;
    }
  }

  /// <summary>Play a sound on a GameObject with an optional maximumum sound rate. Returns true iff the sound was played.</summary>
  public static bool Play(this GameObject g, string sound, float soundRate = 0.0f)
  {
    if (soundRate > 0 && !SoundRateData.PlayRateLimited(g, sound, soundRate))
      return false;
    AkSoundEngine.PostEvent(sound, g);
    return true;
  }

  /// <summary>Play a sound on a GameObject, stopping any instances of the sound on that object.</summary>
  public static bool PlayOnce(this GameObject g, string sound, float soundRate = 0.0f)
  {
    if (soundRate > 0 && !SoundRateData.PlayRateLimited(g, sound, soundRate))
      return false;
    AkSoundEngine.PostEvent(sound+"_stop", g);
    AkSoundEngine.PostEvent(sound, g);
    return true;
  }

  /// <summary>Play a sound on a GameObject, stopping any instances of the sound globally.</summary>
  public static bool PlayUnique(this GameObject g, string sound, float soundRate = 0.0f)
  {
    if (soundRate > 0 && !SoundRateData.PlayRateLimited(g, sound, soundRate))
      return false;
    AkSoundEngine.PostEvent(sound+"_stop_all", g);
    AkSoundEngine.PostEvent(sound, g);
    return true;
  }

  /// <summary>Stops a sound on a GameObject.</summary>
  public static bool Stop(this GameObject g, string sound)
  {
    AkSoundEngine.PostEvent(sound+"_stop", g);
    return true;
  }

  /// <summary>Returns a vector with the smaller component set to 0.</summary>
  public static Vector2 LargerComponent(this Vector2 v)  => (Mathf.Abs(v.x) > Mathf.Abs(v.y)) ? v.WithY(0) : v.WithX(0);
  /// <summary>Returns a vector with the larger component set to 0.</summary>
  public static Vector2 SmallerComponent(this Vector2 v) => (Mathf.Abs(v.x) < Mathf.Abs(v.y)) ? v.WithY(0) : v.WithX(0);

  /// <summary>Get the first matching gun in the Player's inventory</summary>
  public static GunType FindGun<GunType>(this PlayerController p) where GunType : MonoBehaviour
  {
    List<Gun> guns = p.inventory.AllGuns;
    for (int i = guns.Count - 1; i >= 0; --i)
      if (guns[i].gameObject.GetComponent<GunType>() is GunType g)
        return g;
    return null;
  }

  /// <summary>Get the Gun behavior for the first matching gun in the Player's inventory</summary>
  public static Gun FindBaseGun<GunType>(this PlayerController p) where GunType : MonoBehaviour
  {
    List<Gun> guns = p.inventory.AllGuns;
    for (int i = guns.Count - 1; i >= 0; --i)
      if (guns[i].gameObject.GetComponent<GunType>() is GunType g)
        return guns[i];
    return null;
  }

  /// <summary>Set the speed of a projectile and update the cached baseData.speed</summary>
  public static void SetSpeed(this Projectile p, float newSpeed)
  {
    p.baseData.speed = newSpeed;
    p.UpdateSpeed();
  }

  /// <summary>Multiply the speed of a projectile and update the cached baseData.speed</summary>
  public static void MultiplySpeed(this Projectile p, float factor)
  {
    p.baseData.speed *= factor;
    p.UpdateSpeed();
  }

  /// <summary>Accelerates a projectile and update the cached baseData.speed</summary>
  public static void Accelerate(this Projectile p, float accel)
  {
    p.baseData.speed += accel * p.LocalDeltaTime;
    p.UpdateSpeed();
  }

  /// <summary>Apply friction to a projectile and update the cached baseData.speed</summary>
  public static void ApplyFriction(this Projectile p, float friction)
  {
    //WARNING: can't use FastPow here as it isn't accurate enough (e.g., slows down RC Launcher projectiles at higher frame rates)
    // p.baseData.speed *= (float)Lazy.FastPow(friction, p.LocalDeltaTime * C.FPS);
    p.baseData.speed *= Mathf.Pow(friction, p.LocalDeltaTime * C.FPS);
    p.UpdateSpeed();
  }

  /// <summary>Forces all ProjectileModules in a gun to reload with the DefaultModule</summary>
  public static void SynchronizeReloadAcrossAllModules(this Gun gun)
  {  //TODO: compare this to ChargeProjectile's DepleteAmmo() / IncrementModuleFireCountAndMarkReload()
      if (!gun.m_moduleData[gun.DefaultModule].needsReload)
        return;
      foreach (ProjectileModule mod in gun.Volley.projectiles)
          gun.m_moduleData[mod].needsReload = true;
  }

  /// <summary>Forces all ProjectileModules in a gun to share cooldown with the DefaultModule</summary>
  public static void SynchronizeCooldownAcrossAllModules(this Gun gun)
  {
      bool onCooldown = gun.m_moduleData[gun.DefaultModule].onCooldown;
      foreach (ProjectileModule mod in gun.Volley.projectiles)
          gun.m_moduleData[mod].onCooldown = onCooldown;
  }

  /// <summary>Return a position near a position that bobs up and down relative to the scaled time since startup</summary>
  public static Vector2 HoverAt(this Vector2 pos, float amplitude = 1f, float frequency = 6.28f, float offset = 0.0f, float phase = 0.0f)
    => new Vector2(pos.x, pos.y + offset + amplitude * Mathf.Sin(phase + frequency * BraveTime.ScaledTimeSinceStartup));

  /// <summary>Return a position near a position that bobs up and down relative to the scaled time since startup (Vector3 version)</summary>
  public static Vector3 HoverAt(this Vector3 pos, float amplitude = 1f, float frequency = 6.28f, float offset = 0.0f, float phase = 0.0f)
    => pos.XY().HoverAt(amplitude: amplitude, frequency: frequency, offset: offset, phase: phase).ToVector3ZisY();

  //WARNING: only works with our VFX and sprites, can't be used with basegame sprites or results in wonky hitboxes
  /// <summary>Set up a SpeculativeRigidBody for a VFX sprite based on the sprite's dimensions, FlipX status, and Anchor</summary>
  public static SpeculativeRigidbody AutoRigidBody(this GameObject g, CollisionLayer clayer = CollisionLayer.HighObstacle, bool canBePushed = false,
    float height = 1.0f, bool keepExistingColliders = false, IntVector2? bodyDims = null, bool useUntrimmedBounds = false)
  {
    SpeculativeRigidbody body = g.GetOrAddComponent<SpeculativeRigidbody>();
    tk2dBaseSprite sprite     = g.GetComponent<tk2dBaseSprite>();
    var bounds                = useUntrimmedBounds ? sprite.GetUntrimmedBounds() : sprite.GetBounds();
    IntVector2 spriteSize     = (C.PIXELS_PER_TILE * bounds.size.XY()).ToIntVector2();
    IntVector2 spriteOffsets  = (C.PIXELS_PER_TILE * bounds.min.XY()).ToIntVector2();

    int x = spriteOffsets.x;
    int y = spriteOffsets.y;
    int w = spriteSize.x;
    int h = Mathf.CeilToInt(height * spriteSize.y);
    if (bodyDims is IntVector2 overrideDims)
    {
      x = (x + w - overrideDims.x) / 2; // use lower center as anchor
      w = overrideDims.x;
      h = overrideDims.y;
    }

    if (!keepExistingColliders)
      body.PixelColliders = new List<PixelCollider>();
    body.PixelColliders.Add(new(){
      ColliderGenerationMode = PixelCollider.PixelColliderGeneration.Manual,
      ManualOffsetX          = x,
      ManualOffsetY          = y,
      ManualWidth            = w,
      ManualHeight           = h,
      CollisionLayer         = clayer,
      Enabled                = true,
      IsTrigger              = false,
    });
    body.CanBePushed = canBePushed;

    return body;
  }

  /// <summary>Set up a SpeculativeRigidBody with multiple collision layers for a VFX sprite based on the sprite's dimensions, FlipX status, and Anchor</summary>
  public static SpeculativeRigidbody AutoRigidBody(this GameObject g, List<CollisionLayer> clayers, bool canBePushed = false,
    float height = 1.0f, bool keepExistingColliders = false, IntVector2? bodyDims = null, bool useUntrimmedBounds = false)
  {
    bool first = true;
    SpeculativeRigidbody body = null;
    foreach (CollisionLayer clayer in clayers)
    {
      body = g.AutoRigidBody(clayer, canBePushed, height, !first, bodyDims, useUntrimmedBounds);
      first = false;
    }
    return body;
  }

  /// <summary>Get the current charge level of a ProjectileModule. Returns -1 if no charged projectile is currently valid.</summary>
  public static int GetChargeLevel(this Gun gun, ProjectileModule mod = null)
  {
    mod ??= gun.DefaultModule;
    if (mod.chargeProjectiles == null)
      return -1;
    return mod.chargeProjectiles.IndexOf(mod.GetChargeProjectile(gun.m_moduleData[mod].chargeTime));
  }

  /// <summary>Faster version of the MtG API equivalent using our ResMap()</summary>
  public static void QuickUpdateGunAnimations(this Gun gun)
  {
      tk2dSpriteCollectionData collection = ETGMod.Databases.Items.WeaponCollection;

      var clips = new List<tk2dSpriteAnimationClip>();

      gun.idleAnimation = gun.QuickUpdateAnimationAddClipsLater("idle", collection, clipsToAddLater: clips);
      gun.dodgeAnimation = gun.QuickUpdateAnimationAddClipsLater("dodge", collection, clipsToAddLater: clips);
      gun.introAnimation = gun.QuickUpdateAnimationAddClipsLater("intro", collection, true, clipsToAddLater: clips);
      gun.emptyAnimation = gun.QuickUpdateAnimationAddClipsLater("empty", collection, clipsToAddLater: clips);
      gun.shootAnimation = gun.QuickUpdateAnimationAddClipsLater("fire", collection, true, clipsToAddLater: clips);
      gun.reloadAnimation = gun.QuickUpdateAnimationAddClipsLater("reload", collection, true, clipsToAddLater: clips);
      gun.chargeAnimation = gun.QuickUpdateAnimationAddClipsLater("charge", collection, clipsToAddLater: clips);
      gun.outOfAmmoAnimation = gun.QuickUpdateAnimationAddClipsLater("out_of_ammo", collection, clipsToAddLater: clips);
      gun.dischargeAnimation = gun.QuickUpdateAnimationAddClipsLater("discharge", collection, clipsToAddLater: clips);
      gun.finalShootAnimation = gun.QuickUpdateAnimationAddClipsLater("final_fire", collection, true, clipsToAddLater: clips);
      gun.emptyReloadAnimation = gun.QuickUpdateAnimationAddClipsLater("empty_reload", collection, true, clipsToAddLater: clips);
      gun.criticalFireAnimation = gun.QuickUpdateAnimationAddClipsLater("critical_fire", collection, true, clipsToAddLater: clips);
      gun.enemyPreFireAnimation = gun.QuickUpdateAnimationAddClipsLater("enemy_pre_fire", collection, clipsToAddLater: clips);
      gun.alternateShootAnimation = gun.QuickUpdateAnimationAddClipsLater("alternate_shoot", collection, true, clipsToAddLater: clips);
      gun.alternateReloadAnimation = gun.QuickUpdateAnimationAddClipsLater("alternate_reload", collection, true, clipsToAddLater: clips);
      gun.alternateIdleAnimation = gun.QuickUpdateAnimationAddClipsLater("alternate_idle", collection, clipsToAddLater: clips);

      if(clips.Count == 0)
        return;

      // default sprite should be the first frame of the idle animation
      gun.DefaultSpriteID = clips[0].frames[0].spriteId;
      gun.GetSprite().SetSprite(collection, gun.DefaultSpriteID);
  }

  /// <summary>Faster version of the MtG API equivalent using our ResMap()</summary>
  public static string QuickUpdateAnimationAddClipsLater(this Gun gun, string name, tk2dSpriteCollectionData collection, bool returnToIdle = false, List<tk2dSpriteAnimationClip> clipsToAddLater = null)
  {
      string clipName = gun.name + "_" + name;
      if (ResMap.Get(clipName, true) is not List<string> frameNames)
        return null;

      tk2dSpriteAnimationClip clip = new(){
        name     = clipName,
        fps      = 15,
        wrapMode = returnToIdle ? tk2dSpriteAnimationClip.WrapMode.Once : default,
        frames   = collection.CreateAnimationFrames(frameNames),
      };
      gun.spriteAnimator.Library.clips[Lazy._CurrentGunClips++] = clip;
      if(clipsToAddLater != null)
          clipsToAddLater.Add(clip);
      return clipName;
  }

  /// <summary>Convert a list of resource names into a set of animation frames</summary>
  public static tk2dSpriteAnimationFrame[] CreateAnimationFrames(this tk2dSpriteCollectionData collection, List<string> frameNames)
  {
    tk2dSpriteAnimationFrame[] frames = new tk2dSpriteAnimationFrame[frameNames.Count];
    for (int i = 0; i < frames.Length; ++i)
      frames[i] = new(){
        spriteCollection = collection,
        spriteId         = collection.spriteNameLookupDict[frameNames[i]],
      };
    return frames;
  }

  /// <summary>Faster version of the MtG API equivalent using our ResMap()</summary>
  public static string QuickUpdateGunAnimation(this Gun gun, string name, tk2dSpriteCollectionData collection = null, bool returnToIdle = false, int fps = -1, string audio = null)
  {
      collection ??= ETGMod.Databases.Items.WeaponCollection;
      string clipName = QuickUpdateAnimationAddClipsLater(gun, name, collection, returnToIdle);
      if (string.IsNullOrEmpty(clipName))
        return null;

      if (fps >= 0)
        gun.SetAnimationFPS(clipName, fps);
      if (audio != null)
        gun.SetGunAudio(clipName, audio);

      return clipName;
  }

  /// <summary>Fixed version of Alexandria's ConstructOffsetsFromAnchor() to deal with atlas sprites and quantization errors correctly</summary>
  public static void BetterConstructOffsetsFromAnchor(this tk2dSpriteDefinition def, tk2dBaseSprite.Anchor anchor, Vector2? scale = null,
    bool fixesScale = false, bool changesCollider = true)
  {
      Vector2 scaling = scale ?? def.untrimmedBoundsDataExtents.XY();
      if (fixesScale)
          scaling -= def.position0.XY();

      float xOffset = 0;
      if (anchor == tk2dBaseSprite.Anchor.LowerCenter || anchor == tk2dBaseSprite.Anchor.MiddleCenter || anchor == tk2dBaseSprite.Anchor.UpperCenter)
          xOffset = -(0.5f * scaling.x);
      else if (anchor == tk2dBaseSprite.Anchor.LowerRight || anchor == tk2dBaseSprite.Anchor.MiddleRight || anchor == tk2dBaseSprite.Anchor.UpperRight)
          xOffset = -scaling.x;
      float yOffset = 0;
      if (anchor == tk2dBaseSprite.Anchor.MiddleLeft || anchor == tk2dBaseSprite.Anchor.MiddleCenter || anchor == tk2dBaseSprite.Anchor.MiddleLeft)
          yOffset = -(0.5f * scaling.y);
      else if (anchor == tk2dBaseSprite.Anchor.UpperLeft || anchor == tk2dBaseSprite.Anchor.UpperCenter || anchor == tk2dBaseSprite.Anchor.UpperRight)
          yOffset = -scaling.y;
      def.ShiftBy(new Vector3(xOffset.Quantize(0.0625f, VectorConversions.Ceil), yOffset.Quantize(0.0625f, VectorConversions.Ceil), 0f), false);
      if (changesCollider && def.colliderVertices != null && def.colliderVertices.Length > 0)
      {
          float colliderXOffset = 0;
          if (anchor == tk2dBaseSprite.Anchor.LowerLeft || anchor == tk2dBaseSprite.Anchor.MiddleLeft || anchor == tk2dBaseSprite.Anchor.UpperLeft)
              colliderXOffset = (scaling.x / 2f);
          else if (anchor == tk2dBaseSprite.Anchor.LowerRight || anchor == tk2dBaseSprite.Anchor.MiddleRight || anchor == tk2dBaseSprite.Anchor.UpperRight)
              colliderXOffset = -(scaling.x / 2f);
          float colliderYOffset = 0;
          if (anchor == tk2dBaseSprite.Anchor.LowerLeft || anchor == tk2dBaseSprite.Anchor.LowerCenter || anchor == tk2dBaseSprite.Anchor.LowerRight)
              colliderYOffset = (scaling.y / 2f);
          else if (anchor == tk2dBaseSprite.Anchor.UpperLeft || anchor == tk2dBaseSprite.Anchor.UpperCenter || anchor == tk2dBaseSprite.Anchor.UpperRight)
              colliderYOffset = -(scaling.y / 2f);
          def.colliderVertices[0] += new Vector3(colliderXOffset.Quantize(0.0625f, VectorConversions.Ceil), colliderYOffset.Quantize(0.0625f, VectorConversions.Ceil), 0);
      }
  }

  /// <summary>Scale a sprite definition by a factor.</summary>
  public static void ScaleBy(this tk2dSpriteDefinition def, float scale)
  {
    def.position0                  *= scale;
    def.position1                  *= scale;
    def.position2                  *= scale;
    def.position3                  *= scale;
    def.boundsDataCenter           *= scale;
    def.boundsDataExtents          *= scale;
    def.untrimmedBoundsDataCenter  *= scale;
    def.untrimmedBoundsDataExtents *= scale;
  }

  /// <summary>Shift a sprite definition by an offset.</summary>
  public static void ShiftBy(this tk2dSpriteDefinition def, Vector3 offset, bool changesCollider = false)
  {
      def.position0                  += offset;
      def.position1                  += offset;
      def.position2                  += offset;
      def.position3                  += offset;
      def.boundsDataCenter           += offset;
      // def.boundsDataExtents          += offset;
      def.untrimmedBoundsDataCenter  += offset;
      // def.untrimmedBoundsDataExtents += offset;
      if (def.colliderVertices != null && def.colliderVertices.Length > 0 && changesCollider)
          def.colliderVertices[0] += offset;
  }

  /// <summary>Gives a list of vec.y consecutive ints starting from vec.x</summary>
  public static List<int> AsRange(this IntVector2 vec)
  {
    int x = vec.x;
    List<int> ints = new(vec.y);
    for (int i = 0; i < vec.y; ++i)
      ints.Add(x++);
    return ints;
  }

  /// <summary>Disable a projectile's collision with players</summary>
  public static void StopCollidingWithPlayers(this Projectile p)
  {
      p.collidesWithPlayer = false;  // doesn't actually do anything directly, but semantically it's nice to set this
      foreach (PixelCollider pc in p.specRigidbody.PixelColliders) // actually does the heavy lifting
          pc.CollisionLayerIgnoreOverride |= CollisionMask.LayerToMask(CollisionLayer.PlayerHitBox);
  }

  /// <summary>Spawns an enemy in and skips the awakening animation + all other startup behaviors</summary>
  public static void SpawnInInstantly(this AIActor enemy, bool isReinforcement = true)
  {
    enemy.HasDonePlayerEnterCheck = true;
    enemy.IsInReinforcementLayer = isReinforcement;
    enemy.ToggleRenderers(true);
    enemy.OnEngaged(isReinforcement);
    enemy.aiAnimator.EndAnimation();
  }

  /// <summary>Add a holographic shader to a sprite</summary>
  public static void MakeHolographic(this tk2dBaseSprite sprite, bool green = false)
  {
    sprite.usesOverrideMaterial = true;
    sprite.renderer.material.shader = ShaderCache.Acquire("Brave/Internal/HologramShader");
    if (green)
      sprite.renderer.material.SetFloat("_IsGreen", 1f);
  }

  /// <summary>Add a flipped carry offset to a gun</summary>
  public static Gun AddFlippedCarryPixelOffsets(this Gun gun, IntVector2 offset, IntVector2 flippedOffset,
      IntVector2? offsetPilot       = null, IntVector2? flippedOffsetPilot       = null,
      IntVector2? offsetConvict     = null, IntVector2? flippedOffsetConvict     = null,
      IntVector2? offsetRobot       = null, IntVector2? flippedOffsetRobot       = null,
      IntVector2? offsetNinja       = null, IntVector2? flippedOffsetNinja       = null,
      IntVector2? offsetCosmonaut   = null, IntVector2? flippedOffsetCosmonaut   = null,
      IntVector2? offsetSoldier     = null, IntVector2? flippedOffsetSoldier     = null,
      IntVector2? offsetGuide       = null, IntVector2? flippedOffsetGuide       = null,
      IntVector2? offsetCoopCultist = null, IntVector2? flippedOffsetCoopCultist = null,
      IntVector2? offsetBullet      = null, IntVector2? flippedOffsetBullet      = null,
      IntVector2? offsetEevee       = null, IntVector2? flippedOffsetEevee       = null,
      IntVector2? offsetGunslinger  = null, IntVector2? flippedOffsetGunslinger  = null)
  {
    gun.carryPixelOffset = offset;
    FlippedCarryPixelOffset.AddTo(gun: gun, offset: offset, flippedOffset: flippedOffset,
        offsetPilot:       offsetPilot,       flippedOffsetPilot:       flippedOffsetPilot,
        offsetConvict:     offsetConvict,     flippedOffsetConvict:     flippedOffsetConvict,
        offsetRobot:       offsetRobot,       flippedOffsetRobot:       flippedOffsetRobot,
        offsetNinja:       offsetNinja,       flippedOffsetNinja:       flippedOffsetNinja,
        offsetCosmonaut:   offsetCosmonaut,   flippedOffsetCosmonaut:   flippedOffsetCosmonaut,
        offsetSoldier:     offsetSoldier,     flippedOffsetSoldier:     flippedOffsetSoldier,
        offsetGuide:       offsetGuide,       flippedOffsetGuide:       flippedOffsetGuide,
        offsetCoopCultist: offsetCoopCultist, flippedOffsetCoopCultist: flippedOffsetCoopCultist,
        offsetBullet:      offsetBullet,      flippedOffsetBullet:      flippedOffsetBullet,
        offsetEevee:       offsetEevee,       flippedOffsetEevee:       flippedOffsetEevee,
        offsetGunslinger:  offsetGunslinger,  flippedOffsetGunslinger:  flippedOffsetGunslinger
      );
    return gun;
  }

  private static bool _SuppressNextPassivePickupSound = false;
  /// <summary>Patch to make secret items not play the "Play_OBJ_passive_get_01" sound when picked up</summary>
  [HarmonyPatch(typeof(PlayerController), nameof(PlayerController.AcquirePassiveItem))]
  private class PlayerControllerAcquirePassiveItemPatch
  {
      [HarmonyILManipulator]
      private static void PlayerControllerAcquirePassiveItemIL(ILContext il)
      {
          ILCursor cursor = new ILCursor(il);
          if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdstr("Play_OBJ_passive_get_01")))
            return;
          cursor.CallPrivate(typeof(PlayerControllerAcquirePassiveItemPatch), nameof(AdjustPickupSound));
      }

      private static string AdjustPickupSound(string oldSound)
      {
        if (!_SuppressNextPassivePickupSound)
          return oldSound;
        _SuppressNextPassivePickupSound = false;
        return string.Empty;
      }
  }

  private static FakeItem AcquireFakeItem(this PlayerController player, GameObject prefab)
  {
    FakeItem fakePassive = UnityEngine.Object.Instantiate(prefab).GetComponent<FakeItem>();
    EncounterTrackable trackable = fakePassive.GetComponent<EncounterTrackable>();
    if (trackable)
      trackable.DoNotificationOnEncounter = false;
    fakePassive.suppressPickupVFX = true;
    _SuppressNextPassivePickupSound = true;
    fakePassive.Pickup(player);
    return fakePassive;
  }

  /// <summary>Acquire a fake item and put it in a player's inventory (generic version)</summary>
  public static T AcquireFakeItem<T>(this PlayerController player) where T : FakeItem
  {
    return player.AcquireFakeItem(FakeItem.Get<T>().gameObject) as T;
  }

  /// <summary>Acquire a fake item and put it in a player's inventory (id version)</summary>
  public static FakeItem AcquireFakeItem(this PlayerController player, int id)
  {
    return player.AcquireFakeItem(FakeItem.Get(id).gameObject);
  }

  /// <summary>Acquire a passive item and put it in a player's inventory without notification or sound (id version)</summary>
  public static void AcquireSilently(this PlayerController player, int id)
  {
    _SuppressNextPassivePickupSound = true;
    player.AcquirePassiveItemPrefabDirectly(PickupObjectDatabase.GetById(id) as PassiveItem);
  }

  /// <summary>Spawn shrapnel from a projectile</summary>
  public static void SpawnShrapnel(this Projectile p, GameObject shrapnelVFX, int shrapnelCount = 10, float shrapnelMinVelocity = 20f, float shrapnelMaxVelocity = 25f, float shrapnelLifetime = 0.2f)
  {
      tk2dSpriteDefinition def = p.sprite.GetCurrentSpriteDef();
      Vector2 spriteSize       = def.position3 - def.position0;
      CwaffVFX.SpawnBurst(
          prefab           : shrapnelVFX,
          numToSpawn       : shrapnelCount,
          basePosition     : p.transform.position,
          positionVariance : 0.5f * Mathf.Min(spriteSize.x, spriteSize.y),
          minVelocity      : shrapnelMinVelocity,
          velocityVariance : shrapnelMaxVelocity - shrapnelMinVelocity,
          velType          : CwaffVFX.Vel.Away,
          rotType          : CwaffVFX.Rot.Random,
          lifetime         : shrapnelLifetime,
          fadeOutTime      : shrapnelLifetime
        );
  }

  /// <summary>Retrieves a field from within an enumerator</summary>
  private static string _SearchString = null;
  private static bool EnumeratorFieldFinder(FieldInfo f)
  {
    string fname = f.Name;
    if (fname == _SearchString)
      return true;
    if (fname[0] != '<')
      return false;
    int gtPos = fname.IndexOf('>');
    int slen = _SearchString.Length;
    return (gtPos > 0) && (gtPos - 1 == slen) && string.Compare(fname, 1, _SearchString, 0, slen) == 0;
  }

  public static FieldInfo GetEnumeratorField(this Type t, string s)
  {
      _SearchString = s;
      return AccessTools.GetDeclaredFields(t).Find(EnumeratorFieldFinder);
  }

  public static string GetEnumeratorFieldName(this Type t, string s)
  {
      return t.GetEnumeratorField(s).Name;
  }

  /// <summary>Yoinked from November, need to refactor later</summary>
  // public static void EnumeratorSetField(this object obj, string name, object value) => obj.GetType().EnumeratorField(name).SetValue(obj, value);

  /// <summary>Declare a local variable in an ILManipulator</summary>
  public static VariableDefinition DeclareLocal<T>(this ILContext il)
  {
      VariableDefinition v = new VariableDefinition(il.Import(typeof(T)));
      il.Body.Variables.Add(v);
      return v;
  }

  /// <summary>Add an animation event to the tk2dSpriteAnimator of a GameObject</summary>
  public static void AddAnimationEvent(this GameObject g, Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip, int> action, int frame, string sound)
  {
      if (g.GetComponent<tk2dSpriteAnimator>() is not tk2dSpriteAnimator anim)
      {
        Lazy.DebugWarn("Trying to play animation event on nonexistent animator");
        return;
      }
      if (action != null)
        anim.AnimationEventTriggered += action;
      tk2dSpriteAnimationFrame f = anim.DefaultClip.frames[frame];
        f.triggerEvent = true;
        f.eventAudio   = sound;
  }

  /// <summary>Add a sound effect to a frame of animation</summary>
  public static void AddSound(this tk2dSpriteAnimationFrame f, string sound)
  {
      f.triggerEvent = true;
      f.eventAudio   = sound;
  }

  /// <summary>Increases a player's curse</summary>
  public static void IncreaseCurse(this PlayerController player, float curse = 1f, bool updateStats = true)
  {
    player.ownerlessStatModifiers.Add(StatType.Curse.Add(curse));
    if (updateStats)
      player.stats.RecalculateStats(player);
  }

  /// <summary>Get the original idle animation name for a gun</summary>
  public static string GetOriginalIdleAnimationName(this Gun gun)
  {
    return $"{gun.InternalSpriteName()}_idle";
  }

  /// <summary>Get a Projectile's original direction for PostProcessProjectile purposes (NOTE: i think this ONLY works for rotating projectiles)</summary>
  public static float OriginalDirection(this Projectile p)
  {
    return p.transform.right.XY().ToAngle();
  }

  private static CwaffPooler<tk2dBaseSprite> _DupeVFXPool = null;
  private static tk2dBaseSprite CreateDupe() => Lazy.SpriteObject(VFX.Collection, 0);
  private static void ReturnDupe(tk2dBaseSprite dupe) => dupe.renderer.enabled = false;
  private static void ResetDupe(tk2dBaseSprite dupe) => dupe.renderer.enabled = true;

  /// <summary>Creates a GameObject with a sprite in the exact same location as an original sprite.</summary>
  public static tk2dBaseSprite DuplicateInWorld(this tk2dBaseSprite osprite, Texture2D optionalPalette = null, bool copyShader = false, bool purelyVisual = false)
  {
    // NOTE: if we have a purelyVisual sprite object duplicate, we can pool it!
    if (purelyVisual && _DupeVFXPool == null)
      _DupeVFXPool = CwaffPooler<tk2dBaseSprite>.Create(createFunc: CreateDupe, returnFunc: ReturnDupe, resetFunc: ResetDupe);

    tk2dBaseSprite sprite = null;
    if (purelyVisual)
    {
      sprite = _DupeVFXPool.Rent();
      sprite.SetSprite(osprite.collection, osprite.spriteId);
    }
    else
      sprite = Lazy.SpriteObject(osprite.collection, osprite.spriteId);
    if (copyShader)
    {
      sprite.renderer.material.shader = osprite.renderer.material.shader;
      sprite.renderer.material.CopyPropertiesFromMaterial(osprite.renderer.material);
    }
    sprite.FlipX = osprite.FlipX;
    sprite.FlipY = osprite.FlipY;
    sprite.transform.localScale = osprite.transform.localScale;
    sprite.transform.rotation = osprite.transform.rotation;
    sprite.PlaceAtRotatedPositionByAnchor(osprite.WorldCenter, Anchor.MiddleCenter);
    sprite.HeightOffGround        = osprite.HeightOffGround;
    sprite.depthUsesTrimmedBounds = osprite.depthUsesTrimmedBounds;
    sprite.SortingOrder           = osprite.SortingOrder;
    sprite.renderLayer            = osprite.renderLayer;
    sprite.CachedPerpState        = osprite.CachedPerpState;
    sprite.UpdateZDepth();
    if (optionalPalette != null)
    {
      Material mat = sprite.renderer.material;
      sprite.usesOverrideMaterial = true;
      if (!mat.HasProperty("_PaletteTex"))
        mat.shader = osprite.renderer.material.shader;
      if (mat.HasProperty("_UsePalette"))
        mat.SetFloat("_UsePalette", 1f);
      mat.SetTexture("_PaletteTex", optionalPalette);
    }
    return sprite;
  }

  /// <summary>Returns a duplicated, purely visual sprite to the _DupeVFXPool for reuse</summary>
  public static void ReturnDupedSprite(this tk2dBaseSprite sprite)
  {
    _DupeVFXPool.Return(sprite);
  }

  /// <summary>Creates a GameObject with a sprite in the exact same location as the enemy.</summary>
  public static tk2dBaseSprite DuplicateInWorld(this AIActor actor, bool copyShader = false, bool purelyVisual = false)
  {
    return actor.sprite.DuplicateInWorld(optionalPalette: actor.optionalPalette, copyShader: copyShader, purelyVisual: purelyVisual);
  }

  /// <summary>Creates a GameObject with a sprite in the exact same location as an original sprite, as a point mesh.</summary>
  public static tk2dMeshSprite DuplicateInWorldAsMesh(this tk2dBaseSprite osprite, bool pointMesh = true, Texture2D optionalPalette = null)
  {
    tk2dMeshSprite sprite = Lazy.CreateMeshSpriteObject(osprite, osprite.WorldCenter, pointMesh: pointMesh, optionalPalette: optionalPalette);
    sprite.PlaceAtPositionByAnchor(osprite.WorldCenter, Anchor.MiddleCenter);
    sprite.HeightOffGround        = osprite.HeightOffGround;
    sprite.depthUsesTrimmedBounds = osprite.depthUsesTrimmedBounds;
    sprite.SortingOrder           = osprite.SortingOrder;
    sprite.renderLayer            = osprite.renderLayer;
    sprite.UpdateZDepth();
    return sprite;
  }

  /// <summary>Creates a GameObject with a sprite in the exact same location as the enemy, as a point mesh.</summary>
  public static tk2dMeshSprite DuplicateInWorldAsMesh(this AIActor actor, bool pointMesh = true)
  {
    return actor.sprite.DuplicateInWorldAsMesh(pointMesh: pointMesh, optionalPalette: actor.optionalPalette);
  }

  /// <summary>Sets an optional palette on a sprite</summary>
  public static void SetOptionalPalette(this tk2dSprite sprite, Texture2D optionalPalette)
  {
    Material mat = sprite.renderer.material;
    sprite.usesOverrideMaterial = true;
    // if (!mat.HasProperty("_PaletteTex"))
    // {
    //   mat.shader = osprite.renderer.material.shader;
    // }
    mat.SetFloat("_UsePalette", 1f);
    mat.SetTexture("_PaletteTex", optionalPalette);
  }

  /// <summary>Returns the distance from a projectile to its owner. Returns -1f if the projectile has no owner.</summary>
  public static float DistanceToOwner(this Projectile p)
  {
    if (p.Owner)
      return (p.Owner.CenterPosition - p.SafeCenter).magnitude;
    return -1f;
  }

  /// <summary>Returns the angle from a projectile's owner to the projectile. Returns -1f if the projectile has no owner.</summary>
  public static float AngleFromOwner(this Projectile p)
  {
    if (p.Owner)
      return (p.SafeCenter - p.Owner.CenterPosition).ToAngle();
    return -1f;
  }

  /// <summary>Get an idle animation for a player spaced every 60 degrees</summary>
  public static string GetEvenlySpacedIdleAnimation(this PlayerController pc, float a)
  {
      string s;
      float absa = Mathf.Abs(a);
      if (absa < 60f || absa > 120f)
        s = (a > 0) ? "idle_bw" : "idle";
      else
        s = (a > 0) ? "idle_backward" : "idle_forward";
      if (pc.UseArmorlessAnim)
        s += "_armorless";
      return s;
  }

  /// <summary>Push a rigidbody out of walls, preventing movement outside the current room</summary>
  public static void CorrectForWalls(this SpeculativeRigidbody body, bool andRigidBodies = false)
  {
    if (!PhysicsEngine.Instance.OverlapCast(body, null, true, andRigidBodies, null, null, false, null, null))
      return;
    DungeonData dd = GameManager.Instance.Dungeon.data;
    Vector2 vector = body.transform.position.XY();
    IntVector2[] cardinalsAndOrdinals = IntVector2.CardinalsAndOrdinals;
    for (int pixels = 1; pixels <= 200; ++pixels)
      for (int i = 0; i < cardinalsAndOrdinals.Length; ++i)
      {
        Vector2 newPos = vector + PhysicsEngine.PixelToUnit(cardinalsAndOrdinals[i] * pixels);
        if (!dd.CheckInBoundsAndValid(newPos.ToIntVector2(VectorConversions.Floor)))
          continue;
        body.transform.position = newPos;
        body.Reinitialize();
        if (!PhysicsEngine.Instance.OverlapCast(body, null, true, andRigidBodies, null, null, false, null, null))
          return;
      }
    Debug.LogError("FREEZE AVERTED!  TELL CAPTAIN PRETZEL!  (you're welcome) 147");
  }

  /// <summary>Push a rigidbody out of a wall towards a specific direction, returning the number of pixels that were moved</summary>
  public static int PullOutOfWall(this SpeculativeRigidbody body, IntVector2 pushDirection, bool forceAtLeastOne = false)
  {
    if (!forceAtLeastOne && !PhysicsEngine.Instance.OverlapCast(body, null, true, false, null, null, false, null, null))
      return 0;
    Vector2 vector = body.transform.position.XY();
    for (int pixels = 1; pixels <= 200; ++pixels)
    {
      body.transform.position = vector + PhysicsEngine.PixelToUnit(pushDirection * pixels);
      body.Reinitialize();
      if (!PhysicsEngine.Instance.OverlapCast(body, null, true, false, null, null, false, null, null))
        return pixels;
    }
    Debug.LogError("FREEZE AVERTED!  TELL CAPTAIN PRETZEL!  (you're welcome) 147");
    return -1;
  }

  /// <summary>Push a rigidbody into a wall in a specific direction, backs it out once pixel, and returns the number of pixels we moved</summary>
  public static int PushAgainstWalls(this SpeculativeRigidbody body, IntVector2 pushDirection)
  {
    if (PhysicsEngine.Instance.OverlapCast(body, null, true, false, null, null, false, null, null))
      return 0;
    Vector2 vector = body.transform.position.XY();
    for (int pixels = 1; pixels <= 64; ++pixels)
    {
      body.transform.position = vector + PhysicsEngine.PixelToUnit(pushDirection * pixels);
      body.Reinitialize();
      if (PhysicsEngine.Instance.OverlapCast(body, null, true, false, null, null, false, null, null))
      {
        --pixels;
        body.transform.position = vector + PhysicsEngine.PixelToUnit(pushDirection * pixels);
        body.Reinitialize();
        return pixels;
      }
    }
    Debug.LogError("FREEZE AVERTED!  TELL CAPTAIN PRETZEL!  (you're welcome) 148");
    return -1;
  }

  /// <summary>Check if a rigidbody is against a wall in a specific direction</summary>
  public static bool IsAgainstWall(this SpeculativeRigidbody body, IntVector2 pushDirection, int pixels = 1)
  {
    if (PhysicsEngine.Instance.OverlapCast(body, null, true, false, null, null, false, null, null))
      return true;
    Vector2 oldPos = body.transform.position.XY();
    body.transform.position = oldPos + PhysicsEngine.PixelToUnit(pushDirection * pixels);
    body.Reinitialize();
    bool result = PhysicsEngine.Instance.OverlapCast(body, null, true, false, null, null, false, null, null);
    body.transform.position = oldPos;
    body.Reinitialize();
    return result;
  }

  /// <summary>Gets the gun corresponding to an item from the pickup database</summary>
  public static Gun AsGun(this Items item) => ItemHelper.Get(item) as Gun;
  /// <summary>Gets the active item corresponding to an item from the pickup database</summary>
  public static PlayerItem AsActive(this Items item) => ItemHelper.Get(item) as PlayerItem;
  /// <summary>Gets the passive item corresponding to an item from the pickup database</summary>
  public static PassiveItem AsPassive(this Items item) => ItemHelper.Get(item) as PassiveItem;

  /// <summary>Adds a targeting reticle to the gun</summary>
  public static Gun AddReticle<T>(this Gun gun, GameObject reticleVFX, float reticleAlpha = 1f, float fadeInTime = 0f, float fadeOutTime = 0f, bool smoothLerp = false,
    float minDistance = -1f, float maxDistance = -1f, float controllerScale = 1f, float rotateSpeed = 0f, CwaffReticle.Visibility visibility = CwaffReticle.Visibility.DEFAULT,
    bool aimFromPlayerCenter = false, bool background = false) where T : CwaffReticle
  {
    T reticle                   = gun.gameObject.AddComponent<T>();
    reticle.reticleVFX          = reticleVFX;
    reticle.reticleAlpha        = reticleAlpha;
    reticle.fadeInTime          = fadeInTime;
    reticle.fadeOutTime         = fadeOutTime;
    reticle.smoothLerp          = smoothLerp;
    reticle.aimFromPlayerCenter = aimFromPlayerCenter;
    reticle.minDistance         = minDistance;
    reticle.maxDistance         = maxDistance;
    reticle.controllerScale     = controllerScale;
    reticle.rotateSpeed         = rotateSpeed;
    reticle.visibility          = visibility;
    // reticle.targetObjFunc       = targetObjFunc; //NOTE: can't meaningfully be set / serialized in initialization
    // reticle.targetPosFunc       = targetPosFunc; //NOTE: can't meaningfully be set / serialized in initialization
    reticle.background          = background;
    return gun;
  }

  /// <summary>Check if a rigid body is the Oubilette entrance disguised as a wall, because it causes a lot of problems</summary>
  public static bool IsActuallyOubiletteEntranceRoom(this SpeculativeRigidbody body)
  {
    //NOTE: checking the name against "secret exit collider" is how vanilla gungeon blocks projectiles from the Oubilette entrance...rip
    return body.name.StartsWith("secret exit collider");
  }

  private static List<AIActor> _RefEnemies = new();
  private static readonly ReadOnlyCollection<AIActor> _ReadOnlyEnemies = new(_RefEnemies);
  /// <summary>Get all active enemies in a room, returning an empty list instead of null when the target is invalid</summary>
  public static ReadOnlyCollection<AIActor> SafeGetEnemiesInRoom(this RoomHandler room)
  {
    _RefEnemies.Clear();
    if (room != null)
      room.GetActiveEnemies(RoomHandler.ActiveEnemyType.All, ref _RefEnemies);
    return _ReadOnlyEnemies;
  }

  /// <summary>Adds an item to a list if it doesn't already contain it</summary>
  public static void AddUnique<T>(this List<T> list, T item)
  {
    if (!list.Contains(item))
      list.Add(item);
  }

  /// <summary>Returns whether a projectile is on a collision path with an enemy, optionally including walls, pixel perfect collision, and outsetting our hitbox</summary>
  public static bool WouldCollideWithEnemy(this Projectile projectile, float angle, bool accountForWalls = true, bool pixelPerfect = false, int outset = 0)
  {
      Vector2 ppos = projectile.transform.position.XY();
      IntVector2 pixelDelta = accountForWalls
        ? PhysicsEngine.UnitToPixel(ppos.ToNearestWall(out Vector2 normal, angle, minDistance: 1) - ppos)
        : PhysicsEngine.UnitToPixel(angle.ToVector(20f));
      PixelCollider projectileCollider = projectile.specRigidbody.PrimaryPixelCollider;
      foreach (AIActor enemy in ppos.GetAllNearbyEnemies(ignoreWalls: !accountForWalls))
      {
          if (!enemy.IsHostile(canBeNeutral: true) || !enemy.specRigidbody)
              continue;
          PixelCollider collider = enemy.specRigidbody.HitboxPixelCollider;
          if (accountForWalls && !ppos.HasLineOfSight(collider.UnitCenter))
              continue; // avoid more expensive linear cast if possible
          if (projectileCollider.FastLinearCast(collider, pixelDelta, pixelPerfect: pixelPerfect, outset: outset))
            return true;
      }
      return false;
  }

  /// <summary>Returns whether a projectile is on a collision path with a player, optionally including walls, pixel perfect collision, and outsetting our hitbox</summary>
  public static bool WouldCollideWithPlayer(this Projectile projectile, float angle, bool accountForWalls = true, bool pixelPerfect = false, int outset = 0)
  {
      Vector2 ppos = projectile.transform.position.XY();
      IntVector2 pixelDelta = accountForWalls
        ? PhysicsEngine.UnitToPixel(ppos.ToNearestWall(out Vector2 normal, angle, minDistance: 1) - ppos)
        : PhysicsEngine.UnitToPixel(angle.ToVector(20f));
      PixelCollider projectileCollider = projectile.specRigidbody.PrimaryPixelCollider;
      foreach (PlayerController player in GameManager.Instance.AllPlayers)
      {
          if (!player || player.IsGhost)
            continue;
          PixelCollider collider = player.specRigidbody.HitboxPixelCollider;
          if (accountForWalls && !ppos.HasLineOfSight(collider.UnitCenter))
              continue; // avoid more expensive linear cast if possible
          if (projectileCollider.FastLinearCast(collider, pixelDelta, pixelPerfect: pixelPerfect, outset: outset))
            return true;
      }
      return false;
  }

  private static readonly List<PixelCollider.StepData> _Steps = new();
  /// <summary>Fast version of LinearCast that doesn't allocate a LinearCastResult, with optional imprecise collision and hitbox outset collision</summary>
  public static bool FastLinearCast(this PixelCollider myCollider, PixelCollider otherCollider, IntVector2 pixelsToMove, bool pixelPerfect = false, int outset = 0)
  {
      PhysicsEngine.PixelMovementGenerator(pixelsToMove, _Steps);
      return myCollider.FastLinearCast(otherCollider, pixelsToMove, _Steps, pixelPerfect, outset);
  }

  /// <summary>Fast version of LinearCast that doesn't allocate a LinearCastResult, with optional imprecise collision and hitbox outset collision</summary>
  public static bool FastLinearCast(this PixelCollider myCollider, PixelCollider otherCollider, IntVector2 pixelsToMove, List<PixelCollider.StepData> stepList, bool pixelPerfect = false, int outset = 0)
  {
      if (!myCollider.Enabled)
          return false;
      if (otherCollider.DirectionIgnorer != null && otherCollider.DirectionIgnorer(pixelsToMove))
          return false;

      IntVector2 myPos  = myCollider.m_position;
      IntVector2 myDims = myCollider.m_dimensions;
      if (outset > 0) // outset our hitbox dimensions a bit
      {
        myPos  -= new IntVector2(outset, outset);
        myDims += new IntVector2(2 * outset, 2 * outset);
      }

      IntVector2 totalDelta = IntVector2.Zero;
      IntVector2 posDelta   = otherCollider.m_position - myPos;
      for (int i = 0; i < stepList.Count; i++)
      {
          IntVector2 deltaPos = stepList[i].deltaPos;
          IntVector2 stepPos = myPos + totalDelta + deltaPos;
          if (!IntVector2.AABBOverlap(stepPos, myDims, otherCollider.Position, otherCollider.Dimensions))
          {
            totalDelta += deltaPos;
            continue;
          }
          if (!pixelPerfect)
            return true; // only care about overlapping rectangles

          IntVector2 minPos = IntVector2.Max(IntVector2.Zero, otherCollider.Position - stepPos);
          IntVector2 maxPos = IntVector2.Min(myDims - IntVector2.One, otherCollider.UpperRight - stepPos);
          for (int j = minPos.x; j <= maxPos.x; j++)
          {
              for (int k = minPos.y; k <= maxPos.y; k++)
              {
                  if (!myCollider.m_bestPixels[j, k])
                      continue;
                  IntVector2 pos = new IntVector2(j, k) - posDelta + totalDelta + deltaPos;
                  if (pos.x >= 0 && pos.x < otherCollider.Dimensions.x && pos.y >= 0 && pos.y < otherCollider.Dimensions.y && otherCollider[pos])
                    return true;
              }
          }
          totalDelta += deltaPos;
      }
      return false;
  }

  /// <summary>Determine if a projectile was fired for free</summary>
  public static bool FiredForFree(this Projectile p)
  {
    return p.gameObject.GetComponent<CwaffProjectile>() is CwaffProjectile c && c.firedForFree;
  }

  /// <summary>Check whether our secondary reload button was pressed</summary>
  public static bool SecondaryReloadPressed(this PlayerController player)
  {
    if (CwaffConfig._SecondaryReload == CwaffConfig.SecondaryReloadKey.None)
      return false;
    if (BraveInput.GetInstanceForPlayer(player.PlayerIDX).ActiveActions.Device is not InControl.InputDevice device)
      return false;
    if (CwaffConfig._SecondaryReload == CwaffConfig.SecondaryReloadKey.Left)
      return device.LeftStickButton.WasPressed;
    if (CwaffConfig._SecondaryReload == CwaffConfig.SecondaryReloadKey.Right)
      return device.RightStickButton.WasPressed;
    return false;
  }

  private static float _LastCameraCacheTime;
  private static Vector2 _CachedCameraMin;
  private static Vector2 _CachedCameraMax;

  /// <summary>Detect if a point is on screen</summary>
  public static bool OnScreen(this Vector2 pos)
  {
      // Conservatively compute the camera coordinates at most once per frame
      if (_LastCameraCacheTime != BraveTime.ScaledTimeSinceStartup)
      {
          _CachedCameraMin     = BraveUtility.ViewportToWorldpoint(Vector2.zero, ViewportType.Gameplay);
          _CachedCameraMax     = BraveUtility.ViewportToWorldpoint(Vector2.one, ViewportType.Gameplay);
          _LastCameraCacheTime = BraveTime.ScaledTimeSinceStartup;
      }
      if (pos.x < _CachedCameraMin.x || pos.x > _CachedCameraMax.x || pos.y < _CachedCameraMin.y || pos.y > _CachedCameraMax.y)
          return false;
      return true;
  }

  /// <summary>Detect if a point is on screen with a buffer</summary>
  public static bool OnScreen(this Vector2 pos, float leeway)
  {
      // Conservatively compute the camera coordinates at most once per frame
      if (_LastCameraCacheTime != BraveTime.ScaledTimeSinceStartup)
      {
          _CachedCameraMin     = BraveUtility.ViewportToWorldpoint(Vector2.zero, ViewportType.Gameplay);
          _CachedCameraMax     = BraveUtility.ViewportToWorldpoint(Vector2.one, ViewportType.Gameplay);
          _LastCameraCacheTime = BraveTime.ScaledTimeSinceStartup;
      }
      if (pos.x < _CachedCameraMin.x - leeway || pos.x > _CachedCameraMax.x + leeway || pos.y < _CachedCameraMin.y - leeway || pos.y > _CachedCameraMax.y + leeway)
          return false;
      return true;
  }

  /// <summary>Detect if a point is on screen, Vector3 version</summary>
  public static bool OnScreen(this Vector3 pos) => pos.XY().OnScreen();

  /// <summary>Detect if a point is on screen with a buffer, Vector3 version</summary>
  public static bool OnScreen(this Vector3 pos, float leeway) => pos.XY().OnScreen(leeway);

  /// <summary>Helper for flashing VFX briefly above the player's head</summary>
  public static void FlashVFXAbovePlayer(this PlayerController player, GameObject vfx, string sound = null, float time = 1.0f, bool glowAndFade = false, float glowAmount = 5f)
  {
      GameObject v = SpawnManager.SpawnVFX(vfx, player.sprite.WorldTopCenter + new Vector2(0f, 0.5f), Quaternion.identity);
      v.SetLayerRecursively(LayerMask.NameToLayer("Unoccluded"));
      v.transform.parent = player.transform;
      if (glowAndFade)
        v.AddComponent<GlowAndFadeOut>().Setup(
          fadeInTime: 0.15f, glowInTime: 0.20f, holdTime: time, glowOutTime: 0.20f, fadeOutTime: 0.15f, maxEmit: glowAmount, destroy: true);
      else
        v.ExpireIn(time);
      if (sound != null)
        player.gameObject.Play(sound);
  }

  /// <summary>Creates a stationary path for a pathmover object</summary>
  public static void CreateDummyPath(this PathMover pathMover)
  {
      Vector2 pos = pathMover.gameObject.transform.position;
      RoomHandler room = pos.GetAbsoluteRoom();
      IntVector2 posInRoom = (pos - room.area.basePosition.ToVector2()).ToIntVector2();
      SerializedPath serializedPath = new SerializedPath(posInRoom);
      serializedPath.AddPosition(posInRoom);
      serializedPath.wrapMode = SerializedPath.SerializedPathWrapMode.PingPong;
      SerializedPathNode pathNode;
      pathNode = serializedPath.nodes[0];
          pathNode.placement = SerializedPathNode.SerializedNodePlacement.Center;
          serializedPath.nodes[0] = pathNode;
      pathNode = serializedPath.nodes[1];
          pathNode.placement = SerializedPathNode.SerializedNodePlacement.Center;
          serializedPath.nodes[1] = pathNode;
      pathMover.RoomHandler = room;
      pathMover.Path = serializedPath;
      pathMover.PathStartNode = 0;
  }

  // Make a sprite arc smoothly from its current position to a target position
  // minScale == minimum scale our pickup can shrink down to
  // vanishPercent == percent of the way through the wrap animation the pickup should vanish
  public static void ArcTowards(this tk2dBaseSprite sprite, float animLength, tk2dBaseSprite targetSprite, bool useBottom = false, float minScale = 0.4f, float vanishPercent = 0.5f)
  {
      sprite.StartCoroutine(ArcTowards_CR(sprite: sprite, animLength: animLength, targetSprite: targetSprite, useBottom: useBottom,
        minScale: minScale, vanishPercent: vanishPercent));

      static IEnumerator ArcTowards_CR(tk2dBaseSprite sprite, float animLength, tk2dBaseSprite targetSprite, bool useBottom, float minScale, float vanishPercent)
      {
          // Suck the pickup into the present and wait for the animation to play out
          Vector2 startPosition = sprite.WorldCenter;
          float loopLength      = animLength * vanishPercent;
          for (float elapsed = 0f; elapsed < loopLength; elapsed += BraveTime.DeltaTime)
          {
              if (!sprite)
                  break;

              float percentDone                = Mathf.Clamp01(elapsed / loopLength);
              float cubicLerp                  = Ease.OutCubic(percentDone);
              Vector2 extraOffset              = new Vector2(0f, 2f * Mathf.Sin(Mathf.PI * cubicLerp));
              Vector2 curPosition              = extraOffset + Vector2.Lerp(startPosition, useBottom ? targetSprite.WorldBottomCenter : targetSprite.WorldCenter, cubicLerp);
              float scale                      = 1f - ((1f - minScale) * cubicLerp);
              sprite.transform.localScale = new Vector3(scale, scale, 1f);
              sprite.PlaceAtScaledPositionByAnchor(curPosition, Anchor.MiddleCenter);
              sprite.renderer.SetAlpha(1f - loopLength);
              yield return null;
          }
          UnityEngine.Object.Destroy(sprite.gameObject);
          yield break;
      }
  }

  /// <summary>Adds projectile modules to a gun when a synergy is active</summary>
  public static void AddSynergyModules(this Gun gun, Synergy s, params ProjectileModule[] modules)
  {
      gun.gameObject.AddComponent<VolleyModificationSynergyProcessor>().synergies =
        [new(){RequiredSynergy = s.Synergy(), AddsModules = true, ModulesToAdd = modules}];
  }

  /// <summary>Adds a final projectile to a gun when a synergy is active</summary>
  public static void AddSynergyFinalProjectile(this Gun gun, Synergy s, Projectile newFinal, string clipName, int num = 1)
  {
      gun.gameObject.AddComponent<VolleyModificationSynergyProcessor>().synergies =
        [new(){RequiredSynergy = s.Synergy(), SetsNumberFinalProjectiles = true, AddsNewFinalProjectile = true,
          NewFinalProjectile = newFinal, NewFinalProjectileAmmoType = Lazy.SetupCustomAmmoClip(clipName),
          NumberFinalProjectiles = num}];
  }

  /// <summary>Get a gun's display name without Gunderfury level or GungeonCraft mastery modifiers</summary>
  public static string GetUnmodifiedDisplayName(this Gun gun)
  {
    if (gun.encounterTrackable is not EncounterTrackable et)
      return string.Empty;
    if (et.m_journalData is not JournalEntry je)
      return string.Empty;
    return je.GetPrimaryDisplayName();
  }

  private static Dictionary<string, string> _EnemyNames = new();
  /// <summary>Get an enemy's Ammonomicon display name from their guid</summary>
  public static string AmmonomiconName(this string guid)
  {
    if (_EnemyNames.TryGetValue(guid, out string name))
      return name;
    if (EnemyDatabase.GetOrLoadByGuid(guid) is not AIActor enemy)
      return _EnemyNames[guid] = string.Empty;
    if (enemy.encounterTrackable is not EncounterTrackable trackable)
      return _EnemyNames[guid] = enemy.ActorName ?? string.Empty;
    if (trackable.journalData is not JournalEntry entry)
      return _EnemyNames[guid] = enemy.ActorName ?? string.Empty;
    if (string.IsNullOrEmpty(entry.PrimaryDisplayName))
      return _EnemyNames[guid] = enemy.ActorName ?? string.Empty;
    if (entry.PrimaryDisplayName[0] != '#')
      return _EnemyNames[guid] = entry.PrimaryDisplayName;
    return _EnemyNames[guid] = StringTableManager.GetEnemiesString(entry.PrimaryDisplayName);
  }

  /// <summary>Get an enemy's Ammonomicon display name from their gameObject</summary>
  public static string AmmonomiconName(this AIActor enemy) => enemy.EnemyGuid.AmmonomiconName();

  /// <summary>Apply a shader to an enemy using a specific shader function</summary>
  public static void ApplyShader(this AIActor enemy, Action<tk2dBaseSprite> shaderFunc, bool includeHands = true, bool includeGun = false, bool includeShadow = false)
  {
    shaderFunc(enemy.sprite);
    if (includeGun && enemy.CurrentGun is Gun gun)
      shaderFunc(gun.sprite);
    if (includeHands)
      for (int i = 0; i < enemy.transform.childCount; ++i)
        if (enemy.transform.GetChild(i).GetComponent<tk2dSprite>() is tk2dSprite sprite)
        {
          if (includeShadow || sprite.gameObject != enemy.ShadowObject)
            shaderFunc(sprite);
        }
    if (enemy.optionalPalette != null)
    {
        Material mat = enemy.sprite.renderer.material;
        if (mat.HasProperty("_UsePalette"))
          mat.SetFloat("_UsePalette", 1f);
        if (mat.HasProperty("_PaletteTex"))
          mat.SetTexture("_PaletteTex", enemy.optionalPalette);
    }
  }

  /// <summary>Get the current goop data for a position in the world.</summary>
  public static GoopPositionData GoopData(this Vector2 pos)
  {
    IntVector2 key = (pos / DeadlyDeadlyGoopManager.GOOP_GRID_SIZE).ToIntVector2(VectorConversions.Floor);
    if (!DeadlyDeadlyGoopManager.allGoopPositionMap.TryGetValue(key, out DeadlyDeadlyGoopManager goopManager))
      return null;
    if (!goopManager.m_goopedCells.TryGetValue(key, out GoopPositionData data))
      return null;
    return data;
  }

  /// <summary>Get the current goop data for a position in the world, as well as the goop definition.</summary>
  public static GoopPositionData GoopData(this Vector2 pos, out GoopDefinition goopDef)
  {
    goopDef = null;
    IntVector2 key = (pos / DeadlyDeadlyGoopManager.GOOP_GRID_SIZE).ToIntVector2(VectorConversions.Floor);
    if (!DeadlyDeadlyGoopManager.allGoopPositionMap.TryGetValue(key, out DeadlyDeadlyGoopManager goopManager))
      return null;
    if (!goopManager.m_goopedCells.TryGetValue(key, out GoopPositionData data))
      return null;
    goopDef = goopManager.goopDefinition;
    return data;
  }

  private static readonly List<SpeculativeRigidbody> _NoIgnores = Enumerable.Empty<SpeculativeRigidbody>().ToList();
  /// <summary>Creates a new explosion</summary>
  public static ExplosionData With(this ExplosionData effect, float force = 100f, float debrisForce = 10f, float damage = 10f, float radius = 0.5f,
      bool preventPlayerForce = false, bool shake = true)
  {
      return new ExplosionData()
      {
          forceUseThisRadius     = true,
          pushRadius             = radius,
          damageRadius           = radius,
          damageToPlayer         = 0f,
          doDamage               = (damage > 0),
          damage                 = damage,
          doDestroyProjectiles   = false,
          doForce                = (force > 0 || debrisForce > 0),
          force                  = force,
          debrisForce            = debrisForce,
          preventPlayerForce     = preventPlayerForce,
          explosionDelay         = 0.01f,
          usesComprehensiveDelay = false,
          doScreenShake          = shake,
          playDefaultSFX         = true,
          ignoreList             = _NoIgnores,
          effect                 = effect.effect,
          ss                     = effect.ss,
      };
  }

  /// <summary>Creates a new explosion based on preexisting explosion data</summary>
  public static ExplosionData Clone(this ExplosionData effect)
  {
      return new ExplosionData()
      {
          forceUseThisRadius     = effect.forceUseThisRadius,
          pushRadius             = effect.pushRadius,
          damageRadius           = effect.damageRadius,
          damageToPlayer         = effect.damageToPlayer,
          doDamage               = effect.doDamage,
          damage                 = effect.damage,
          doDestroyProjectiles   = effect.doDestroyProjectiles,
          doForce                = effect.doForce,
          force                  = effect.force,
          debrisForce            = effect.debrisForce,
          preventPlayerForce     = effect.preventPlayerForce,
          explosionDelay         = effect.explosionDelay,
          usesComprehensiveDelay = effect.usesComprehensiveDelay,
          doScreenShake          = effect.doScreenShake,
          playDefaultSFX         = effect.playDefaultSFX,
          ignoreList             = effect.ignoreList,
          effect                 = effect.effect,
          ss                     = effect.ss,
      };
  }

  /// <summary>Scales the radius of an explosion, including its VFX.</summary>
  public static ExplosionData Scale(this ExplosionData effect, float scalar)
  {
      ExplosionData e = effect.Clone();
      e.forceUseThisRadius = true;
      e.pushRadius *= scalar;
      e.damageRadius*= scalar;
      e.effect = effect.effect.ClonePrefab();
      e.effect.transform.localScale *= scalar;
      return e;
  }

  /// <summary>Set an audio event for a specific frame of a projectile's animation</summary>
  public static Projectile AudioEvent(this Projectile proj, string audio = "", int frame = 0)
  {
    tk2dSpriteAnimationFrame aframe = proj.sprite.spriteAnimator.DefaultClip.frames[frame];
    aframe.triggerEvent = !string.IsNullOrEmpty(audio);
    aframe.eventAudio = audio;
    return proj;
  }

  /// <summary>Given a non-increasing array of numbers, returns the first index i for which val is at least vals[i].</summary>
  public static int FirstGE<T>(this T[] vals, T val) where T : IComparable<T>
  {
    for (int i = 0; i < vals.Length; ++i)
      if (val.CompareTo(vals[i]) >= 0)
        return i;
    return vals.Length;
  }

  /// <summary>Given a non-increasing array of numbers, returns the first index i for which val is more than vals[i].</summary>
  public static int FirstGT<T>(this T[] vals, T val) where T : IComparable<T>
  {
    for (int i = 0; i < vals.Length; ++i)
      if (val.CompareTo(vals[i]) > 0)
        return i;
    return vals.Length;
  }

  /// <summary>Given a non-decreasing array of numbers, returns the first index i for which val is no more than vals[i].</summary>
  public static int FirstLE<T>(this T[] vals, T val) where T : IComparable<T>
  {
    for (int i = 0; i < vals.Length; ++i)
      if (val.CompareTo(vals[i]) <= 0)
        return i;
    return vals.Length;
  }

  /// <summary>Given a non-decreasing array of numbers, returns the first index i for which val is less than vals[i].</summary>
  public static int FirstLT<T>(this T[] vals, T val) where T : IComparable<T>
  {
    for (int i = 0; i < vals.Length; ++i)
      if (val.CompareTo(vals[i]) < 0)
        return i;
    return vals.Length;
  }

  /// <summary>Sets the owner of a projectile and, if it's a player, copy over projectile baseData from their stats</summary>
  public static void SetOwnerAndStats(this Projectile p, GameActor owner, bool updateCollisions = true)
  {
    p.Owner = owner;
    p.SetNewShooter(owner.specRigidbody);
    PlayerController playerOwner = owner as PlayerController;
    if (updateCollisions)
    {
      p.collidesWithPlayer = !playerOwner;
      p.collidesWithEnemies = playerOwner;
    }
    if (!playerOwner)
      return;
    p.baseData.damage *= playerOwner.DamageMult();
    p.baseData.range *= playerOwner.RangeMult();
    p.baseData.force *= playerOwner.KnockbackMult();
    p.baseData.speed *= playerOwner.ProjSpeedMult();
  }

  /// <summary>Check if a body has a collision layer override</summary>
  public static bool HasCollisionLayerOverride(this SpeculativeRigidbody body, int mask)
  {
    for (int i = 0; i < body.PixelColliders.Count; i++)
      if ((body.PixelColliders[i].CollisionLayerCollidableOverride & mask) == mask)
        return true;
    return false;
  }

  /// <summary>Check if a body has a collision layer ignore override</summary>
  public static bool HasCollisionLayerIgnoreOverride(this SpeculativeRigidbody body, int mask)
  {
    for (int i = 0; i < body.PixelColliders.Count; i++)
      if ((body.PixelColliders[i].CollisionLayerIgnoreOverride & mask) == mask)
        return true;
    return false;
  }

  //NOTE: this skews towards the bottom of the room for some reason
  /// <summary>Returns a random position in the GameActor's current room</summary>
  public static Vector2 RandomPosInCurrentRoom(this PlayerController player)
  {
    RoomHandler room = player.CurrentRoom;
    if (room == null)
      return player.CenterPosition;
    return room.GetRandomVisibleClearSpot(2, 2).ToVector2();
  }

  /// <summary>Implementation of TryGetValue for ListDictionary</summary>
  public static bool TryGetValue<K, V>(this ListDictionary d, K key, out V value)
  {
    if (d.Contains(key))
    {
        value = (V)d[key];
        return true;
    }
    value = default;
    return false;
  }

  private static GameObject _MiniBlankVFX = null;
  /// <summary>Do a mini-blank effect with a custom color</summary>
  public static void DoColorfulMiniBlank(this PlayerController user, Color color, Vector2? position = null, bool vfxOnly = false, bool playSound = false)
  {
      Vector2 pos = position ?? user.CenterPosition;
      if (!vfxOnly)
      {
        SilencerInstance silencerInstance = new GameObject("silencer").AddComponent<SilencerInstance>();
        silencerInstance.TriggerSilencer(pos, 20f, 5f, null, 0f, 3f, 3f, 3f, 30f, 3f, 0.25f, user);
      }

      _MiniBlankVFX ??= (GameObject)BraveResources.Load("Global VFX/BlankVFX_Ghost");
      GameObject blankVfx = UnityEngine.Object.Instantiate(_MiniBlankVFX, pos.ToVector3ZUp(pos.y), Quaternion.identity);
          tk2dSprite blankVfxSprite = blankVfx.GetComponentInChildren<tk2dSprite>();
          blankVfxSprite.usesOverrideMaterial = true;
          blankVfxSprite.renderer.material.shader = ShaderCache.Acquire("Brave/LitTk2dCustomFalloffTintableTiltedCutoutEmissive");
          blankVfxSprite.renderer.material.SetColor(CwaffVFX._OverrideColorId, color.WithAlpha(0.25f));
      if (playSound)
        AkSoundEngine.PostEvent("Play_OBJ_silenceblank_small_01", blankVfx);
      UnityEngine.Object.Destroy(blankVfx, 1f);

      user.DoVibration(Vibration.Time.Quick, Vibration.Strength.Medium);
  }

  private static GameObject _BlankVFX = null;
  /// <summary>Do a blank effect with a custom color</summary>
  public static void DoColorfulBlank(this PlayerController user, Color color, Vector2? position = null, bool vfxOnly = false)
  // public void DoColorfulBlank(float overrideRadius = 25f, float overrideTimeAtMaxRadius = 0.5f, bool silent = false, bool breaksWalls = true, Vector2? overrideCenter = null, bool breaksObjects = true, float overrideForce = -1f)
  {
      Vector2 pos = position ?? user.CenterPosition;
      if (!vfxOnly)
      {
        SilencerInstance silencerInstance = new GameObject("silencer").AddComponent<SilencerInstance>();
        silencerInstance.TriggerSilencer(pos, 50f, 25f, null, 0.15f, 0.2f, 50, 10, 140f, 15, 0.5f, user, true);
      }

      _BlankVFX ??= (GameObject)BraveResources.Load("Global VFX/BlankVFX");
      GameObject blankVfx = UnityEngine.Object.Instantiate(_BlankVFX, pos.ToVector3ZUp(pos.y), Quaternion.identity);
          tk2dSprite blankVfxSprite = blankVfx.GetComponentInChildren<tk2dSprite>();
          blankVfxSprite.usesOverrideMaterial = true;
          blankVfxSprite.renderer.material.shader = ShaderCache.Acquire("Brave/LitTk2dCustomFalloffTintableTiltedCutoutEmissive");
          blankVfxSprite.renderer.material.SetColor(CwaffVFX._OverrideColorId, color.WithAlpha(0.25f));
      UnityEngine.Object.Destroy(blankVfx, 1f);

      user.DoVibration(Vibration.Time.Quick, Vibration.Strength.Medium);
  }

  /// <summary>Add a component to a gameObject, perform setup if necessary, and return the gameObject</summary>
  public static GameObject Attach<T>(this GameObject go, Action<T> predicate = null, bool allowDuplicates = false) where T : MonoBehaviour
  {
    T component = allowDuplicates ? go.gameObject.AddComponent<T>() : go.gameObject.GetOrAddComponent<T>();
    if (predicate != null)
      predicate(component);
    return go;
  }

  /// <summary>Add a component to a gameObject, perform setup if necessary, and return the component</summary>
  public static T InitComponent<T>(this GameObject go, Action<T> predicate = null, bool allowDuplicates = false) where T : MonoBehaviour
  {
    T component = allowDuplicates ? go.gameObject.AddComponent<T>() : go.gameObject.GetOrAddComponent<T>();
    if (predicate != null)
      predicate(component);
    return component;
  }

  /// <summary>Create an animation and add it to a sprite collection</summary>
  public static tk2dSpriteAnimationClip AddAnimation(this tk2dSpriteCollectionData coll, string spriteName, string animName = null, float fps = 4,
      int loopStart = 0, Anchor? adjustToAnchor = null)
  {
      if (ResMap.Get(spriteName, quietFailure: true) is not List<string> spritePaths)
          return null;

      tk2dSpriteAnimationClip clip = new tk2dSpriteAnimationClip() {
          name      = animName ?? spriteName,
          fps       = fps,
          frames    = new tk2dSpriteAnimationFrame[spritePaths.Count],
          loopStart = loopStart,
          wrapMode  =
              (loopStart > 0)  ? tk2dSpriteAnimationClip.WrapMode.LoopSection :
              (loopStart == 0) ? tk2dSpriteAnimationClip.WrapMode.Loop : tk2dSpriteAnimationClip.WrapMode.Once
      };


      bool adjustAnchor = adjustToAnchor.HasValue;
      Anchor anchor = adjustToAnchor ?? default;
      for (int i = 0; i < spritePaths.Count; i++)
      {
          int frameSpriteId = coll.GetSpriteIdByName(spritePaths[i]);
          if (adjustAnchor)
            coll.spriteDefinitions[frameSpriteId].BetterConstructOffsetsFromAnchor(anchor);
          clip.frames[i] = new() { spriteId = frameSpriteId, spriteCollection = coll };
      }
      return clip;
  }

  /// <summary>Runs actor.HandlePitChecks() logic to determine if an actor will definitely fall at their current position</summary>
  public static bool WillDefinitelyFall(this GameActor actor)
  {
    Rect source = default(Rect);
    source.min = PhysicsEngine.PixelToUnitMidpoint(actor.specRigidbody.PrimaryPixelCollider.LowerLeft);
    source.max = PhysicsEngine.PixelToUnitMidpoint(actor.specRigidbody.PrimaryPixelCollider.UpperRight);
    Rect rect = new Rect(source);
    actor.ModifyPitVectors(ref rect);
    Dungeon dungeon = GameManager.Instance.Dungeon;
    bool flag2 = dungeon.ShouldReallyFall(rect.min);
    bool flag3 = dungeon.ShouldReallyFall(new Vector3(rect.xMax, rect.yMin));
    bool flag4 = dungeon.ShouldReallyFall(new Vector3(rect.xMin, rect.yMax));
    bool flag5 = dungeon.ShouldReallyFall(rect.max);
    bool flag6 = dungeon.ShouldReallyFall(rect.center);
    bool overPitAtAll = flag2 || flag3 || flag4 || flag5 || flag6;
    if (!overPitAtAll)
      return false;

    flag2 |= dungeon.data.isWall((int)rect.xMin, (int)rect.yMin);
    flag3 |= dungeon.data.isWall((int)rect.xMax, (int)rect.yMin);
    flag4 |= dungeon.data.isWall((int)rect.xMin, (int)rect.yMax);
    flag5 |= dungeon.data.isWall((int)rect.xMax, (int)rect.yMax);
    flag6 |= dungeon.data.isWall((int)rect.center.x, (int)rect.center.y);
    return flag2 && flag3 && flag4 && flag5 && flag6;
  }

  /// <summary>Returns true iff pos is over or within one unit of a pit cell</summary>
  public static bool NearPit(this Vector2 pos)
  {
      DungeonData dd = GameManager.Instance.Dungeon.data;
      IntVector2 ipos = pos.ToIntVector2(VectorConversions.Floor);
      for (int x = ipos.x - 1; x <= ipos.x + 1; ++x)
      {
          for (int y = ipos.y - 1; y <= ipos.y + 1; ++y)
          {
              IntVector2 cpos = new(x, y);
              if (!dd.CheckInBoundsAndValid(cpos))
                  continue;
              if (dd[cpos] is not CellData cell)
                  continue;
              if (cell.type == CellType.PIT)
                  return true;
          }
      }

      return false;
  }

  public static bool InBounds(this Vector2 pos, bool wallsOk = false)
  {
    IntVector2 ipos = pos.ToIntVector2(VectorConversions.Floor);
    DungeonData dd = GameManager.Instance.Dungeon.data;
    if (ipos.x >= 0 && ipos.x < dd.Width && ipos.y >= 0 && ipos.y < dd.Height)
      return dd[ipos] != null && (wallsOk || dd[ipos].type != CellType.WALL);
    return false;
  }

  //NOTE: couldn't get this to work ):
  // public static void UpdateAmmonomiconSprite(this PickupObject item, int spriteId)
  // {
  //   int pickupID = item.PickupObjectId;
  //   string newName = item.sprite.collection.spriteDefinitions[spriteId].name;
  //   ETGModConsole.Log($"updating ammonomicon sprite");
  //   ETGModConsole.Log($"  old: {item.encounterTrackable.journalData.AmmonomiconSprite}");
  //   PickupObjectDatabase.GetById(item.PickupObjectId).encounterTrackable.journalData.AmmonomiconSprite = newName;
  //   PickupObjectDatabase.GetById(item.PickupObjectId).GetComponent<EncounterTrackable>().journalData.AmmonomiconSprite = newName;
  //   item.encounterTrackable.journalData.AmmonomiconSprite = newName;
  //   item.gameObject.GetComponent<EncounterTrackable>().journalData.AmmonomiconSprite = newName;
  //   ETGModConsole.Log($"  new: {item.encounterTrackable.journalData.AmmonomiconSprite}");

  //   var pages = AmmonomiconController.Instance.m_extantPageMap;
  //   if (pages.TryGetValue(AmmonomiconPageRenderer.PageType.EQUIPMENT_LEFT, out AmmonomiconPageRenderer ePage))
  //   {
  //     ETGModConsole.Log($"1");
  //     Transform transform = ePage.guiManager.transform.Find("Scroll Panel").Find("Scroll Panel");
  //     ETGModConsole.Log($"2");
  //     dfPanel component = transform.Find("Guns Panel").GetComponent<dfPanel>();
  //     ETGModConsole.Log($"3");
  //     dfPanel component5 = component.transform.GetChild(0).GetComponent<dfPanel>();
  //     ETGModConsole.Log($"4");
  //     dfPanel component6 = transform.Find("Active Items Panel").GetComponent<dfPanel>();
  //     ETGModConsole.Log($"5");
  //     component5 = component6.transform.GetChild(0).GetComponent<dfPanel>();
  //     ETGModConsole.Log($"6 with {component5.controls.Count} controls");
  //     foreach (dfControl control in component5.controls)
  //     {
  //       if (control is not dfButton button)
  //         continue;
  //       ETGModConsole.Log($" 7");
  //       if (button.GetComponent<AmmonomiconPokedexEntry>() is not AmmonomiconPokedexEntry dex)
  //         continue;
  //       ETGModConsole.Log($"  8");
  //       if (dex.pickupID != pickupID)
  //         continue;
  //       ETGModConsole.Log($"  9");
  //       dex.m_childSprite.spriteId = spriteId;
  //       dex.m_childSprite = null;
  //       ETGModConsole.Log($"  10");
  //       component6.PerformLayout();
  //       // ePage.RebuildRenderData();
  //       ePage.DoRefreshData();
  //       break;
  //     }
  //   }
  // }

  /// <summary>Get the default animation for a game object</summary>
  public static tk2dSpriteAnimationClip DefaultAnimation(this GameObject vfx)
  {
    return vfx.GetComponent<tk2dSpriteAnimator>().library.clips[0];
  }

  /// <summary>Convenience method for calling an internal / private static function with an ILCursor</summary>
  public static void CallPrivate(this ILCursor cursor, Type t, string name)
  {
    cursor.Emit(OpCodes.Call, t.GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic));
  }

  /// <summary>Add a stat modifier directly to a gun's passive stat modifiers</summary>
  public static void AddStatToGun(this Gun item, StatModifier modifier)
  {
      item.passiveStatModifiers ??= [];
      Array.Resize(ref item.passiveStatModifiers, item.passiveStatModifiers.Length + 1);
      item.passiveStatModifiers[item.passiveStatModifiers.Length - 1] = modifier;
  }

  /// <summary>Set the speed for a gun's animation and return the Gun</summary>
  public static Gun UpdateAnimationFPS(this Gun gun, string animation, int fps)
  {
    gun.SetAnimationFPS(animation, fps);
    return gun;
  }

  /// <summary>Play an animation if it's not the current one</summary>
  public static void PlayIfNotPlaying(this tk2dSpriteAnimator animator, string anim)
  {
    if (!animator.IsPlaying(anim))
      animator.Play(anim);
  }

  /// <summary>Make an item increase the chance of finding another item.</summary>
  public static T IncreaseLootChance<T>(this T pickup, int pickupId, float multiplier) where T : PickupObject
  {
    pickup.associatedItemChanceMods ??= new LootModData[0];
    int oldLength = pickup.associatedItemChanceMods.Length;
    Array.Resize(ref pickup.associatedItemChanceMods, oldLength + 1);
    pickup.associatedItemChanceMods[oldLength] = new(){
      AssociatedPickupId = pickupId,
      DropRateMultiplier = multiplier,
    };
    return pickup;
  }

  private class UnresolvedLootData
  {
    public PickupObject pickup;
    public Type type;
    public float multiplier;
  }
  private static readonly List<UnresolvedLootData> _UnresolvedLootChances = new();
  /// <summary>Make an item increase the chance of finding another modded item.</summary>
  public static T IncreaseLootChance<T>(this T pickup, Type pickupType, float multiplier) where T : PickupObject
  {
    _UnresolvedLootChances.Add(new(){
      pickup = pickup,
      type = pickupType,
      multiplier = multiplier,
    }); // resolved later with call to Lazy.ResolveModdedLootChances()
    return pickup;
  }

  /// <summary>Finalize loot chance adjustments for modded items.</summary>
  internal static void ResolveModdedLootChances(this GameManager gm)
  {
    foreach (UnresolvedLootData u in _UnresolvedLootChances)
    {
      PickupObject pickup = u.pickup;
      pickup.associatedItemChanceMods ??= new LootModData[0];
      int oldLength = pickup.associatedItemChanceMods.Length;
      Array.Resize(ref pickup.associatedItemChanceMods, oldLength + 1);
      pickup.associatedItemChanceMods[oldLength] = new(){
        AssociatedPickupId = Lazy.PickupId(u.type),
        DropRateMultiplier = u.multiplier,
      };
      // Lazy.DebugLog($"adding loot chance x{u.multiplier} for {Lazy.PickupId(u.type)} == {Lazy.Pickup(u.type).DisplayName} when possessing {pickup.DisplayName}");
    }
    _UnresolvedLootChances.Clear();
  }

  /// <summary>Check whether a projectile is in front of the player or behind the player relative to its direction of travel. Returns true if the projectile is not moving.</summary>
  public static bool HeadingTowardPlayer(this Projectile proj, PlayerController player)
  {
    return proj.Direction == Vector2.zero || proj.Direction.ToAngle().IsNearAngle((player.CenterPosition - proj.SafeCenter).ToAngle(), 90f);
  }

  /// <summary>Creates chain lighting VFX from a normal VFX object</summary>
  public static GameObject MakeChainLightingVFX(this GameObject vfx)
  {
      GameObject prefab = Game.Items["shock_rounds"].GetComponent<ComplexProjectileModifier>().ChainLightningVFX.ClonePrefab(deactivate: false);
      prefab.GetComponent<tk2dSpriteAnimator>().Library = vfx.GetComponent<tk2dSpriteAnimator>().Library;
      prefab.GetComponent<tk2dSpriteAnimator>().DefaultClipId = vfx.GetComponent<tk2dSpriteAnimator>().DefaultClipId;
      prefab.GetComponent<tk2dTiledSprite>().SetSprite(vfx.DefaultAnimation().frames[0].spriteCollection, vfx.DefaultAnimation().frames[0].spriteId);
      return prefab;
  }

  /// <summary>Copy material properties and shader from another material (everything except the texture itself)</summary>
  public static tk2dSpriteDefinition CopyMaterialProps(this tk2dSpriteDefinition def, Material mat)
  {
    Texture oldTex = def.material.mainTexture;
    def.material.CopyPropertiesFromMaterial(mat);
    def.material.mainTexture = oldTex;
    def.material.shader = mat.shader;
    return def;
  }

  /// <summary>Get a random reward of the specified quality for a player, accounting for items the player already has.</summary>
  public static GameObject GetRandomChestRewardOfQuality(this PlayerController player, ItemQuality quality)
  {
      RewardManager rm = GameManager.Instance.RewardManager;
      return rm.GetItemForPlayer(player, Lazy.CoinFlip() ? rm.ItemsLootTable : rm.GunsLootTable, quality, null);
  }

  /// <summary>Determine whether a projectile is mastered.</summary>
  public static bool Mastered<T>(this Projectile proj, bool mustBeActiveGun = false) where T : CwaffGun
  {
    if (!proj)
      return false;
    if (proj.Owner is not PlayerController player)
      return false;
    if (!mustBeActiveGun)
      return player.GetGun<T>() is T tInventory && tInventory.Mastered;
    if (player.CurrentGun is not Gun gun)
      return false;
    if (gun.gameObject.GetComponent<T>() is not T t)
      return false;
    return t.Mastered;
  }

  /// <summary>Reset piercing stastics for a projectile (to reset damage falloff)</summary>
  public static void ResetPiercing(this Projectile p, bool resetHitCount = true)
  {
    p.m_hasPierced = false;
    if (resetHitCount)
      p.m_healthHaverHitCount = 0;
  }

  /// <summary>Get the radius of an enemy's sprite in game units.</summary>
  public static float SpriteRadius(this AIActor enemy)
  {
    if (!enemy || !enemy.sprite)
      return -1f;
    return 0.5f * enemy.sprite.GetCurrentSpriteDef().boundsDataExtents.MaxComponent();
  }

  /// <summary>Get the radius of an enemy's sprite in pixels.</summary>
  public static float SpritePixelRadius(this AIActor enemy)
  {
    if (!enemy || !enemy.sprite)
      return -1f;
    return 0.5f * C.PIXELS_PER_TILE * enemy.sprite.GetCurrentSpriteDef().boundsDataExtents.MaxComponent();
  }

  /// <summary>Get maximum component of a Vector2.</summary>
  public static float MaxComponent(this Vector2 v) => Mathf.Max(v.x, v.y);

  /// <summary>Get maximum component of a Vector3.</summary>
  public static float MaxComponent(this Vector3 v) => Mathf.Max(v.x, v.y, v.z);

  private static readonly List<string>[] _HatOverrides = [new(), new()];
  private static readonly string[] _OriginalHat = [null, null];
  /// <summary>Add a temporary override for a player's hat</summary>
  public static void OverrideHat(this PlayerController player, Hat newHat, bool doPoof = true)
  {
      if (player.gameObject.GetComponent<HatController>() is not HatController hc)
        return;
      if (player.CurrentHat() is Hat oldHat)
      {
        if (_HatOverrides[player.PlayerIDX].Count == 0)
          _OriginalHat[player.PlayerIDX] = oldHat.hatName;
        if (_OriginalHat[player.PlayerIDX] != newHat.hatName && !_HatOverrides[player.PlayerIDX].Contains(newHat.hatName))
          _HatOverrides[player.PlayerIDX].Add(newHat.hatName);
      }
      else
        _HatOverrides[player.PlayerIDX].Add(newHat.hatName);
      hc.SetHat(newHat);
      if (doPoof)
        LootEngine.DoDefaultItemPoof(player.sprite.WorldBottomCenter + new Vector2(0f, 1f));
  }

  /// <summary>Remove a temporary override for a player's hat</summary>
  public static void ClearHatOverride(this PlayerController player, Hat hatToRemove, bool doPoof = true)
  {
      if (player.gameObject.GetComponent<HatController>() is not HatController hc)
        return;
      if (!_HatOverrides[player.PlayerIDX].Remove(hatToRemove.hatName))
        return;
      if (hc.CurrentHat is Hat curHat && curHat.hatName == hatToRemove.hatName)
        hc.RemoveCurrentHat();
      string returnHat = null;
      if (_HatOverrides[player.PlayerIDX].Count > 0)
        returnHat = _HatOverrides[player.PlayerIDX].Last();
      else
      {
        returnHat = _OriginalHat[player.PlayerIDX];
        _OriginalHat[player.PlayerIDX] = null;
      }
      if (returnHat != null && Hatabase.Hats.TryGetValue(returnHat.GetDatabaseFriendlyHatName(), out Hat origHat))
        hc.SetHat(origHat);
      if (doPoof)
        LootEngine.DoDefaultItemPoof(player.sprite.WorldBottomCenter + new Vector2(0f, 1f));
  }

  /// <summary>Postprocess a beam that may not have run its Start() method yet</summary>
  public static void DoPostProcessBeamSafe(this PlayerController player, BeamController beam)
  {
    player.StartCoroutine(DoPostProcessBeamSafe_CR(player, beam));

    static IEnumerator DoPostProcessBeamSafe_CR(PlayerController player, BeamController beam)
    {
      yield return null;
      if (player && beam)
        player.DoPostProcessBeam(beam);
      yield break;
    }
  }

  /// <summary>Get center right of a sprite in world coordinates, accounting for rotation.</summary>
  public static Vector2 WorldCenterRight(this tk2dBaseSprite sprite)
  {
    return sprite.transform.position.XY() + sprite.GetRelativePositionFromAnchor(Anchor.MiddleRight).Rotate(sprite.transform.eulerAngles.z);
  }

  /// <summary>Get center left of a sprite in world coordinates, accounting for rotation.</summary>
  public static Vector2 WorldCenterLeft(this tk2dBaseSprite sprite)
  {
    return sprite.transform.position.XY() + sprite.GetRelativePositionFromAnchor(Anchor.MiddleLeft).Rotate(sprite.transform.eulerAngles.z);
  }

  private static Dictionary<Synergy, Gun> _UnresolvedDualWields = new();
  /// <summary>Add a dual-wield synergy with another gun.</summary>
  public static Gun AddDualWieldSynergy(this Gun gun, Synergy dualWieldSynergy, Gun otherVanillaGun = null)
  {
    Gun otherGun = otherVanillaGun;
    if (!otherGun && !_UnresolvedDualWields.TryGetValue(dualWieldSynergy, out otherGun))
    {
      _UnresolvedDualWields[dualWieldSynergy] = gun;
      return gun;
    }

    DualWieldSynergyProcessor dspA = gun.gameObject.AddComponent<DualWieldSynergyProcessor>();
    dspA.SynergyToCheck = dualWieldSynergy.Synergy();
    dspA.PartnerGunID = otherGun.PickupObjectId;

    DualWieldSynergyProcessor dspB = otherGun.gameObject.AddComponent<DualWieldSynergyProcessor>();
    dspB.SynergyToCheck = dualWieldSynergy.Synergy();
    dspB.PartnerGunID = gun.PickupObjectId;

    _UnresolvedDualWields.Remove(dualWieldSynergy);
    return gun;
  }

  /// <summary>Immediately release all shoot buttons as far as the game is concerned.</summary>
  public static void StopFiringImmediately(this PlayerController pc) // REFACTOR: make noAutofire aa boolean on our guns
  {
    if (BraveInput.GetInstanceForPlayer(pc.PlayerIDX) is not BraveInput input)
      return;
    while (input.GetButtonDown(GungeonActions.GungeonActionType.Shoot))
    {
      input.ConsumeButtonDown(GungeonActions.GungeonActionType.Shoot);
      if (input.GetButtonUp(GungeonActions.GungeonActionType.Shoot))
        input.ConsumeButtonUp(GungeonActions.GungeonActionType.Shoot);
    }
    if (input.GetButton(GungeonActions.GungeonActionType.Shoot))
      input.ConsumeAll(GungeonActions.GungeonActionType.Shoot);
  }

  /// <summary>Get all children of a transform</summary>
  public static IEnumerable<Transform> Children(this Transform t)
  {
    int numChildren = t.childCount;
    for (int i = 0; i < numChildren; ++i)
      yield return t.GetChild(i);
  }

  /// <summary>Remove the sprite animator from a projectile that doesn't need animating.</summary>
  public static Projectile RemoveAnimator(this Projectile proj)
  {
    tk2dSprite sprite = proj.gameObject.GetComponentInChildren<tk2dSprite>();
    GameObject spriteObject = sprite.gameObject;
    tk2dSpriteAnimator animator = spriteObject.GetComponent<tk2dSpriteAnimator>();
    tk2dSpriteAnimationFrame frame = animator.DefaultClip.frames[0];
    sprite.SetSprite(frame.spriteCollection, frame.spriteId);
    UnityEngine.Object.DestroyImmediate(animator);
    UnityEngine.Object.DestroyImmediate(spriteObject.GetComponent<tk2dSpriteAnimation>());
    return proj;
  }

  /// <summary>Immediately sets a gun's ammo to a value without playing animations on the UI</summary>
  public static void SetAmmoAndClearUICache(this Gun gun, int newAmmo) // REFACTOR: use this move often when playing with ammo
  {
      gun.CurrentAmmo = 0;
      if (gun.m_owner is not PlayerController pc)
        return;
      GameUIAmmoController uic = GameUIRoot.Instance.GetAmmoControllerForPlayerID(pc.PlayerIDX);
      for (int i = 0; i < uic.m_cachedModuleShotsRemaining.Count; ++i)
          uic.m_cachedModuleShotsRemaining[i] = 0;
  }

  /// <summary>Prevent an item from spawning in coop mode</summary>
  public static T BanFromCoop<T>(this T item) where T : PickupObject
  {
    if (item.encounterTrackable is not EncounterTrackable t)
      return item;
    t.m_prerequisites ??= [];
    int oldSize = t.m_prerequisites.Length;
    Array.Resize(ref t.m_prerequisites, oldSize + 1);
    t.m_prerequisites[oldSize] = new CwaffPrerequisite{ prerequisite = CwaffPrerequisites.NOT_COOP_MODE_PREREQUISITE };
    return item;
  }

  /// <summary>Allow a sprite object to fall into pits.</summary>
  public static void AllowFallingIntoPits(this GameObject g)
  {
      DebrisObject debris = g.GetOrAddComponent<DebrisObject>();
      debris.accurateDebris = false;
      debris.PreventFallingInPits = false;
      debris.animatePitFall = true;
      debris.Trigger(Vector3.zero, 0f, 0f);
  }

  /// <summary>Safely call EncounterNameOrDisplayName for a pickupObject even if it has an invalid BraveBehaviour cache</summary>
  public static string SafeEncounterNameOrDisplayName(this PickupObject pickup)
  {
    if (!pickup || !pickup.gameObject)
      return string.Empty;
    if (pickup.gameObject.GetComponent<EncounterTrackable>() is EncounterTrackable et)
      if (et.GetModifiedDisplayName() is string ename && !string.IsNullOrEmpty(ename))
        return ename.Replace("\n", " ");
    return (pickup.itemName ?? string.Empty).Replace("\n", " ");
  }

  /// <summary>Return a string or default string if the first string is null or empty</summary>
  public static string IfNullOrEmpty(this string s, string defaultString)
  {
    return !string.IsNullOrEmpty(s) ? s : defaultString;
  }

  /// <summary>Convert a goop position to a world position</summary>
  public static Vector2 GoopToWorldPosition(this IntVector2 goopPos)
  {
    float gridSize = DeadlyDeadlyGoopManager.GOOP_GRID_SIZE;
    return goopPos.ToVector2() * gridSize + new Vector2(0.5f * gridSize, 0.5f * gridSize);
  }

  /// <summary>Convert a goop position to a world position</summary>
  public static IntVector2 WorldToGoopPosition(this Vector2 worldPos)
  {
    return (worldPos / DeadlyDeadlyGoopManager.GOOP_GRID_SIZE).ToIntVector2();
  }

  /// <summary>Smoothly rotate one angle to another</summary>
  public static float SmoothRotateTo(this float oldRotation, float newRotation, float r, float t = 0.5f)
  {
      float angleDelta = oldRotation.RelAngleTo(newRotation);
      if (Mathf.Abs(angleDelta) < t)
          return newRotation;
      return (oldRotation + Lazy.SmoothestLerp(0f, angleDelta, r)).Clamp360();
  }

  /// <summary>Get the defautl projectile for a gun by id</summary>
  public static Projectile DefaultProjectile(this Items gunid)
  {
      return (PickupObjectDatabase.GetById((int)gunid) as Gun).DefaultModule.projectiles[0];
  }

  /// <summary>Set the colors of particles in a particle system across the board</summary>
  public static ParticleSystem SetColor(this ParticleSystem ps, Color c)
  {
      ParticleSystem.MainModule main = ps.main;
      main.startColor = c;

      Gradient g = new Gradient();
      g.SetKeys(
          new GradientColorKey[] { new GradientColorKey(c, 0.0f), new GradientColorKey(c, 1.0f) },
          new GradientAlphaKey[] { new GradientAlphaKey(1f, 0.0f), new GradientAlphaKey(0.5f, 0.25f), new GradientAlphaKey(0.15f, 0.5f),  new GradientAlphaKey(0.01f, 0.75f), new GradientAlphaKey(1.0f, 1.0f) }
      );
      ParticleSystem.ColorOverLifetimeModule colm = ps.colorOverLifetime;
      colm.color = new ParticleSystem.MinMaxGradient(g);

      ParticleSystemRenderer psr = ps.gameObject.GetComponent<ParticleSystemRenderer>();
      psr.material.SetFloat("_InvFade", 3.0f);
      psr.material.SetFloat("_EmissionGain", 0.1f);
      psr.material.SetColor("_EmissionColor", c);
      psr.material.SetColor("_DiffuseColor", c);
      psr.sortingLayerName = "Foreground";

      return ps;
  }

  /// <summary>Draw a debug hitbox for a specrigidbody</summary>
  [System.Diagnostics.Conditional("DEBUG")]
  public static void DrawDebugHitbox(this SpeculativeRigidbody body, Color? color = null, Color? color2 = null)
  {
    const string BOXNAME = "debug hitbox rectangle";
    const string HLINENAME = "debug hitbox hline";
    const string VLINENAME = "debug hitbox vline";
    if (body.gameObject.transform.Find(BOXNAME) is not Transform box)
    {
      box = Geometry.Create(Geometry.Shape.RECTANGLE).gameObject.transform;
      box.gameObject.name = BOXNAME;
      box.parent = body.gameObject.transform;
    }
    if (body.gameObject.transform.Find(HLINENAME) is not Transform hline)
    {
      hline = Geometry.Create(Geometry.Shape.LINE).gameObject.transform;
      hline.gameObject.name = HLINENAME;
      hline.parent = body.gameObject.transform;
    }
    if (body.gameObject.transform.Find(VLINENAME) is not Transform vline)
    {
      vline = Geometry.Create(Geometry.Shape.LINE).gameObject.transform;
      vline.gameObject.name = VLINENAME;
      vline.parent = body.gameObject.transform;
    }
    PixelCollider c = body.PrimaryPixelCollider;
    box.gameObject.GetComponent<Geometry>().Place(
      color: color ?? Color.magenta.WithAlpha(0.5f),
      pos: c.UnitTopLeft.Quantize(C.PIXEL_SIZE, VectorConversions.Round),
      pos2: c.UnitBottomRight.Quantize(C.PIXEL_SIZE, VectorConversions.Round));
    Vector2 pos = box.parent.position;
    hline.gameObject.GetComponent<Geometry>().Place(
      color: color2 ?? Color.cyan.WithAlpha(0.5f),
      pos: pos + Vector2.left,
      pos2: pos + Vector2.right);
    vline.gameObject.GetComponent<Geometry>().Place(
      color: color2 ?? Color.cyan.WithAlpha(0.5f),
      pos: pos + Vector2.down,
      pos2: pos + Vector2.up);
  }

  /// <summary>Print pixel collider debug info</summary>
  [System.Diagnostics.Conditional("DEBUG")]
  public static void DebugColliders(this SpeculativeRigidbody body)
  {
    for (int i = 0; i < body.PixelColliders.Count; ++i)
    {
      PixelCollider c = body.PixelColliders[i];
      System.Console.WriteLine($"  collider {i} enabled {c.Enabled} | mode {c.ColliderGenerationMode} | x {c.ManualOffsetX} | y {c.ManualOffsetY} | w {c.ManualWidth} | h {c.ManualHeight}");
    }
  }

  /// <summary>Zeroes out a velocity if either component is NaN</summary>
  public static Vector2 ZeroIfNan(this Vector2 v)
  {
    return (float.IsNaN(v.x) || float.IsNaN(v.y)) ? default : v;
  }

  /// <summary>Set a global save flag.</summary>
  public static void Set(this GungeonFlags flag) => GameStatsManager.Instance.SetFlag(flag, true);

  /// <summary>Unset a global save flag.</summary>
  public static void Unset(this GungeonFlags flag) => GameStatsManager.Instance.SetFlag(flag, false);

  /// <summary>Check whether a global save flag is set.</summary>
  public static bool Get(this GungeonFlags flag) => GameStatsManager.Instance.GetFlag(flag);

  /// <summary>Set a character specific save flag.</summary>
  public static void Set(this CharacterSpecificGungeonFlags flag) => GameStatsManager.Instance.SetCharacterSpecificFlag(flag, true);

  /// <summary>Unset a character specific save flag.</summary>
  public static void Unset(this CharacterSpecificGungeonFlags flag) => GameStatsManager.Instance.SetCharacterSpecificFlag(flag, false);

  /// <summary>Check whether a character specific save flag is set.</summary>
  public static bool Get(this CharacterSpecificGungeonFlags flag) => GameStatsManager.Instance.GetCharacterSpecificFlag(flag);

  /// <summary>Offset all sprite definitions in an animation clip by a specified amount.</summary>
  public static void OffsetAllFrames(this tk2dSpriteAnimationClip clip, Vector2 offset)
  {
      foreach (var frame in clip.frames)
          frame.spriteCollection.spriteDefinitions[frame.spriteId].ShiftBy(offset);
  }

  /// <summary>Gradually fade out a sprite object over time</summary>
  public static IEnumerator PhaseOut(this tk2dBaseSprite sprite, Vector2 direction, float amplitude, float frequency, float lifetime)
  {
      Material mat = sprite.renderer.material;
      for (float elapsed = 0f; elapsed < lifetime; elapsed += BraveTime.DeltaTime)
      {
          mat.SetFloat("_Fade", 1f - elapsed / lifetime);
          sprite.transform.position += ((amplitude * Mathf.Sin(frequency * elapsed) * BraveTime.DeltaTime) * direction).ToVector3ZUp(0f);
          yield return null;
      }
      UnityEngine.Object.Destroy(sprite.gameObject);
      yield break;
  }

  /// <summary>Apply a shader to a sprite with a given optional palette</summary>
  public static void ApplyShader(this tk2dBaseSprite sprite, Shader shader, Texture2D optionalPalette = null)
  {
      sprite.usesOverrideMaterial = true;
      Material mat = sprite.renderer.material;
      mat.shader = shader;
      bool havePalette = optionalPalette != null;
      mat.SetFloat("_UsePalette", havePalette ? 1f : 0f);
      if (havePalette)
        mat.SetTexture("_PaletteTex", optionalPalette);
  }

  /// <summary>Quantize an IntVector by a given scale factor</summary>
  public static IntVector2 QuantizeRound(this IntVector2 v, int scale)
  {
    return new IntVector2(
      Mathf.RoundToInt(v.x / scale) * scale,
      Mathf.RoundToInt(v.y / scale) * scale);
  }

  /// <summary>Quantize a Vector to a position on the tile map w.r.t. a given scale factor</summary>
  public static IntVector2 QuantizeTileRound(this Vector2 v, int scale)
  {
    return v.FloorToInt().ToIntVector2().QuantizeRound(scale);
  }

  //REFACTOR: use this for Leafblower
  /// <summary>Apply knockback to a KnockbackDoer from a continuous, known source (used by, e.g., Leafblower, Fluxfist, Newton's Apple, Vacpack)</summary>
  public static void ApplyContinuousSourcedKnockback(this AIActor enemy, GameObject source, Dictionary<AIActor, ActiveKnockbackData> activeKbs, Vector2 velocity, bool overwrite = false)
  {
    if (enemy.knockbackDoer is not KnockbackDoer kbd)
      return;
    float force = velocity.magnitude;
    if (kbd.ApplySourcedKnockback(velocity, force, source) is ActiveKnockbackData data)
        activeKbs[enemy] = data;
    else if (activeKbs.TryGetValue(enemy, out ActiveKnockbackData previousData))
    {
        // fancy logic for replacing the old knockback
        Vector2 newKb = velocity.normalized * (force / (kbd.weight / 10f));
        if (overwrite)
          previousData.knockback = newKb;
        else
          previousData.knockback = Lazy.MaxMagnitude(previousData.knockback, newKb);
        previousData.initialKnockback = previousData.knockback;
        previousData.elapsedTime = 0.0f;
    }
  }

  private static List<AIActor> _DeadKeys = new();
  /// <summary>Removes destroyed enemies from a knockback dict used by ApplyContinuousSourcedKnockback()</summary>
  public static void CleanupKnockbackData(this Dictionary<AIActor, ActiveKnockbackData> kbDict)
  {
      foreach (var kvp in kbDict)
        if (!kvp.Key)
          _DeadKeys.Add(kvp.Key);
      foreach (AIActor deadActor in _DeadKeys)
        kbDict.Remove(deadActor);
      _DeadKeys.Clear();
  }

  /// <summary>Detach a sprite from that of its SpeculativeRigidBody so its transform can be independently modified</summary>
  public static tk2dSprite DecoupleSpriteFromCollider(this SpeculativeRigidbody body)
  {
    tk2dSprite oldSprite = body.gameObject.GetComponent<tk2dSprite>();
    tk2dSprite newSprite = new GameObject("decoupled sprite").AddComponent<tk2dSprite>();
    newSprite.SetSprite(
      oldSprite.hasOffScreenCachedUpdate ? oldSprite.offScreenCachedCollection : oldSprite.collection,
      oldSprite.hasOffScreenCachedUpdate ? oldSprite.offScreenCachedID : oldSprite.spriteId);
    newSprite.renderer.material.shader = oldSprite.renderer.material.shader;
    oldSprite.renderer.enabled = false;
    newSprite.transform.position = oldSprite.transform.position;
    newSprite.transform.parent = oldSprite.transform;
    return newSprite;
  }

  /// <summary>Set an override shader for a sprite, optionally with a palette.</summary>
  public static void OverrideShader(this tk2dBaseSprite sprite, Shader shader, Texture2D optionalPalette = null)
  {
    sprite.usesOverrideMaterial = true;
    Material mat = sprite.renderer.material;
    mat.shader = shader;
    if (optionalPalette != null)
    {
        mat.SetFloat("_UsePalette", 1f);
        mat.SetTexture("_PaletteTex", optionalPalette);
    }
  }

  /// <summary>Returns true if a companion is in a different room than its owner</summary>
  public static bool InDifferentRoomThanOwner(this CompanionController companionController)
  {
    if (companionController.aiActor is not AIActor actor)
      return false;
    Vector2 pos = actor.CenterPosition;
    if (companionController.m_owner is PlayerController pc && pc.CurrentRoom is RoomHandler ownerRoom)
        return ownerRoom != pos.GetAbsoluteRoom();
    return !GameManager.Instance.MainCameraController.PointIsVisible(pos, 0.4f);
  }

  /// <summary>Get the player's aim direction relative to the center of the screen (mostly meaningful for keyboard and mouse).</summary>
  public static float AimAngleFromCenterOfScreen(this PlayerController player)
  {
    if (!player.IsKeyboardAndMouse())
    {
      Vector2 aimVec = player.m_activeActions.Aim.Vector;
      if (aimVec != Vector2.zero)
        return aimVec.ToAngle();
      return player.m_cachedAimDirection.XY().ToAngle();
    }
    CameraController mcc = GameManager.Instance.MainCameraController;
    Vector2 screenCenter = 0.5f * (mcc.MinVisiblePoint + mcc.MaxVisiblePoint);
    return (player.unadjustedAimPoint.XY() - screenCenter).ToAngle();
  }

  private static List<MonoBehaviour> _TempBehavs = new();
  /// <summary>Remove unused key value pairs from dictionaries where keys are MonoBehaviours attached to GameObjects that might not exist that might not exist.</summary>
  public static void RemoveDeadKeys<K, V>(this Dictionary<K, V> self) where K : MonoBehaviour
  {
    foreach (var key in self.Keys)
      if (!key)
        _TempBehavs.Add(key);
    foreach(MonoBehaviour key in _TempBehavs)
      self.Remove(key as K);
    _TempBehavs.Clear();
  }

  /// <summary>Select the minimium element of a List according to some custom comparator.</summary>
  public static T GetMinimum<T>(this List<T> self, Func<T, T, bool> lessThan)
  {
    if (self.Count == 0)
      return default;
    T result = self[0];
    for (int i = 1; i < self.Count; ++i)
      result = lessThan(self[i], result) ? self[i] : result;
    return result;
  }

  /// <summary>Get the endpoint of a beam</summary>
  public static Vector2 Endpoint(this BasicBeamController beam)
  {
    return beam.Origin + beam.Direction.normalized * beam.m_currentBeamDistance;
  }

  //WARNING: this is very very very rarely worth is, the JIT will do this better 99 times out of 100. i've tried using this twice and it's worse
  /// <summary>Get underlying backing array for a list</summary>
  public static T[] GetBackingArray<T>(this List<T> list)
  {
      FieldInfo itemsField = typeof(List<T>).GetField("_items", BindingFlags.NonPublic | BindingFlags.Instance);
      return (T[])itemsField.GetValue(list);
  }

  /// <summary>Fix being unable to use dodge rolls after passing over tables.</summary>
  public static void ClearTableSlides(this PlayerController player)
  {
      player.m_dodgeRollState = PlayerController.DodgeRollState.None;
      player.m_hasFiredWhileSliding = false;
      player.TablesDamagedThisSlide.Clear();
      player.IsSlidingOverSurface = false;
      player.m_dodgeRollTimer = 0f;
      player.ToggleHandRenderers(true, "dodgeroll");
      player.ToggleGunRenderers(true, "dodgeroll");
      player.m_handlingQueuedAnimation = false;
  }

  /// <summary>Do VFX for a 180-degree swing for a hammer-like weapon based on its current position.</summary>
  public static void DoSwingVFX(this Gun gun, bool reverse = false, bool usePrimaryHand = false, float arcLength = 180f, bool clockwise = true, float fadeTime = 0.35f)
  {
    const int IMAGES = 9;
    float gap = arcLength / IMAGES;
    Transform attachPoint = usePrimaryHand ? gun.PrimaryHandAttachPoint : gun.SecondaryHandAttachPoint;
    Vector2 rotationPoint = attachPoint.position;
    bool relativeClockwise = gun.sprite.FlipY != clockwise;
    for (int i = 0; i < IMAGES; ++i)
    {
      tk2dBaseSprite dupe = gun.sprite.DuplicateInWorld(copyShader: true, purelyVisual: true);
      float rot = reverse ? (i * gap) : (arcLength - i * gap);
      dupe.transform.RotateAround(rotationPoint, Vector3.forward, relativeClockwise ? rot : -rot);
      float frameFadeTime = fadeTime * ((float)(i + 1) / IMAGES);
      dupe.gameObject.ExpireIn(frameFadeTime, frameFadeTime, pooledDupe: true);
    }
  }

  /// <summary>Returns the sprite animation clip for a player's dodge roll given a direction</summary>
  public static tk2dSpriteAnimationClip DodgeRollClipForDirection(this PlayerController player, Vector2 direction)
  {
    return ((!(Mathf.Abs(direction.x) < 0.1f)) ? player.spriteAnimator.GetClipByName(((!(direction.y > 0.1f)) ? "dodge_left" : "dodge_left_bw") + ((!player.UseArmorlessAnim) ? string.Empty : "_armorless")) : player.spriteAnimator.GetClipByName(((!(direction.y > 0.1f)) ? "dodge" : "dodge_bw") + ((!player.UseArmorlessAnim) ? string.Empty : "_armorless")));
  }

  /// <summary>Returns the sprite animation clip for a player's run given a direction</summary>
  public static tk2dSpriteAnimationClip RunningClipForDirection(this PlayerController pc, Vector2 direction)
  {
      float gunAngle = direction.ToAngle();
      string aname = string.Empty;
      bool hasGun = pc.CurrentGun != null;
      bool forceTwoHands = true;
      float num = 155f;
      float num2 = 25f;
      float num3 = 120f;
      float num4 = 60f;
      float num5 = -60f;
      float num6 = -120f;
      bool facingUp = gunAngle <= num && gunAngle >= num2;

      if (facingUp)
      {
        string text5 = (((!forceTwoHands && hasGun) || pc.ForceHandless) ? "run_right_bw" : "run_right_bw_twohands");
        if (gunAngle < num3 && gunAngle >= num4)
          text5 = (((forceTwoHands || !hasGun) && !pc.ForceHandless) ? "run_up_twohands" : ((!pc.RenderBodyHand) ? "run_up" : "run_up_hand"));
        aname = text5;
      }
      else
      {
        string text6 = "run_right";
        if (gunAngle <= num5 && gunAngle >= num6)
          text6 = "run_down";
        if ((forceTwoHands || !hasGun) && !pc.ForceHandless)
          text6 += "_twohands";
        else if (pc.RenderBodyHand)
          text6 += "_hand";
        aname = text6;
      }
      if (pc.UseArmorlessAnim && !pc.IsGhost)
        aname += "_armorless";
      return pc.spriteAnimator.GetClipByName(aname);
  }

  /// <summary>Given a Vector pos, returns the closest point on collider to pos.</summary>
  public static Vector2 ClosestPointOnCollider(this Vector2 pos, PixelCollider collider)
  {
    Vector2 min = collider.UnitBottomLeft;
    Vector2 max = collider.UnitTopRight;
    return new Vector2(Mathf.Clamp(pos.x, min.x, max.x), Mathf.Clamp(pos.y, min.y, max.y));
  }

  private static LinkedList<IntVector2> _FrontierCells = new();
  private static Dictionary<RoomHandler, Dictionary<IntVector2, int>> _PitMaps = new();
  private static Dictionary<RoomHandler, int> _PitCounts = new();

  /// <summary>Flood fill algorithm for finding contiguous cells not separated by pits</summary>
  private static Dictionary<IntVector2, int> BuildPitMap(RoomHandler room)
  {
    // Lazy.DebugConsoleLog($"building pit map for room with {room.roomCells.Count} cells");
    Dictionary<IntVector2, int> pitmap = _PitMaps[room] = new();
    int pitCount = 0;
    int sectionIndex = 0;
    DungeonData dd = GameManager.Instance.Dungeon.data;
    CellData[][] allCells = dd.cellData;
    foreach (IntVector2 cell in room.roomCells)
    {
      if (pitmap.ContainsKey(cell))
        continue;
      pitmap[cell] = -1;
      _FrontierCells.AddLast(cell);
      int cellsInSection = 0;
      while (_FrontierCells.First != null)
      {
        IntVector2 nextCell = _FrontierCells.First.Value;
        _FrontierCells.RemoveFirst();
        CellData cellData = allCells[nextCell.x][nextCell.y];
        if (cellData.type == CellType.PIT)
          ++pitCount;
        if (cellData.type != CellType.FLOOR)
          continue;
        pitmap[nextCell] = sectionIndex;
        ++cellsInSection;
        foreach (IntVector2 compassDir in IntVector2.Cardinals)
        {
          IntVector2 neighbor = nextCell + compassDir;
          if (!dd.CheckInBounds(neighbor.x, neighbor.y))
            continue; // not a valid floor cell
          if (!room.rawRoomCells.Contains(neighbor))
            continue; // not a valid room cell
          if (pitmap.ContainsKey(neighbor))
            continue; // already processed cell
          pitmap[neighbor] = -1;
          _FrontierCells.AddLast(neighbor);
        }
      }
      if (cellsInSection > 0)
        ++sectionIndex; // increment section index for next batch of cells
    }
    _PitCounts[room] = pitCount;
    return pitmap;
  }

  /// <summary>Check if a pit separates two positions</summary>
  public static bool SeparatedByPit(this RoomHandler room, Vector2 a, Vector2 b)
  {
    if (!_PitMaps.TryGetValue(room, out var pitmap))
      pitmap = BuildPitMap(room);
    IntVector2 ai = a.ToIntVector2(VectorConversions.Floor);
    IntVector2 bi = b.ToIntVector2(VectorConversions.Floor);
    if (!pitmap.TryGetValue(ai, out int sectionA))
      return true;
    if (!pitmap.TryGetValue(bi, out int sectionB))
      return true;
    return sectionA != sectionB;
  }

  /// <summary>Determine the percentage of a room covered in pits</summary>
  public static float GetPitCoverage(this RoomHandler room)
  {
    if (!_PitMaps.TryGetValue(room, out var pitmap))
      pitmap = BuildPitMap(room);
    return (float)_PitCounts[room] / room.roomCells.Count;
  }

  /// <summary>Add a value to a list multiple times.</summary>
  public static void AddMultiple<T>(this List<T> list, T item, int count)
  {
    for (int i = count; i > 0; --i)
      list.Add(item);
  }

  /// <summary>Returns true if a room has an unfinished combat encounter</summary>
  public static bool IsUnclearedCombatRoom(this RoomHandler room)
  {
    if (room == null || !room.EverHadEnemies || room.activeEnemies == null)
      return false;
    for (int i = 0; i < room.activeEnemies.Count; i++)
      if (room.activeEnemies[i] && !room.activeEnemies[i].IgnoreForRoomClear)
        return true;
    return false;
  }

  /// <summary>Get the quality of a chest as an integer</summary>
  public static int EstimateValue(this Chest chest)
  {
    if (chest.lootTable is not LootData loot)
      return 3; // throw our hands up and guess
    float lootWeight = loot.S_Chance + loot.A_Chance + loot.B_Chance + loot.C_Chance + loot.D_Chance;
    if (lootWeight == 0)
      return 3; // throw our hands up and guess
    int estimatedValue = Mathf.RoundToInt((5f * loot.S_Chance + 4f * loot.A_Chance + 3f * loot.B_Chance + 2f * loot.C_Chance+ 1f * loot.D_Chance) / lootWeight);
    return (estimatedValue > 0) ? estimatedValue : 3;
  }

  /// <summary>Get an active effect on a game actor, including implied effects from identifier strings</summary>
  public static GameActorEffect GetEffectBetter(this AIActor actor, EffectResistanceType resistanceType)
  {
    string resistanceString = resistanceType switch {
      EffectResistanceType.Poison => "poison",
      EffectResistanceType.Fire   => "fire",
      EffectResistanceType.Freeze => "freeze",
      EffectResistanceType.Charm  => "charm",
      _                           => string.Empty,
    };
    for (int i = 0; i < actor.m_activeEffects.Count; i++)
      if (actor.m_activeEffects[i].resistanceType == resistanceType || actor.m_activeEffects[i].effectIdentifier == resistanceString)
        return actor.m_activeEffects[i];
    return null;
  }

  /// <summary>Force a projectile to collide with all enemies within a certain radius of itself. Returns true if there were any collisions.</summary>
  public static bool CollideWithAllEnemiesInRadius(this Projectile proj, float radius, Vector2? overrideCenter = null, Action<AIActor> damageProcessor = null)
  {
    LinearCastResult lcr = LinearCastResult.Pool.Allocate();
    Vector2 ppos = overrideCenter ?? proj.SafeCenter;
    SpeculativeRigidbody pbody = proj.specRigidbody;
    bool collided = false;
    foreach (AIActor enemy in ppos.GetAllNearbyEnemies(radius: radius, includeHarmless: true))
      if (enemy.specRigidbody is SpeculativeRigidbody enemyBody)
      {
        proj.ForceCollision(enemyBody, lcr);
        collided = true;
        if (damageProcessor != null)
          damageProcessor(enemy);
      }
    LinearCastResult.Pool.Free(ref lcr);
    return collided;
  }

  /// <summary>Disable debris for manual movement control in guns such as Magunet, Autumn's Fury, etc., returning true if successful</summary>
  public static bool DeactivateDebris(this DebrisObject debris, bool disable = true)
  {
    if (debris.gameObject.GetComponent<MagnetParticle>())
        return false; // already added a magnet particle component
    if (debris.gameObject.GetComponent<AutumnsFuryProjectile>())
        return false; // already added a magnet particle component
    if (debris.gameObject.GetComponent<Projectile>())
        return false; // can't vacuum active projectiles
    debris.ClearVelocity();
    debris.PreventFallingInPits = true;
    debris.IsAccurateDebris = false;
    debris.isStatic = true;
    if (disable)
    {
      if (debris.GetComponent<SpeculativeRigidbody>() is SpeculativeRigidbody body)
        body.enabled = false;
      debris.enabled = false;
    }
    return true;
  }

  /// <summary>Creates and returns a shadow object parented to a specific sprite's transform</summary>
  public static GameObject AddShadow(this tk2dBaseSprite sprite, bool parentToSprite = true)
  {
      GameObject shadowObject = (GameObject)UnityEngine.Object.Instantiate(ResourceCache.Acquire("DefaultShadowSprite"));
      shadowObject.transform.position = sprite.WorldBottomCenter.Quantize(0.0625f);
      if (parentToSprite)
        shadowObject.transform.parent = sprite.transform;
      DepthLookupManager.ProcessRenderer(shadowObject.GetComponent<Renderer>(), DepthLookupManager.GungeonSortingLayer.PLAYFIELD);
      return shadowObject;
  }

  /// <summary>Allows a projectile to pierce internal walls after being set up.</summary>
  public static void MakePierceInternalWalls(this Projectile proj, bool pierce = true)
  {
    if (!proj || proj.specRigidbody is not SpeculativeRigidbody body)
      return;
    body.OnPreTileCollision -= proj.OnPreTileCollision;
    proj.PenetratesInternalWalls = pierce;
    if (pierce)
      body.OnPreTileCollision += proj.OnPreTileCollision;
  }

  /// <summary>Relocate an enemy to a new room, making sure a bunch of weird shenanigans don't cause problems</summary>
  public static void RelocateToNewRoom(this AIActor actor, RoomHandler newRoom, bool forceReparent = true)
  {
    if (newRoom == null)
      return;

    RoomHandler oldRoom = actor.ParentRoom;
    if (oldRoom == newRoom)
      return;

    bool resetParent = forceReparent;
    if (oldRoom != null)
    {
      if (newRoom.hierarchyParent != null && actor.transform.parent == newRoom.hierarchyParent)
        resetParent = true;
      oldRoom.DeregisterEnemy(actor, true);
    }
    newRoom.RegisterEnemy(actor);
    if (resetParent)
      actor.transform.parent = newRoom.hierarchyParent; // a lot of enemies are parented to their rooms, so when the rooms are deactivated, so are they
    actor.ParentRoom = newRoom;
    actor.TeleportSomewhere(keepClose: true);
  }

  /// <summary>Get the true clone source index for a module, or its own source index if it's not a clone</summary>
  public static int TrueSourceIndex(this ProjectileModule mod, Gun gun)
  {
    int index = mod.CloneSourceIndex;
    if (index >= 0)
      return index;
    return gun.Volley.projectiles.IndexOf(mod);
  }

  /// <summary>Gets a random viable position for an AIActor, correcting for walls</summary>
  public static Vector2? GetRandomPositionForActor(this AIActor aiActor, int attempts = 10)
  {
    if (aiActor.ParentRoom is not RoomHandler room)
      return null;
    Vector2 bodyOffset = aiActor.specRigidbody.UnitCenter - aiActor.transform.position.XY();
    IntVector2? randomAvailableCell = null;
    for (int i = 0; i < attempts && !randomAvailableCell.HasValue; ++i)
      randomAvailableCell = room.GetRandomAvailableCell(aiActor.Clearance, aiActor.PathableTiles, false);
    if (!randomAvailableCell.HasValue)
    {
      Lazy.DebugConsoleLog($"relocate failed!");
      return null;
    }
    return Pathfinding.Pathfinder.GetClearanceOffset(randomAvailableCell.Value, aiActor.Clearance) - bodyOffset;
  }

  /// <summary>Handle a yes / no dialogue for a player</summary>
  public static void HandleChoiceDialogue(this PlayerController interactor, string optionA, string optionB,
    Action<PlayerController> optionACallback, Action<PlayerController> optionBCallback, tk2dBaseSprite sprite = null)
  {
    interactor.StartCoroutine(HandleChoiceDialogue_CR(interactor, optionA, optionB, optionACallback, optionBCallback, sprite));

    IEnumerator HandleChoiceDialogue_CR(PlayerController interactor, string optionA, string optionB,
      Action<PlayerController> optionACallback, Action<PlayerController> optionBCallback, tk2dBaseSprite sprite)
    {
      if (sprite)
        SpriteOutlineManager.AddOutlineToSprite(sprite, Color.black);
      interactor.SetInputOverride("npcConversation");
      Pixelator.Instance.LerpToLetterbox(0.35f, 0.25f);
      Pixelator.Instance.DoFinalNonFadedLayer = true;
      GameUIRoot.Instance.ToggleLowerPanels(false, false, "conversation");
      GameUIRoot.Instance.HideCoreUI("conversation");
      Minimap.Instance.TemporarilyPreventMinimap = true;

      Vector2 screenBuffer = new Vector2(0.3f, 0.3f);
      CameraController mainCameraController = GameManager.Instance.MainCameraController;
      Vector2 minPos = CameraController.CameraToWorld(screenBuffer.x, screenBuffer.y);
      Vector2 maxPos = CameraController.CameraToWorld(1f - screenBuffer.x, 1f - screenBuffer.y);
      Vector2 deltaPos = maxPos - minPos;
      mainCameraController.SetManualControl(true);
      mainCameraController.OverridePosition = mainCameraController.transform.position;

      int selectedResponse = -1;
      GameUIRoot.Instance.DisplayPlayerConversationOptions(interactor, null, optionA, optionB);
      while (!GameUIRoot.Instance.GetPlayerConversationResponse(out selectedResponse))
        yield return null;
      if (selectedResponse == 0)
        optionACallback(interactor);
      else
        optionBCallback(interactor);

      if (sprite)
        SpriteOutlineManager.AddOutlineToSprite(sprite, Color.white);
      interactor.ClearInputOverride("npcConversation");
      Pixelator.Instance.LerpToLetterbox(0.5f, 0.25f);
      Pixelator.Instance.DoFinalNonFadedLayer = false;
      GameUIRoot.Instance.ToggleLowerPanels(true, false, "conversation");
      GameUIRoot.Instance.ShowCoreUI("conversation");
      Minimap.Instance.TemporarilyPreventMinimap = false;
      GameManager.Instance.MainCameraController.SetManualControl(false, true);

      yield break;
    }
  }

  /// <summary>Copy a material from one sprite definition to another</summary>
  public static void CopyMaterialFrom(this tk2dSpriteDefinition def, tk2dSpriteDefinition otherDef)
  {
    Texture oldTexture = def.material.mainTexture;
    // def.materialId = otherDef.materialId; // this line might be counterproductive and need to be commented out
    def.material = new Material(otherDef.material);
    def.material.mainTexture = oldTexture;
    def.materialInst = def.material;
  }

  /// <summary>Get a tk2dBaseSprite's current sprite definition's name</summary>
  public static string GetName(this tk2dBaseSprite sprite)
  {
    return sprite.collection.spriteDefinitions[sprite.spriteId].name;
  }

  /// <summary>Makes a sprite renderer truly unlit. WARNING: this function has not been proven to actually do anything useful, but I'm still experimenting.</summary>
  public static void MakeTrulyUnlit(this Renderer renderer)
  {
    renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
    renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
    renderer.receiveShadows = false;
    renderer.allowOcclusionWhenDynamic = false;
    renderer.probeAnchor = null;
    renderer.realtimeLightmapIndex = -1;

    Material mat = renderer.material;
    mat.DisableKeyword("BRIGHTNESS_CLAMP_ON");
    mat.EnableKeyword("BRIGHTNESS_CLAMP_OFF");
    mat.DisableKeyword("EMISSIVE_ON");
    mat.EnableKeyword("EMISSIVE_OFF");
    mat.DisableKeyword("TINTING_ON");
    mat.EnableKeyword("TINTING_OFF");
    mat.DisableKeyword("PALETTE_OFF");
    mat.EnableKeyword("PALETTE_ON");
  }

  /// <summary>Determines whether a projectile is grazeable by the player (used by Aimu Hakurie and Temerity)</summary>
  public static bool IsGrazeable(this Projectile p)
  {
    if (!p || !p.isActiveAndEnabled || !p.sprite || !p.sprite.renderer || !p.sprite.renderer.enabled || !p.collidesWithPlayer || p.Owner is PlayerController)
      return false;
    return true;
  }

  /// <summary>Forces a projectile to be able to collide with a player</summary>
  public static void ForceAllowPlayerCollisions(this Projectile p)
  {
    p.collidesWithPlayer = true;
    p.allowSelfShooting = true;
    if (p.specRigidbody is not SpeculativeRigidbody body)
      return;
    foreach (PixelCollider collider in body.PixelColliders)
      collider.CollisionLayerIgnoreOverride &= (~CollisionMask.LayerToMask(CollisionLayer.PlayerHitBox));
    foreach (PlayerController player in GameManager.Instance.AllPlayers)
    {
      if (!player || player.specRigidbody is not SpeculativeRigidbody playerBody)
        continue;
      body.DeregisterSpecificCollisionException(playerBody);
      playerBody.DeregisterSpecificCollisionException(body);
    }
    p.UpdateCollisionMask();
  }

  /// <summary>Forces a projectile to be able to collide with enemies</summary>
  public static void ForceAllowEnemyCollisions(this Projectile p)
  {
    p.collidesWithEnemies = true;
    p.allowSelfShooting = true;
    if (p.specRigidbody is not SpeculativeRigidbody body)
      return;
    foreach (PixelCollider collider in body.PixelColliders)
      collider.CollisionLayerIgnoreOverride &= (~CollisionMask.LayerToMask(CollisionLayer.EnemyHitBox));
    body.ClearSpecificCollisionExceptions();
    p.UpdateCollisionMask();
  }

  /// <summary>Set one or more tags on a pickup object</summary>
  public static T SetTags<T>(this T pickup, params string[] tags) where T : PickupObject
  {
    foreach (string tag in tags)
      pickup.SetTag(tag);
    return pickup;
  }
}
