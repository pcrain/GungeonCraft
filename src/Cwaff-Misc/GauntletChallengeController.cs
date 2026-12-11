namespace CwaffingTheGungy;

/* TODO:
    - fix shaders on, e.g., duplicitous player clones

    - design loot pools for challenge paths
    - design grand loot pool

    - design all the guns and add them as pedestal rewards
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
  public static GauntletPath ActiveChallenge => _Instance ? _Instance._activeChallenge : GauntletPath.NONE;
  public static RoomHandler TreasureRoom = null;

  private static GauntletChallengeController _Instance;
  private static GameObject _TenaciousRevengeProjectile;
  private static Material _DexterityScreenMaterial = null;

  internal const string _GAUNTLET_WARP_REASON = "gauntlet_warp";
  private const float FEROCITY_HEALTH_MULT = 4.0f;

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
          GameManager.Instance.AllPlayers[i].PostProcessBeamTick -= DontMissYourBeams;
          GameManager.Instance.AllPlayers[i].PostProcessBeamTick += DontMissYourBeams;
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
        {
          GameManager.Instance.AllPlayers[i].PostProcessProjectile -= DontMissYourShots;
          GameManager.Instance.AllPlayers[i].PostProcessBeamTick -= DontMissYourBeams;
        }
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
    if (this._challengesCompleted == 7)
      OpenTreasureRoom();
  }

  public static void OpenTreasureRoom()
  {
    if (TreasureRoom == null || TreasureRoom.secretRoomManager == null)
      return;

    // open the entrance
    TreasureRoom.secretRoomManager.OpenDoor();

    // spawn the rainbow chest
    Chest rainbowChest = Alexandria.ChestAPI.ChestUtility.SpawnChestEasy(TreasureRoom.area.Center.ToIntVector2() + new IntVector2(-1, 0), Alexandria.ChestAPI.ChestUtility.ChestTier.RAINBOW,
      locked: false, mimic: ThreeStateValue.FORCENO, fused: ThreeStateValue.FORCENO);
    rainbowChest.transform.position += new Vector3(-0.5f + 0.0625f, 0.0f, 0.0f); // center it nicely
    rainbowChest.transform.position = rainbowChest.transform.position.Quantize(C.PIXEL_SIZE);

    // spawn some nice godrays
    GameObject godRayPrefab = RoomFactory.GetGameObjectFromBundles("godray_placeable");
    for (int i = 0; i < 9; ++i)
      UnityEngine.Object.Instantiate(godRayPrefab, TreasureRoom.area.Center + new Vector2(-4.0f, -36.0f + 4.0f * i), Quaternion.identity);

    // spawn the path to the room
    for (int i = -1; i <= 1; ++i)
    {
      Material connectorMat = GauntletPedestal.SetUpConnector(origin: TreasureRoom.area.Center + new Vector2(i * 0.5f, -37.0f),
        pixelLength: C.PIXELS_PER_TILE * 17.0f, pixelWidth: 8.0f, angle: 90f, color: Color.white).renderer.material;
      connectorMat.SetFloat("_StrobeInterval", 0.5f);
      connectorMat.SetFloat("_StrobeSpacing", 1.0f);
      connectorMat.SetFloat("_StrobeWidth", 0.25f);
    }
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

  private void DontMissYourBeams(BeamController controller, SpeculativeRigidbody rigidbody, float arg3)
  {
      // throw new NotImplementedException();
  }

  private void SeriouslyDontMiss(CollisionData tileCollision)
  {
    if (!this || tileCollision.MyRigidbody is not SpeculativeRigidbody body || body.projectile is not Projectile proj)
      return;
    if (proj.HasImpactedEnemy || proj.HasDiedInAir)
      return;
    if (proj.Owner is not PlayerController pc || !pc.IsInCombat)
      return;

    // don't adjust for turbo mode in this version since the projectile already exists
    SpawnTenaciousProjectile(pc, tileCollision.Contact, proj.baseData.speed, proj.baseData.damage, adjustForTurboMode: false);
    proj.DieInAir(false, false, false, true);
  }

  public static void SpawnTenaciousProjectile(PlayerController pc, Vector2 spawnPoint, float baseSpeed, float damage, bool adjustForTurboMode)
  {
    const float SPREAD = 45f;

    float speed = Mathf.Clamp(baseSpeed, 20.0f, 50.0f);
    float angleToPlayer = (pc.CenterPosition - spawnPoint).ToAngle();
    if (!Lazy.DeterminePerfectAngleToShootAt(spawnPoint, pc.CenterPosition, pc.Velocity.ZeroIfNan(), speed, out float perfectAngle, out float timeToReachPlayer, adjustForTurboMode: adjustForTurboMode))
      perfectAngle = angleToPlayer;
    int projectilesToSpawn = 1 + Mathf.FloorToInt(damage * 0.1f); // spawns 2 extra projectiles for every 10 damage the projectiles does
    float gap = SPREAD / projectilesToSpawn;
    for (int i = 0; i < projectilesToSpawn; ++i)
      for (int j = 0; j <= Mathf.Min(i, 1); ++j)
      {
        float angle = (perfectAngle + ((gap * i) * ((j == 0) ? 1 : -1))).Clamp360();
        Projectile newProj = SpawnManager.SpawnProjectile(_TenaciousRevengeProjectile, spawnPoint, Quaternion.Euler(0f, 0f, angle)).GetComponent<Projectile>();
        newProj.SetSpeed(speed);
        newProj.IgnoreTileCollisionsFor(0.05f);
      }
    pc.gameObject.Play("tenacious_projectile_spawn_sound");
  }

  private void MakeEnemyProjectilesInvisible(Projectile p)
  {
    if (p && p.Owner is not PlayerController)
      p.gameObject.GetOrAddComponent<EnemyProjectileAcuifier>();
  }

  private void MakeEnemyProjectilesStrong(Projectile p)
  {
    if (p && p.Owner is not PlayerController)
      p.gameObject.GetOrAddComponent<EnemyProjectileTemerifier>();
  }

  private void Start()
  {
    if (!_TenaciousRevengeProjectile)
    {
      _TenaciousRevengeProjectile = Lazy.SetUpNewEnemyBagelProjectile(
        basePrefab: EnemyDatabase.GetOrLoadByGuid(Enemies.RedShotgunKin).bulletBank.GetBullet("default").BulletObject,
        newSpriteName: "temerous_revenge_projectile");
    }
    foreach (GauntletPathData gpd in GauntletPathData.Data)
      gpd.ResolveLootPool();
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
}
