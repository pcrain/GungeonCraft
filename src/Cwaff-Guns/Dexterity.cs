namespace CwaffingTheGungy;

public class Dexterity : GauntletGun
{
    public static string ItemName         = "Dexterity";
    public static string ShortDescription = "For the Skillful";
    public static string LongDescription  = "Can be fired while dodge rolling. Shots fired while dodge rolling over a bullet deal 8x critical damage.";
    public static string Lore             = "A reward granted to a Gungeoneer who danced where others feared to even walk.";

    private const float _SQR_DODGE_RADIUS = 0.75f;
    private const float _DEXTROUS_MULT = 8.0f;

    protected override GauntletPath Path => GauntletPath.DEXTERITY;

    private bool _dodgedBullet = false;

    public static void Init()
    {
        Lazy.SetupGun<Dexterity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 1.0f, ammo: 180, shootFps: 20, reloadFps: 12,
            dynamicBarrelOffsets: true, canAttackWhileRolling: true, fireAudio: "dexterity_fire_sound")
          .SetTags("arrow_bolt_weapon")
          .InitSpecialProjectile<DexterityProjectile>(GunData.New(
            sprite: "dexterity_projectile", clipSize: 1, cooldown: 0.75f, angleVariance: 0.0f, shootStyle: ShootStyle.SemiAutomatic,
            range: 9999f, speed: 100.0f, damage: 30.0f, pierceBreakables: true, customClip: true));
    }

    public override void Update()
    {
      base.Update();
      if (this._dodgedBullet && (this.PlayerOwner is not PlayerController pc || !pc.IsDodgeRolling))
        this._dodgedBullet = false;
    }

    public override void PostProcessProjectile(Projectile projectile)
    {
      base.PostProcessProjectile(projectile);
      if (!this._dodgedBullet || projectile.gameObject.GetComponent<DexterityProjectile>() is not DexterityProjectile dp)
        return;
      dp.PrepareCriticalShot();
      projectile.baseData.damage *= _DEXTROUS_MULT;
    }

    public override void OnSwitchedToThisGun()
    {
        base.OnSwitchedToThisGun();
        if (this.PlayerOwner is not PlayerController player)
          return;
        player.OnIsRolling += HandleRollFrame;
        player.OnDodgedBeam += HandleDodgedBeam;
    }

    public override void OnSwitchedAwayFromThisGun()
    {
        base.OnSwitchedAwayFromThisGun();
        if (this.PlayerOwner is not PlayerController player)
          return;
        player.OnIsRolling -= HandleRollFrame;
        player.OnDodgedBeam -= HandleDodgedBeam;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        if (this.PlayerOwner is not PlayerController player)
          return;
        player.OnIsRolling -= HandleRollFrame;
        player.OnDodgedBeam -= HandleDodgedBeam;
    }

    private void OnDodge()
    {
      if (!this._dodgedBullet)
        StickyFrictionManager.Instance.RegisterCustomStickyFriction(0.5f, 0.2f, true, true);
      this._dodgedBullet = true;
    }

    private void HandleRollFrame(PlayerController player)
    {
      if (player.CurrentRollState != PlayerController.DodgeRollState.InAir)
        return;
      Vector2 centerPosition = player.CenterPosition;
      for (int i = 0; i < StaticReferenceManager.AllProjectiles.Count; i++)
      {
        Projectile projectile = StaticReferenceManager.AllProjectiles[i];
        if (!projectile || projectile.Owner is not AIActor)
          continue;
        if ((projectile.transform.position.XY() - centerPosition).sqrMagnitude < _SQR_DODGE_RADIUS)
        {
          OnDodge();
          break;
        }
      }
    }

    private void HandleDodgedBeam(BeamController beam, PlayerController player)
    {
      if (player.CurrentRollState != PlayerController.DodgeRollState.InAir)
        return;
      OnDodge();
    }
}

public class DexterityProjectile : GauntletGunProjectile
{
  protected override GauntletPath Path => GauntletPath.DEXTERITY;

  private bool _isCritical = false;

  public override void Start()
  {
    base.Start();
    if (base.specRigidbody is SpeculativeRigidbody body)
      body.OnCollision += this.OnCollision;
  }

  public void PrepareCriticalShot()
  {
    this._isCritical = true;
  }

  private void OnCollision(CollisionData data)
  {
    if (data.OtherRigidbody is SpeculativeRigidbody other && other.aiActor is AIActor enemy)
    {
      if (this._isCritical)
        base.gameObject.Play("dexterity_impact_critical_sound");
      else
        base.gameObject.Play("dexterity_impact_sound");
    }
  }
}
