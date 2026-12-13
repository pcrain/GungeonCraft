namespace CwaffingTheGungy;

public class Alacrity : GauntletGun
{
    public static string ItemName         = "Alacrity";
    public static string ShortDescription = "For the Nimble";
    public static string LongDescription  = "Fires fast projectiles. Charged shots cause the user to instantly blink to a nearby position in their current movement direction, firing several projectiles in their current aim direction along the way. Longer charges result in farther blinks and more projectiles.";
    public static string Lore             = "A reward granted to a Gungeoneer who laid waste to those who made haste.";

    private const int _MAX_PROJECTILES = 10;
    private const float _CHARGE_PER_PROJECTILE = 0.2f;
    private const float _DASH_LEN_PER_PROJ = 0.8f;

    private static readonly List<Projectile> _Projectiles = new();

    protected override GauntletPath Path => GauntletPath.ALACRITY;

    private Vector2 _dashStartPos   = default;
    private Vector2 _dashEndPos     = default;
    private Vector2 _dashDelta      = default;
    private Vector2 _firstProjPos   = default;
    private int _chargedProjectiles = 0;
    private tk2dSprite _dashIndicator = null;

    public static void Init()
    {
        Lazy.SetupGun<Alacrity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 1.0f, ammo: 900, shootFps: 20, reloadFps: 12,
            dynamicBarrelOffsets: true, attacksThroughWalls: true)
          .AssignGun(out Gun gun)
          .InitSpecialProjectile<AlacrityProjectile>(GunData.New(
            sprite: "alacrity_projectile", clipSize: 10, cooldown: 0.25f, angleVariance: 5.0f, shootStyle: ShootStyle.Charged, range: 9999f, speed: 100.0f,
            sequenceStyle: ProjectileSequenceStyle.Ordered, barrageSize: _MAX_PROJECTILES, shouldRotate: true, customClip: true, damage: 11.5f))
          .Assign(out Projectile p);

        for (int i = 0; i < _MAX_PROJECTILES; i++)
        {
            _Projectiles.Add(p.Clone(GunData.New()).Attach<AlacrityProjectile>(p => { p.index = i; }));
            ProjectileModule imod = gun.RawSourceVolley.projectiles[i];
            imod.projectiles.Clear();
            imod.chargeProjectiles = new();
            imod.triggerCooldownForAnyChargeAmount = true;
            for (int j = 0; j <= i; ++j)
            {
                gun.RawSourceVolley.projectiles[j].chargeProjectiles.Add(new ProjectileModule.ChargeProjectile {
                    Projectile = _Projectiles[j],
                    ChargeTime = _CHARGE_PER_PROJECTILE * i,
                });
            }
        }
    }

    public override void PostProcessProjectile(Projectile projectile)
    {
      base.PostProcessProjectile(projectile);
      if (projectile is not AlacrityProjectile ap)
        return;
      projectile.specRigidbody.Reinitialize();
      if (ap.index == 0)
      {
        this._firstProjPos = projectile.specRigidbody.UnitCenter;
        DoAlacritousBlink();
      }
      else
      {
        projectile.specRigidbody.Position = new Position(this._firstProjPos + GetProjectileOffset(ap.index));
      }
    }

    public override void Update()
    {
      base.Update();
      if (this.PlayerOwner is not PlayerController pc)
        return;
      UpdateDashTarget(pc);
      this.gun.SynchronizeReloadAcrossAllModules();
    }

    private void UpdateDashTarget(PlayerController pc)
    {
      if (!this.gun.IsCharging)
      {

        if (this._dashIndicator)
          this._dashIndicator.renderer.enabled = false;
        return;
      }

      this._chargedProjectiles = this.gun.GetChargeLevel();
      if (this._chargedProjectiles < 1)
        return;

      this._dashStartPos = pc.specRigidbody.UnitBottomCenter;
      float dashLength = _DASH_LEN_PER_PROJ * this._chargedProjectiles;
      Vector2 dashDir = pc.NonZeroLastCommandedDirection.normalized;
      Vector2 playerBodyOffset = pc.transform.position.XY() - pc.specRigidbody.UnitCenter;
      this._dashEndPos = this._dashStartPos + dashLength * dashDir;
      this._dashDelta = this._dashEndPos - this._dashStartPos;
      while (!pc.CanBlinkToPoint(this._dashEndPos, playerBodyOffset))
      {
        this._dashEndPos -= dashDir;
        this._dashDelta = this._dashEndPos - this._dashStartPos;
        if (this._dashDelta.sqrMagnitude <= 1.0f)
        {
          this._dashEndPos = this._dashStartPos;
          if (this._dashIndicator)
            this._dashIndicator.renderer.enabled = false;
          return;
        }
      }

      if (!this._dashIndicator)
      {
        this._dashIndicator = Lazy.SpriteObject(pc.sprite.collection, pc.sprite.spriteId);
        this._dashIndicator.ApplyGauntletShaderInternal(GauntletPath.ALACRITY);
        Material mat = this._dashIndicator.renderer.material;
        mat.SetFloat("_RotateOverlay", 1f);
        // mat.SetFloat("_OverlayVisibility", 0f);
        mat.SetFloat("_Visible", 0.0f);
        mat.SetFloat("_OverlayVisibility", 0.5f);
        this._dashIndicator.renderer.enabled = false;
      }
      if (!this._dashIndicator.renderer.enabled)
      {
        this._dashIndicator.renderer.enabled = true;
        this._dashIndicator.PlaceAtScaledPositionByAnchor(this._dashEndPos, Anchor.LowerCenter);
      }
      this._dashIndicator.spriteId = pc.sprite.spriteId;
      this._dashIndicator.FlipX = pc.sprite.FlipX;
      this._dashIndicator.PlaceAtScaledPositionByAnchor(
        Lazy.SmoothestLerp(this._dashIndicator.WorldBottomCenter, this._dashEndPos, 8f), Anchor.LowerCenter);
    }

    private Vector2 GetProjectileOffset(int index)
    {
      return this._dashDelta * ((float)index / Mathf.Max(1, this._chargedProjectiles));
    }

    private void DoAlacritousBlink()
    {
      if (this._chargedProjectiles < 1)
        return;
      if (this._dashEndPos == this._dashStartPos)
        return; // failed dash that will probably put us in a wall
      PlayerController pc = this.PlayerOwner;
      Vector2 oldSpritePosition = pc.sprite.WorldBottomCenter;
      pc.WarpToPoint(this._dashEndPos + (pc.transform.position.XY() - pc.specRigidbody.UnitCenter));
      pc.sprite.DuplicitousAfterImageTrail(oldSpritePosition, oldSpritePosition + this._dashDelta, overridePath: GauntletPath.ALACRITY);
      pc.gameObject.Play("alacritous_dash");
    }
}

public class AlacrityProjectile : GauntletGunProjectile
{
  protected override GauntletPath Path => GauntletPath.ALACRITY;

  private const float _BASE_DELAY = 0.0f;
  private const float _PER_DELAY = 0.04f;

  public int index = 0;

  private float _lifetime = 0.0f;
  private float _baseSpeed = 0.0f;

  public override void Start()
  {
    base.Start();
    this._lifetime = _BASE_DELAY + _PER_DELAY * this.index;
    if (this._lifetime <= 0.0f)
    {
      base.gameObject.Play("alacrity_fire_sound");
      return;
    }
    this._baseSpeed = this.baseData.speed;
    this.baseData.speed = 0.01f;
    this.m_currentSpeed = 0.01f;
  }

  public override void Move()
  {
    if (this._lifetime > 0)
    {
      this._lifetime -= BraveTime.DeltaTime;
      if (this._lifetime <= 0)
      {
        this._lifetime = 0.0f;
        this.m_currentSpeed = this.baseData.speed = this._baseSpeed;
        base.gameObject.Play("alacrity_fire_sound");
      }
    }
    base.Move();
  }
}
