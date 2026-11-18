namespace CwaffingTheGungy;

/* NOTE:
    - enemies apparently drop absurd amounts of casings if there aren't a lot of enemies on the floor
*/

/* TODO:
    - prevent enemies from dashing (alacrity) / projecting (duplicitiy) into walls
    - make temerity projectiles pierce invincibility (maybe)
    - prevent gun fairies, mimics, and wall mimics from spawning

    - design the reward rooms
      - choice of 2 items at the end of the first path, 3 for the 2nd, 4 for the 3rd, etc.
      - path's gun appears on pedestal after a reward is chosen
      - can choose to take a gun from the main room to end gauntlet early, or continue along another path
    - design all the challenge rooms
    - design all the guns
    - figure out how to enter the gauntlet
    - add pulsing lights to gauntlet hub for each cleared path
*/

public class GauntletChallengeController : MonoBehaviour
{
  public static GauntletChallengeController Instance {
    get {
      if (!_Instance)
        _Instance = new GameObject("GauntletChallengeControllerInstance").AddComponent<GauntletChallengeController>();
      return _Instance;
    }
  }

  public static bool HasInstance => Instance != null;

  public static GauntletPath ActiveChallenge {
    get {
      if (_Instance)
        return _Instance._activeChallenge;
      return GauntletPath.NONE;
    }
  }

  private static GauntletChallengeController _Instance;
  private static GameObject _TenaciousRevengeProjectile;
  private static Material _DexterityScreenMaterial = null;

  private const float FEROCITY_HEALTH_MULT = 3.0f;

  internal List<GauntletPedestal> _unpairedPedestals = new();
  private GauntletPath _activeChallenge = GauntletPath.NONE;

  public void BeginChallenge(GauntletPath challenge)
  {
    EndChallenge();
    this._activeChallenge = challenge;
    Lazy.DebugLog($"beginning gauntlet challenge {this._activeChallenge}");
    switch (this._activeChallenge)
    {
      case GauntletPath.FEROCITY:
      {
        AIActor.HealthModifier *= FEROCITY_HEALTH_MULT;
        break;
      }
      case GauntletPath.TENACITY:
      {
        for (int i = 0; i < GameManager.Instance.AllPlayers.Length; i++)
        {
          GameManager.Instance.AllPlayers[i].PostProcessProjectile -= DontMissYourShots;
          GameManager.Instance.AllPlayers[i].PostProcessProjectile += DontMissYourShots;
        }
        break;
      }
      case GauntletPath.DUPLICITY:
      {
        StaticReferenceManager.ProjectileAdded -= CheckFromDuplicitousOwner;
        StaticReferenceManager.ProjectileAdded += CheckFromDuplicitousOwner;
        CwaffEvents.OnBankBulletOwnerAssigned -= CheckFromDuplicitousOwner;
        CwaffEvents.OnBankBulletOwnerAssigned += CheckFromDuplicitousOwner;
        break;
      }
      case GauntletPath.ACUITY:
      {
        StaticReferenceManager.ProjectileAdded -= MakeEnemyProjectilesInvisible;
        StaticReferenceManager.ProjectileAdded += MakeEnemyProjectilesInvisible;
        CwaffEvents.OnBankBulletOwnerAssigned -= MakeEnemyProjectilesInvisible;
        CwaffEvents.OnBankBulletOwnerAssigned += MakeEnemyProjectilesInvisible;
        break;
      }
      case GauntletPath.TEMERITY:
      {
        StaticReferenceManager.ProjectileAdded -= MakeEnemyProjectilesStrong;
        StaticReferenceManager.ProjectileAdded += MakeEnemyProjectilesStrong;
        CwaffEvents.OnBankBulletOwnerAssigned -= MakeEnemyProjectilesStrong;
        CwaffEvents.OnBankBulletOwnerAssigned += MakeEnemyProjectilesStrong;
        break;
      }
      case GauntletPath.DEXTERITY:
      {
        if (_DexterityScreenMaterial == null)
        {
          _DexterityScreenMaterial = new Material(CwaffShaders.ScreenWiggleShader);
          _DexterityScreenMaterial.SetFloat("_FlipX", 1f);
          _DexterityScreenMaterial.SetFloat("_Amplitude", 0.0f);
          _DexterityScreenMaterial.SetFloat("_Tearing", 0.0f);
          _DexterityScreenMaterial.SetFloat("_Distortion", 0.0f);
        }
        // Pixelator.Instance.RegisterAdditionalRenderPass(_DexterityScreenMaterial);
        for (int i = 0; i < GameManager.Instance.AllPlayers.Length; i++)
        {
          GameManager.Instance.AllPlayers[i].OnEnteredCombat -= DextrousShadow.Create;
          GameManager.Instance.AllPlayers[i].OnEnteredCombat += DextrousShadow.Create;
        }
        break;
      }
      default:
      {
        Lazy.DebugWarn("attempted to initiate an unknown gauntlet challenge, whoops");
        break;
      }
    }
  }

  public void EndChallenge()
  {
    if (this._activeChallenge == GauntletPath.NONE)
      return;
    Lazy.DebugLog($"ending gauntlet challenge {this._activeChallenge}");
    switch (this._activeChallenge)
    {
      case GauntletPath.FEROCITY:
      {
        AIActor.HealthModifier /= FEROCITY_HEALTH_MULT;
        break;
      }
      case GauntletPath.TENACITY:
      {
        for (int i = 0; i < GameManager.Instance.AllPlayers.Length; i++)
          GameManager.Instance.AllPlayers[i].PostProcessProjectile -= DontMissYourShots;
        break;
      }
      case GauntletPath.DUPLICITY:
      {
        StaticReferenceManager.ProjectileAdded -= CheckFromDuplicitousOwner;
        CwaffEvents.OnBankBulletOwnerAssigned -= CheckFromDuplicitousOwner;
        break;
      }
      case GauntletPath.ACUITY:
      {
        StaticReferenceManager.ProjectileAdded -= MakeEnemyProjectilesInvisible;
        CwaffEvents.OnBankBulletOwnerAssigned -= MakeEnemyProjectilesInvisible;
        break;
      }
      case GauntletPath.TEMERITY:
      {
        StaticReferenceManager.ProjectileAdded -= MakeEnemyProjectilesStrong;
        CwaffEvents.OnBankBulletOwnerAssigned -= MakeEnemyProjectilesStrong;
        break;
      }
      case GauntletPath.DEXTERITY:
      {
        // Pixelator.Instance.DeregisterAdditionalRenderPass(_DexterityScreenMaterial);
        for (int i = 0; i < GameManager.Instance.AllPlayers.Length; i++)
          GameManager.Instance.AllPlayers[i].OnEnteredCombat -= DextrousShadow.Create;
        break;
      }
      default:
      {
        break;
      }
    }
    this._activeChallenge = GauntletPath.NONE;
  }

  internal static int DetermineGunForEnemy(AIActor enemy)
  {
    // return HeckedMode.HeckedModeGunWhiteList[UnityEngine.Random.Range(HeckedMode._FirstVeryStrongGun, HeckedMode._FirstFairGun)];
    return HeckedMode.HeckedModeGunWhiteList[UnityEngine.Random.Range(HeckedMode._FirstFairGun, HeckedMode._FirstWeakGun)];
  }

  private static void CheckFromDuplicitousOwner(Projectile p)
  {
    if (p && p.isActiveAndEnabled && p.Owner && p.Owner.gameObject.GetComponent<DuplicitousEnemy>())
      p.StopCollidingWithPlayers(); // BUG: an earlier version of the above check caused a Null Deref for a GiGi once, keep an eye on it
  }

  private bool CellIsValid(IntVector2 cellPos)
  {
    if (!GameManager.Instance.Dungeon.data.CheckInBoundsAndValid(cellPos))
      return false;
    CellData cellData = GameManager.Instance.Dungeon.data[cellPos];
    if (cellData != null && cellData.parentRoom != null && cellData.parentRoom.GetActiveEnemiesCount(RoomHandler.ActiveEnemyType.RoomClear) == 0)
      return false;
    if (cellData != null && cellData.type == CellType.FLOOR && cellData.IsPassable && cellData.parentRoom == GameManager.Instance.BestActivePlayer.CurrentRoom && !cellData.isExitCell)
      return true;
    return false;
  }

  private void DontMissYourShots(Projectile proj, float unused)
  {
    if (proj && proj.Owner is PlayerController && !proj.SpawnedFromNonChallengeItem && !proj.TreatedAsNonProjectileForChallenge && !(proj is InstantDamageOneEnemyProjectile) && !(proj is InstantlyDamageAllProjectile))
      if (proj.specRigidbody is SpeculativeRigidbody body)
        body.OnTileCollision += SeriouslyDontMiss;
  }

  private void SeriouslyDontMiss(CollisionData tileCollision)
  {
    const float SPREAD = 45f;

    if (!this || tileCollision.MyRigidbody is not SpeculativeRigidbody body || body.projectile is not Projectile proj)
      return;
    if (proj.HasImpactedEnemy || proj.HasDiedInAir)
      return;
    if (proj.Owner is not PlayerController pc || !pc.IsInCombat)
      return;

    float baseSpeed = proj.baseData.speed;
    Vector2 spawnPoint = tileCollision.Contact;
    float angleToPlayer = (pc.CenterPosition - spawnPoint).ToAngle();
    if (!Lazy.DeterminePerfectAngleToShootAt(spawnPoint, pc.CenterPosition, pc.Velocity.ZeroIfNan(), baseSpeed, out float perfectAngle, out float timeToReachPlayer, adjustForTurboMode: false))
      perfectAngle = angleToPlayer;
    int projectilesToSpawn = 1 + Mathf.FloorToInt(proj.baseData.damage * 0.1f); // spawns 2 extra projectiles for every 10 damage the projectiles does
    float gap = SPREAD / projectilesToSpawn;
    for (int i = 0; i < projectilesToSpawn; ++i)
      for (int j = 0; j <= Mathf.Min(i, 1); ++j)
      {
        float angle = (perfectAngle + ((gap * i) * ((j == 0) ? 1 : -1))).Clamp360();
        Projectile newProj = SpawnManager.SpawnProjectile(_TenaciousRevengeProjectile, spawnPoint, Quaternion.Euler(0f, 0f, angle)).GetComponent<Projectile>();
        newProj.SetSpeed(Mathf.Clamp(baseSpeed, 20.0f, 100.0f));
        newProj.IgnoreTileCollisionsFor(0.25f);
      }
    proj.DieInAir(false, false, false, true);
  }

  private void MakeEnemyProjectilesInvisible(Projectile p)
  {
    if (p && p.Owner is not PlayerController)
      p.gameObject.GetOrAddComponent<EnemyProjectileHider>();
  }

  private void MakeEnemyProjectilesStrong(Projectile p)
  {
    if (p && p.Owner is not PlayerController)
      p.gameObject.GetOrAddComponent<EnemyProjectileTemerifier>();
  }

  private void Start()
  {
    if (!_TenaciousRevengeProjectile)
      _TenaciousRevengeProjectile = EnemyDatabase.GetOrLoadByGuid(Enemies.RedShotgunKin).bulletBank.GetBullet("default").BulletObject;
    if (_Instance == null)
      _Instance = this;
    else if (_Instance != this)
    {
      Lazy.DebugWarn("attempted to create a GauntletChallengeController while one was already active, whoops");
      UnityEngine.Object.Destroy(base.gameObject);
      return;
    }
  }

  private void Update()
  {

  }

  private void OnDestroy()
  {
    EndChallenge();
  }

  private class EnemyProjectileHider : MonoBehaviour
  {
    private const float _HIDE_TIME = 0.35f;

    private Projectile _proj;
    private tk2dBaseSprite _sprite;
    private Shader _oldShader;
    private Material _mat;
    private float _timer;

    private void Start()
    {
      this._proj = base.gameObject.GetComponent<Projectile>();
      if (!this._proj)
      {
        UnityEngine.Object.Destroy(this);
        return;
      }
      this._timer = _HIDE_TIME;
      this._sprite = this._proj.sprite;
      if (this._sprite)
      {
        this._sprite.usesOverrideMaterial = true;
        this._mat = this._sprite.renderer.material;
        this._oldShader = this._mat.shader;
        this._mat.shader = ShaderCache.Acquire("Brave/Internal/SimpleAlphaFadeUnlit");
        // this._mat.SetFloat(CwaffVFX._EmissivePowerId, 1.0f);
        this._mat.SetFloat(CwaffVFX._FadeId, 1.0f);
      }
    }

    private void Update()
    {
      this._timer -= BraveTime.DeltaTime;
      if (this._timer < 0)
        this._timer = 0.0f;
      this._mat.SetFloat(CwaffVFX._FadeId, this._timer / _HIDE_TIME);
    }

    private void DoCleanup()
    {
      if (this._mat)
        this._mat.shader = this._oldShader;
    }

    private void OnDisable()
    {
      DoCleanup();
      UnityEngine.Object.Destroy(this);
    }

    private void OnDestroy()
    {
      DoCleanup();
    }
  }

  private class EnemyProjectileTemerifier : MonoBehaviour
  {
    private Projectile _proj;
    private tk2dBaseSprite _sprite;
    private Shader _oldShader;
    private Material _mat;

    private void Start()
    {
      this._proj = base.gameObject.GetComponent<Projectile>();
      if (!this._proj)
      {
        UnityEngine.Object.Destroy(this);
        return;
      }
      this._sprite = this._proj.sprite;
      if (this._sprite)
      {
        this._sprite.usesOverrideMaterial = true;
        this._mat = this._sprite.renderer.material;
        this._oldShader = this._mat.shader;
        this._mat.shader = CwaffShaders.GauntletStrongBulletShader;
      }
    }

    private void Update()
    {
      if (this._mat && this._mat.shader != CwaffShaders.GauntletStrongBulletShader)
        this._mat.shader = CwaffShaders.GauntletStrongBulletShader;
    }

    private void DoCleanup()
    {
      if (this._mat)
        this._mat.shader = this._oldShader;
    }

    private void OnDisable()
    {
      DoCleanup();
      UnityEngine.Object.Destroy(this);
    }

    private void OnDestroy()
    {
      DoCleanup();
    }
  }
}

public class DuplicitousEnemy : MonoBehaviour
{
  private AIActor _original;
  private HealthHaver _originalHH;
  private AIActor _enemy;
  private bool _setup;

  public void Setup(AIActor original)
  {
    if (this._setup)
      return;
    this._original = original;
    this._originalHH = original.healthHaver;
    this._setup = true;
    this._enemy = base.gameObject.GetComponent<AIActor>();
    if (!this._enemy)
      return;
    this._enemy.IgnoreForRoomClear = true;
    if (this._enemy.specRigidbody)
      this._enemy.specRigidbody.AddCollisionLayerIgnoreOverride(CollisionMask.LayerToMask(CollisionLayer.Projectile));
  }

  private void Update()
  {
    if (!this._setup)
      return;
    if (GameManager.Instance.BestActivePlayer.IsInCombat && this._original.healthHaver && this._original.healthHaver.IsAlive)
      return;
    if (this._enemy.sprite)
      this._enemy.sprite.DuplicateInWorldAsMesh(optionalPalette: this._enemy.optionalPalette).Dissipate(time: 1.5f, amplitudeEnd: 5f, progressive: true);
    if (this._enemy.healthHaver)
      this._enemy.healthHaver.vulnerable = false;
    this._enemy.EraseFromExistence(suppressDeathSounds: true);
    UnityEngine.Object.Destroy(this);
  }
}

public class AlacritousEnemy : MonoBehaviour
{
  private AIActor _enemy;
  private HealthHaver _hh;
  private bool _setup;
  private float _relocateHealth;
  private bool _didRelocate;

  public void Setup()
  {
    if (this._setup)
      return;
    this._enemy = base.gameObject.GetComponent<AIActor>();
    this._hh = this._enemy.healthHaver;
    if (!this._hh)
    {
      UnityEngine.Object.Destroy(this);
      return;
    }
    this._setup = true;
    this._relocateHealth = 0.5f * this._hh.currentHealth;
  }

  private void Update()
  {
    const float SAFE_DIST_SQR = 16.0f;
    if (!this._setup || this._didRelocate || this._hh.currentHealth > this._relocateHealth || this._hh.IsDead || this._enemy.IsGone)
      return;
    if (this._enemy.sprite is not tk2dSprite sprite || this._enemy.specRigidbody is not SpeculativeRigidbody body)
      return;
    this._didRelocate = true;
    Vector2 oldPosition = base.transform.position;
    RoomHandler room = oldPosition.GetAbsoluteRoom();
    if (room == null)
      return; // shouldn't happen, but you never know
    Vector2 playerPos = GameManager.Instance.BestActivePlayer.CenterPosition;
    Vector2 newPosition = oldPosition;
    for (int i = 0; i < 10; i++)
    {
      if ((newPosition - oldPosition).sqrMagnitude > SAFE_DIST_SQR && (newPosition - playerPos).sqrMagnitude > SAFE_DIST_SQR)
        break;
      newPosition = room.GetRandomVisibleClearSpot(2, 2).ToVector2();
    }
    Vector2 spritePosition = sprite.WorldBottomCenter;
    Vector2 newSpritePosition = spritePosition + (newPosition - oldPosition);
    sprite.DuplicitousAfterImageTrail(spritePosition, newSpritePosition, optionalPalette: this._enemy.optionalPalette);
    body.Position = new Position(newPosition);
    body.CorrectForWalls();
    base.gameObject.Play("alacritous_dash");
  }
}

public class DextrousShadow : MonoBehaviour
{
  private const float _FPS            = 60f;
  private const float _STEP           = 1f / _FPS;
  private const float _DELAY          = 2.0f;
  private const float _NUM_STEPS      = _FPS * _DELAY;
  private const float _SHOT_TIMER     = 0.6f;
  private const float _SHOT_SPEED     = 12.0f;
  private const float _FADE_TIME      = 1.0f;
  private const float _FADE_STEPS     = _FADE_TIME * _FPS;
  private const float _SPAWN_SQR_DIST = 16.0f;

  private static List<DextrousShadow> _ExtantShadows = new();
  private static GameObject _Projectile              = null;

  private bool _visible                = false;
  private PlayerController _target     = null;
  private tk2dSprite _sprite           = null;
  private tk2dSpriteAnimator _animator = null;
  private List<Vector2> _positions     = null;
  private int _step                    = 0;
  private float _nextTime              = 0.0f;
  private Vector2 _lastPos             = default;
  private float _nextShot              = 0.0f;
  private Material _mat                = null;

  public static void Create()
  {
    if (_Projectile == null)
      _Projectile = EnemyDatabase.GetOrLoadByGuid(Enemies.RedShotgunKin).bulletBank.GetBullet("default").BulletObject;
    for (int i = 0; i < GameManager.Instance.AllPlayers.Length; i++)
      Create(GameManager.Instance.AllPlayers[i]);
  }

  public static void Create(PlayerController target)
  {
    GauntletChallengeController.Instance.StartCoroutine(CreateIE(target));

    static IEnumerator CreateIE(PlayerController target)
    {
        if (!target || target.IsGhost || target.healthHaver is not HealthHaver hh || hh.IsDead)
          yield break;

        foreach (DextrousShadow extantShadow in _ExtantShadows)
          if (extantShadow._target == target)
            yield break; // already have a shadow

        // wait for the player to get sufficiently far from the entrance before spawning in
        Vector2 enterPos = target.CenterPosition;
        while (true)
        {
          if (!target || target.IsGhost || !hh || hh.IsDead)
            yield break;
          if ((target.CenterPosition - enterPos).sqrMagnitude >= _SPAWN_SQR_DIST)
          {
            Lazy.DebugConsoleLog($"sufficiently far");
            break;
          }
          yield return null;
        }

        float now = BraveTime.ScaledTimeSinceStartup;
        DextrousShadow shadow = new GameObject("dextrous shadow").AddComponent<DextrousShadow>();
        shadow._target = target;
        shadow._positions = new List<Vector2>((int)_NUM_STEPS);
        shadow._nextTime = now + _STEP;
        shadow._sprite = shadow.gameObject.AddComponent<tk2dSprite>();
        shadow._sprite.SetSprite(target.sprite.collection, target.sprite.spriteId);
        // shadow._sprite.renderer.enabled = false;
        shadow._animator = shadow.gameObject.AddComponent<tk2dSpriteAnimator>();
        shadow._animator.sprite = shadow._sprite;
        shadow._animator.Library = shadow.gameObject.AddComponent<tk2dSpriteAnimation>();
        shadow._animator.Library.clips = target.spriteAnimator.Library.clips;
        shadow._animator.playAutomatically = true;
        shadow._sprite.ApplyGauntletShaderInternal();
        shadow._nextShot = now + _SHOT_TIMER;
        Material mat = shadow._mat = shadow._sprite.renderer.material;
        mat.SetFloat("_Visible", 0.0f);
        mat.SetFloat("_OverlayVisibility", 0.5f);
        mat.SetFloat("_Fade", 0.0f);
        shadow.gameObject.SetLayerRecursively(LayerMask.NameToLayer("BG_Critical"));
        _ExtantShadows.Add(shadow);

    }

  }

  private void OnDestroy()
  {
    _ExtantShadows.Remove(this);
  }

  private void ShadowStep()
  {
    int prevStep = this._step;
    this._step = (this._step + 1) % (int)_NUM_STEPS;
    this._nextTime += _STEP;
    Vector2 targetPos = this._target.sprite.WorldBottomCenter;

    int numSteps = this._positions.Count;
    if (numSteps <= prevStep)
    {
      int stepsToGo = (int)_NUM_STEPS - numSteps;
      if (stepsToGo <= (int)_FADE_STEPS)
      {
        float alpha = 1f - (stepsToGo / _FADE_STEPS);
        float amp = 0.25f * Ease.InQuad((1f - alpha));
        this._mat.SetFloat("_Fade", alpha);
        this._sprite.PlaceAtRotatedPositionByAnchor(this._positions[0] + new Vector2(amp * Mathf.Sin(100f * BraveTime.ScaledTimeSinceStartup), 0.0f), Anchor.LowerCenter);
      }
      this._positions.Add(targetPos);
      return;
    }

    if (!this._visible)
    {
      this._visible = true;
      this._mat.SetFloat("_Fade", 1.0f);
    }

    Vector2 newPos = this._positions[prevStep];

    float angleToPlayer = (targetPos - base.transform.position.XY()).ToAngle();
    bool moved = this._lastPos != newPos;
    string anim = GetShadowAnimationName(moved, angleToPlayer);
    this._sprite.FlipX = Mathf.Abs(angleToPlayer.Clamp180()) > 90f;
    this._animator.PlayIfNotPlaying(anim);
    this._sprite.PlaceAtRotatedPositionByAnchor(newPos, Anchor.LowerCenter);
    this._lastPos = newPos;
    this._positions[prevStep] = targetPos;
  }

  private void Update()
  {
    if (!this._target || !this._target.IsInCombat || this._target.healthHaver is not HealthHaver hh || !hh.IsAlive || this._target.IsGhost || !this._target.sprite)
    {
      UnityEngine.Object.Destroy(base.gameObject);
      return;
    }

    float now = BraveTime.ScaledTimeSinceStartup;
    while (now > this._nextTime)
      ShadowStep();
    if (!this._visible || !this._sprite)
      return;

    // make movement a bit less jittery
    float smooth = 1f - ((this._nextTime - now) / _STEP);
    this._sprite.PlaceAtRotatedPositionByAnchor(Vector2.Lerp(this._lastPos, this._positions[this._step], smooth), Anchor.LowerCenter);

    // collide with player if they're close enough // NOTE: disabled for now because it's more annoying than it needs to be
    // if (targetDelta.sqrMagnitude < 0.5f)
    //   hh.ApplyDamage(0.5f, Vector2.zero, "Dextrous Shadow", damageTypes: CoreDamageTypes.None, damageCategory: DamageCategory.Unstoppable,
    //     ignoreInvulnerabilityFrames: true);

    // shoot the player depending on the shot clock
    if (now >= this._nextShot)
    {
      this._nextShot = now + _SHOT_TIMER;
      if (!Lazy.DeterminePerfectAngleToShootAt(this._sprite.WorldCenter, this._target.sprite.WorldCenter, this._target.Velocity.ZeroIfNan(), _SHOT_SPEED, out float perfectAngle, out float t, adjustForTurboMode: true))
      {
        Vector2 targetDelta = this._target.sprite.WorldBottomCenter - this._sprite.WorldBottomCenter;
        perfectAngle = targetDelta.ToAngle();
      }
      Projectile newProj = SpawnManager.SpawnProjectile(_Projectile, this._sprite.WorldCenter, perfectAngle.EulerZ()).GetComponent<Projectile>();
      newProj.SetSpeed(_SHOT_SPEED);
      newProj.IgnoreTileCollisionsFor(0.25f);
    }
  }

  private static string GetShadowAnimationName(bool moved, float gunAngle)
  {
    string animName = string.Empty;
    float num = 155f;
    float num2 = 25f;
    float num3 = 120f;
    float num4 = 60f;
    float num5 = -60f;
    float num6 = -120f;
    bool facingUp = gunAngle <= num && gunAngle >= num2;
    if (!moved)
    {
      if (facingUp)
      {
        if (gunAngle < num3 && gunAngle >= num4)
          animName = "idle_backward";
        else
          animName = "idle_bw";
      }
      else if (gunAngle <= num5 && gunAngle >= num6)
        animName = "idle_forward";
      else
        animName = "idle";
    }
    else if (facingUp)
    {
      animName = "run_right_bw";
      if (gunAngle < num3 && gunAngle >= num4)
        animName = "run_up";
    }
    else
    {
      animName = "run_right";
      if (gunAngle <= num5 && gunAngle >= num6)
        animName = "run_down";
    }
    return animName;
  }
}

[HarmonyPatch]
internal static class GauntletChallengeControllerPatches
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
    if (__instance.healthHaver is not HealthHaver hh || hh.IsBoss || hh.IsSubboss)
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
      cursor.CallPrivate(typeof(GauntletChallengeControllerPatches), nameof(CheckUndodgeableProjectile));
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
    for (int i = 0; i < NUM_COPIES; ++i)
    {
      IntVector2 bestSpawnLocation = room.GetRandomVisibleClearSpot(2, 2);
      AIActor clone = AIActor.Spawn(
          prefabActor     : EnemyDatabase.GetOrLoadByGuid(actor.EnemyGuid),
          position        : bestSpawnLocation,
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
