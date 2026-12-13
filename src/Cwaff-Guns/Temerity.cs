namespace CwaffingTheGungy;

public class Temerity : GauntletGun
{
    public static string ItemName         = "Temerity";
    public static string ShortDescription = "For the Courageous";
    public static string LongDescription  = "Fires two projectiles that redirect towards nearby enemies after a short delay. Fires an additional projectile for each nearby enemy projectile, up to a maximum of 10 additional projectiles.";
    public static string Lore             = "A reward granted to a Gungeoneer who looked death in the eyes and laughed.";

    private const int _MAX_PROJECTILES = 12;

    private static readonly List<Projectile> _Projectiles = new();

    protected override GauntletPath Path => GauntletPath.TEMERITY;

    internal int _nearbyProjectiles = 0;

    public static void Init()
    {
        Lazy.SetupGun<Temerity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 1.0f, ammo: 900, shootFps: 20, reloadFps: 12,
            dynamicBarrelOffsets: true, fireAudio: "temerity_fire_sound", doesScreenShake: true)
          .InitSpecialProjectile<TemerityProjectile>(GunData.New(
            sprite: "temerity_projectile", clipSize: 6, cooldown: 0.375f, angleVariance: 24.0f, shootStyle: ShootStyle.Automatic, range: 9999f, speed: 28.0f, damage: 10.0f, customClip: true,
            sequenceStyle: ProjectileSequenceStyle.Ordered, shouldRotate: true, barrageSize: _MAX_PROJECTILES, percentSpeedVariance: new(-25f, 25f), hitEnemySound: "temerity_projectile_impact_sound"))
          .Assign(out Projectile proj);
    }

    public override bool IsModuleActive(ProjectileModule module)
    {
      if (this.gun.GunPlayerOwner() is not PlayerController player)
        return true;
      return (module.TrueSourceIndex(this.gun) - 1) <= this._nearbyProjectiles;
    }

    public override void Update()
    {
      base.Update();
      if (this.PlayerOwner is not PlayerController pc)
        return;
      UpdateGraze(pc);
      this.gun.SynchronizeReloadAcrossAllModules();
      this.gun.SynchronizeCooldownAcrossAllModules();
    }

    private void UpdateGraze(PlayerController pc)
    {
      const float RADIUS = 5f;
      const float RADIUS_SQR = RADIUS * RADIUS;

      this._nearbyProjectiles = 0;
      Vector2 ppos = pc.CenterPosition;
      for (int i = StaticReferenceManager.AllProjectiles.Count - 1; i >= 0; --i)
      {
        Projectile p = StaticReferenceManager.AllProjectiles[i];
        if (!p || !p.IsGrazeable())
          continue;
        Vector2 delta = p.SafeCenter - ppos;
        float sqrMag = delta.sqrMagnitude;
        if (sqrMag > RADIUS_SQR)
          continue;
        ++this._nearbyProjectiles;
      }
      // pc.gameObject.DrawDebugCircle(ppos, RADIUS, Color.magenta.WithAlpha(0.1f));
    }
}

public class TemerityProjectile : GauntletGunProjectile
{
  protected override GauntletPath Path => GauntletPath.TEMERITY;

  private const float _BASE_REDIRECT_DISTANCE = 4.0f;
  private const float _REDIRECT_VARIANCE = 1.0f;
  private const float _REDIRECT_MAX_DEVIATION = 30.0f;

  private float _redirectDistance = 0.0f;
  private bool _redirected = false;

  public override void Start()
  {
    base.Start();
    this._redirectDistance = _BASE_REDIRECT_DISTANCE + UnityEngine.Random.value * _REDIRECT_VARIANCE;
  }

  public override void Move()
  {
    if (this._redirected || this.m_distanceElapsed < this._redirectDistance)
    {
      base.Move();
      return;
    }
    this._redirected = true;
    if (Lazy.NearestEnemyWithinConeOfVision(
      start: base.SafeCenter, coneAngle: base.m_currentDirection.ToAngle(), maxDeviation: _REDIRECT_MAX_DEVIATION) is AIActor nearest)
    {
      base.SendInDirection(nearest.CenterPosition - base.SafeCenter, true);
      base.gameObject.Play("temerity_projectile_redirect_sound");
    }
    base.Move();
  }
}
