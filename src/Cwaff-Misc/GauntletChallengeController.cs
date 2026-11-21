namespace CwaffingTheGungy;

/* NOTE:
    - enemies apparently drop absurd amounts of casings if there aren't a lot of enemies on the floor
*/

/* TODO:
    - add proper loot pools to reward rooms
    - prevent enemies from dashing (alacrity) / projecting (duplicitiy) into walls
    - make temerity projectiles pierce invincibility (maybe)
    - prevent gun fairies, mimics, and wall mimics from spawning
    - better VFX for reward pedestals appearing / disappearing
    - add pulsing lights to gauntlet hub for each cleared path

    - add ability to take a gun from the main room to end gauntlet early, or continue along another path
    - design all the challenge rooms
    - design all the guns
    - figure out how to enter the gauntlet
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
  private int _challengesCompleted = 0;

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
    ++this._challengesCompleted;
  }

  public int NumRewardChoicesForCurrentPath() => this._challengesCompleted + 2;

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
}
