namespace CwaffingTheGungy;

public class Dexterity : GauntletGun
{
    public static string ItemName         = "Dexterity";
    public static string ShortDescription = "";
    public static string LongDescription  = "";
    public static string Lore             = "";

    private const float _SQR_DODGE_RADIUS = 0.75f;
    private const float _DEXTROUS_MULT = 8.0f;

    protected override GauntletPath Path => GauntletPath.DEXTERITY;

    private bool _dodgedBullet = false;

    public static void Init()
    {
        Lazy.SetupGun<Dexterity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 0.75f, ammo: 200, shootFps: 30, reloadFps: 12,
            dynamicBarrelOffsets: true, canAttackWhileRolling: true)
          .AssignGun(out Gun gun)
          .InitSpecialProjectile<AlacrityProjectile>(GunData.New(
            clipSize: 1, cooldown: 0.75f, angleVariance: 0.0f, shootStyle: ShootStyle.SemiAutomatic, range: 9999f, speed: 100.0f,
            shouldRotate: true, damage: 30.0f))
          .Assign(out Projectile p);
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
      if (!this._dodgedBullet)
        return;
      projectile.baseData.damage *= _DEXTROUS_MULT;
      base.gameObject.Play("sextant_critical_hit_sound");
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
        this._dodgedBullet = true;
        break;
      }
    }
  }

    private void HandleDodgedBeam(BeamController beam, PlayerController player)
    {
      if (player.CurrentRollState != PlayerController.DodgeRollState.InAir)
        return;
      this._dodgedBullet = true;
    }
}
