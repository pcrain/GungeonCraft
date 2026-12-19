namespace CwaffingTheGungy;

public class Ferocity : GauntletGun
{
    public static string ItemName         = "Ferocity";
    public static string ShortDescription = "For the Powerful";
    public static string LongDescription  = "Slashes enemies directly in front of the player. Has a very high fire rate and breaks DPS caps. Charged shots deal more damage and have a much larger radius.";
    public static string Lore             = "A reward granted to a Gungeoneer who met immovable objects with unstoppable force.";

    internal static FerocitySlash _FerocityProjectile = null;
    internal static GameObject _SlashVFX = null;

    protected override GauntletPath Path => GauntletPath.FEROCITY;

    private bool _backswing = false;

    public static void Init()
    {
        Lazy.SetupGun<Ferocity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 0.0f, ammo: 1000, shootFps: 4, altShootFps: 4,
            dynamicBarrelOffsets: true, attacksThroughWalls: true, infiniteAmmo: true)
          .AssignGun(out Gun gun)
          .InitSpecialProjectile<FerocitySlash>(GunData.New(sprite: null, damage: 12.5f, clipSize: -1, cooldown: 0.125f, shootStyle: ShootStyle.Charged, customClip: true))
          .Assign(out _FerocityProjectile);

        ProjectileModule mod = gun.DefaultModule;
        mod.projectiles.Clear();
        mod.chargeProjectiles = new();
        mod.triggerCooldownForAnyChargeAmount = true;
        for (int i = 0; i < 2; ++i)
          mod.chargeProjectiles.Add(new ProjectileModule.ChargeProjectile {
              Projectile = _FerocityProjectile.Clone(GunData.New(
                damage: (i == 0) ? 12.5f : 75.0f, speed: 25f, range: 18f, force: 12f,
                invisibleProjectile: true, ignoreDamageCaps: true, stunChance: 1.0f, stunDuration: 1.0f
                )).Attach<FerocitySlash>(p => { p.strong = (i == 1); }),
              ChargeTime = i * 0.5f,
          });

        _SlashVFX = VFX.Create("ferocity_slash_vfx", fps: 30, loops: false, anchor: Anchor.MiddleCenter, useBetterEmission: true,
          emissiveColour: GauntletPathData.Data[(int)GauntletPath.FEROCITY].color,
          emissivePower: 10.0f, emissiveColorPower: 10.0f, emissiveSensitivity: 2.0f);
    }

    public override void OnFinishAttack(PlayerController player, Gun gun)
    {
        base.OnFinishAttack(player, gun);
        this.gun.m_anim.Play(this._backswing ? this.gun.alternateShootAnimation : this.gun.shootAnimation);
        this.gun.m_anim.UpdateAnimation(BraveTime.DeltaTime);
        this.gun.DoSwingVFX(usePrimaryHand: true, arcLength: 90f, clockwise: !this._backswing, fadeTime: 0.125f);
        this._backswing = !this._backswing;
    }
}

public class FerocitySlash : WeirdProjectile
{
    public bool strong = false;

    protected override void OnFiredByAnything()
    {
      const float HIT_RADIUS = 2.75f;
      const float WEAK_HIT_RADIUS = 1.75f;

      Quaternion rotation = base.transform.rotation;
      GameObject vfx = UnityEngine.Object.Instantiate(Ferocity._SlashVFX, base.SafeCenter, rotation);
      tk2dSprite vfxSprite = vfx.gameObject.GetComponent<tk2dSprite>();
      if (!this.strong)
        vfxSprite.scale = new Vector3(0.5f, 0.5f, 1.0f);
      vfxSprite.ApplyGauntletProjectileShader(GauntletPath.FEROCITY);
      Material vfxMat = vfxSprite.renderer.material;
      vfxMat.SetFloat("_OverlayVisibility", 1.0f);
      vfxMat.SetFloat("_StrobeSpacing", 1.0f);
      vfxMat.SetFloat("_StrobeWidth", 1.0f);
      vfxMat.SetFloat("_EmissionPower", 1000.0f);
      Vector2 hitPosition = base.SafeCenter/* + 1f * (rotation * Vector2.right).XY()*/;
      float damage = base.baseData.damage;
      float hitRadius = this.strong ? HIT_RADIUS : WEAK_HIT_RADIUS;
      // vfx.DrawDebugCircle(hitPosition, hitRadius, Color.magenta.WithAlpha(0.1f));
      Exploder.DoRadialMinorBreakableBreak(hitPosition, hitRadius);
      Exploder.DoRadialMajorBreakableDamage(damage, hitPosition, hitRadius);
      if (this.CollideWithAllEnemiesInRadius(hitRadius, overrideCenter: hitPosition))
        base.gameObject.Play("ferocity_impact_sound");
      else
        base.gameObject.Play("ferocity_swing_sound");
      DieInAir(suppressInAirEffects: true, allowActorSpawns: false, allowProjectileSpawns: false, killedEarly: false);
    }
}
