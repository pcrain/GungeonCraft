namespace CwaffingTheGungy;

public class Tenacity : GauntletGun
{
    public static string ItemName         = "Tenacity";
    public static string ShortDescription = "";
    public static string LongDescription  = "";
    public static string Lore             = "";

    protected override GauntletPath Path => GauntletPath.TENACITY;

    public static void Init()
    {
        Lazy.SetupGun<Tenacity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 0.0f, ammo: 20, shootFps: 30, reloadFps: 12, dynamicBarrelOffsets: true)
          .AssignGun(out Gun gun)
          .InitSpecialProjectile<TenacityProjectile>(GunData.New(
            clipSize: -1, cooldown: 0.125f, angleVariance: 15.0f, shootStyle: ShootStyle.Automatic, range: 9999f, speed: 24.0f, damage: 8.0f,
            sequenceStyle: ProjectileSequenceStyle.Ordered, shouldRotate: true));
    }
}

public class TenacityProjectile : Projectile
{
  private static List<AIActor> _CandidateTargets = new();

  private bool _wasFree = false;
  private List<AIActor> _hitList = new(); // TODO: possibly pool this
  private SpeculativeRigidbody _body = null;
  private GameActor _target = null;

  public override void Start()
  {
    base.Start();
    this._wasFree = this.FiredForFree();
    this._body = base.specRigidbody;
    if (!this._body)
      return;

    base.BulletScriptSettings.surviveRigidbodyCollisions = true;
    this._body.OnCollision += OnActorCollision;
    this._target = Lazy.NearestEnemyWithinConeOfVision(base.SafeCenter, coneAngle: base.transform.right.XY().ToAngle(),
      maxDeviation: 20.0f, useNearestAngleInsteadOfDistance: false, includeInvulnerable: false);
  }

  public override void Move()
  {
    const float TRACKING_SPEED = 720.0f;

    if (!this._target || !this._body)
    {
      base.Move();
      return;
    }

    Vector3 delta = this._target.CenterPosition - base.SafeCenter;
    float f = (Mathf.Atan2(delta.y, delta.x) - Mathf.Atan2(this._body.Velocity.y, this._body.Velocity.x)) * 57.29578f;
    float zAngle = Mathf.Min(Mathf.Abs(f), TRACKING_SPEED * BraveTime.DeltaTime) * Mathf.Sign(f);
    base.transform.Rotate(0f, 0f, zAngle);
    this._body.Velocity = base.transform.right * baseData.speed;
    base.LastVelocity = base.specRigidbody.Velocity;
  }

  public override void OnRigidbodyCollision(CollisionData rigidbodyCollision)
  {
    float cachedForce = base.baseData.force;
    if (rigidbodyCollision.OtherRigidbody is SpeculativeRigidbody otherBody && otherBody.gameActor is PlayerController player && player)
      base.baseData.force = 0.0f; // don't apply knockback to players
    base.OnRigidbodyCollision(rigidbodyCollision);
    base.baseData.force = cachedForce;
  }

  private void OnActorCollision(CollisionData data)
  {
    if (data.OtherRigidbody is not SpeculativeRigidbody other || other.aiActor is not AIActor actor)
    {
      base.DieInAir();
      return;
    }

    this.ForceAllowPlayerCollisions();
    this._hitList.AddUnique(actor);
    this._body.RegisterSpecificCollisionException(other);
    this._target = RedirectToNewTarget();
    if (this._target)
      base.projectile.SendInDirection((this._target.CenterPosition - base.SafeCenter).normalized, resetDistance: true);
    else
      base.DieInAir();
  }

  private GameActor RedirectToNewTarget()
  {
    GameActor target = this.Owner;
    Vector2 pos = this.SafeCenter;
    RoomHandler room = pos.GetAbsoluteRoom();
    if (room == null)
      return target;

    _CandidateTargets.Clear();
    foreach (AIActor candidate in Lazy.GetAllNearbyEnemies(pos, ignoreWalls: false))
    {
      if (this._hitList.Contains(candidate))
        continue;
      _CandidateTargets.Add(candidate);
    }

    if (_CandidateTargets.Count > 0)
      target = _CandidateTargets.ChooseRandom();
    return target;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    if (this._wasFree || this.Owner is not PlayerController pc || pc.GetGun<Tenacity>() is not Tenacity tenacity)
      return;
    Gun gun = tenacity.gun;
    gun.GainAmmo(1);
    gun.ClipShotsRemaining = gun.CurrentAmmo;
  }
}
