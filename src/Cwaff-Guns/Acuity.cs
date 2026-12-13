namespace CwaffingTheGungy;

public class Acuity : GauntletGun
{
    public static string ItemName         = "Acuity";
    public static string ShortDescription = "For the Wise";
    public static string LongDescription  = "Fires projectiles that freeze enemy bullets upon collision. Reloading causes all frozen projectiles to launch back at their respective owners with increased damage.";
    public static string Lore             = "A reward granted to a Gungeoneer who closed their eyes and saw everything.";

    protected override GauntletPath Path => GauntletPath.ACUITY;

    private List<AcuityStasis> _stasisProjectiles = new();

    public static void Init()
    {
        Lazy.SetupGun<Acuity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 1.0f, ammo: 480, shootFps: 20, reloadFps: 12,
            dynamicBarrelOffsets: true, fireAudio: "acuity_impact_sound")
          .AssignGun(out Gun gun)
          .InitSpecialProjectile<AcuityProjectile>(GunData.New(
            clipSize: 16, cooldown: 0.25f, angleVariance: 5.0f, shootStyle: ShootStyle.SemiAutomatic, range: 9999f, speed: 35.0f, damage: 10.0f, shouldRotate: true,
            collidesWithProjectiles: true, customClip: true));
    }

    public void AddStatisProjectile(AcuityStasis a)
    {
        this._stasisProjectiles.Add(a);
    }

    public bool HasCaptured(Projectile p)
    {
      return p.gameObject.GetComponent<AcuityStasis>();
    }

    public override void OnReloadPressed(PlayerController player, Gun gun, bool manualReload)
    {
        base.OnReloadPressed(player, gun, manualReload);
        ReleaseStasisProjectiles();
    }

    public override void OnReloadedPlayer(PlayerController owner, Gun gun)
    {
        base.OnReloadedPlayer(owner, gun);
        ReleaseStasisProjectiles();
    }

    private void ReleaseStasisProjectiles()
    {
      foreach (AcuityStasis a in this._stasisProjectiles)
        if (a)
          a.Unleash();
      this._stasisProjectiles.Clear();
    }

    public override void OnDroppedByPlayer(PlayerController player)
    {
        ReleaseStasisProjectiles();
        base.OnDroppedByPlayer(player);
    }

    public override void OnDestroy()
    {
        ReleaseStasisProjectiles();
        base.OnDestroy();
    }

    public override void OnSwitchedAwayFromThisGun()
    {
        ReleaseStasisProjectiles();
        base.OnSwitchedAwayFromThisGun();
    }
}

public class AcuityProjectile : GauntletGunProjectile
{
  protected override GauntletPath Path => GauntletPath.ACUITY;

  private Acuity _acuity = null;

  public override void Start()
  {
    base.Start();
    base.specRigidbody.OnPreRigidbodyCollision += this.OnProjPreCollision;
    if (this.Owner is not PlayerController player || player.GetGun<Acuity>() is not Acuity acuity)
      return;

    this._acuity = acuity;
  }

  private void OnProjPreCollision(SpeculativeRigidbody myRigidbody, PixelCollider myPixelCollider, SpeculativeRigidbody otherRigidbody, PixelCollider otherPixelCollider)
  {
    if (!otherRigidbody)
    {
      PhysicsEngine.SkipCollision = true;
      return;
    }
    if (otherRigidbody.gameObject.GetComponent<Projectile>() is not Projectile p)
      return;
    if (!this._acuity || (p.isActiveAndEnabled && p.m_owner is PlayerController) || this._acuity.HasCaptured(p))
    {
      PhysicsEngine.SkipCollision = true;
      return;
    }
    CaptureProjectile(p);
    PhysicsEngine.SkipCollision = true;
  }

  private void CaptureProjectile (Projectile p)
  {
    p.gameObject.GetOrAddComponent<AcuityStasis>().Setup(this._acuity);
    base.DieInAir();
  }
}

public class AcuityStasis : MonoBehaviour
{
    const float _ACUITY_SPEED = 60.0f;

    internal Projectile _proj = null;

    private bool _setup = false;
    private SpeculativeRigidbody _body = null;
    private AIActor _owner = null;
    private Acuity _acuity = null;
    private Shader _oldShader;
    private Material _mat;

    public void Setup(Acuity acuity)
    {
      if (this._setup)
        return;

      this._proj = base.gameObject.GetComponent<Projectile>();
      this._body = this._proj.specRigidbody;
      this._acuity = acuity;

      if (!this._body)
        return;

      this._body.CollideWithOthers = false;
      this._body.CollideWithTileMap = false;
      this._proj.RemoveBulletScriptControl();
      this._proj.SetSpeed(0.01f);
      this._owner = this._proj.Owner as AIActor;
      this._acuity.AddStatisProjectile(this);

      if (this._proj.sprite is tk2dBaseSprite sprite)
      {
        this._mat = sprite.renderer.material;
        this._oldShader = this._mat.shader;
        this._proj.ApplyGauntletGunProjectileEffects(GauntletPath.ACUITY);
      }
    }

    public void Unleash()
    {
      if (!this._proj || !this._body)
        return;

      Vector2 ppos = this._proj.SafeCenter;
      float angle;
      if (this._owner)
        angle = (this._owner.CenterPosition - ppos).ToAngle();
      else if (Lazy.NearestEnemy(ppos) is AIActor nearest)
        angle = (nearest.CenterPosition - ppos).ToAngle();
      else
        angle = Lazy.RandomAngle();
      this._proj.baseData.damage = 20.0f;
      this._proj.baseData.range = 9999f;
      this._proj.SendInDirection(angle.ToVector(), resetDistance: true);
      this._proj.SetSpeed(_ACUITY_SPEED);
      this._body.CollideWithOthers = true;
      this._body.CollideWithTileMap = true;
      this._proj.collidesWithProjectiles = true;
      this._proj.ForceAllowEnemyCollisions();
      this._proj.UpdateCollisionMask();
      this._body.OnPreRigidbodyCollision += this.OnPreRigidbodyCollision;
      this._body.OnCollision += this.OnCollision;
    }

    private void OnCollision(CollisionData data)
    {
      base.gameObject.Play("acuity_impact_sound");
    }

    private void OnPreRigidbodyCollision(SpeculativeRigidbody myRigidbody, PixelCollider myPixelCollider, SpeculativeRigidbody otherRigidbody, PixelCollider otherPixelCollider)
    {
      if (!otherRigidbody || otherRigidbody.gameObject.GetComponent<Projectile>() is not Projectile otherProj)
        return;
      if (this._acuity && otherProj.isActiveAndEnabled && !this._acuity.HasCaptured(otherProj) && otherProj.Owner is not PlayerController)
        otherProj.gameObject.GetOrAddComponent<AcuityStasis>().Setup(this._acuity);
      PhysicsEngine.SkipCollision = true;
    }

    private void DoCleanup()
    {
      if (this._mat)
        this._mat.shader = this._oldShader;
      if (this._body)
      {
        this._body.OnPreRigidbodyCollision -= this.OnPreRigidbodyCollision;
        this._body.OnCollision -= this.OnCollision;
      }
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
