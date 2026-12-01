namespace CwaffingTheGungy;

public class Ferocity : GauntletGun
{
    public static string ItemName         = "Ferocity";
    public static string ShortDescription = "";
    public static string LongDescription  = "";
    public static string Lore             = "";

    internal static FerocityProjectile _FerocityProjectile = null;
    internal static GameObject _SlashVFX = null;

    protected override GauntletPath Path => GauntletPath.FEROCITY;

    public static void Init()
    {
        Lazy.SetupGun<Ferocity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 0.75f, ammo: 1000, shootFps: 30, reloadFps: 12,
            dynamicBarrelOffsets: true)
          .AssignGun(out Gun gun)
          .InitSpecialProjectile<FerocityProjectile>(GunData.New(sprite: null, clipSize: -1, cooldown: 0.15f, shootStyle: ShootStyle.Charged))
          .Assign(out _FerocityProjectile);

        ProjectileModule mod = gun.DefaultModule;
        mod.projectiles.Clear();
        mod.chargeProjectiles = new();
        mod.triggerCooldownForAnyChargeAmount = true;
        for (int i = 0; i < 2; ++i)
          mod.chargeProjectiles.Add(new ProjectileModule.ChargeProjectile {
              Projectile = _FerocityProjectile.Clone(GunData.New(
                damage: (i == 0) ? 10.0f : 100.0f, speed: 25f, range: 18f, force: 12f,
                invisibleProjectile: true, ignoreDamageCaps: true, stunChance: 1.0f, stunDuration: 1.0f
                )).Attach<FerocityProjectile>(p => { p.strong = (i == 1); }),
              ChargeTime = i * 0.5f,
          });

        _SlashVFX = VFX.Create("ferocity_slash_vfx", fps: 30, loops: false, anchor: Anchor.MiddleLeft, useBetterEmission: true,
          emissiveColour: GauntletPathData.Data[(int)GauntletPath.FEROCITY].color,
          emissivePower: 10.0f, emissiveColorPower: 10.0f, emissiveSensitivity: 2.0f);
    }

    // public override void OnFinishAttack(PlayerController player, Gun gun)
    // {
    //     base.OnFinishAttack(player, gun);
    //     // if (this.gun.m_anim.IsPlaying(this.gun.shootAnimation))
    //       this.gun.DoSwingVFX();
    // }
}

public class FerocityProjectile : WeirdProjectile
{
    public bool strong = false;

    protected override void OnFiredByAnything()
    {
      const float HIT_RADIUS = 2.5f;
      const float WEAK_HIT_RADIUS = 1.25f;

      Quaternion rotation = base.transform.rotation;
      GameObject vfx = UnityEngine.Object.Instantiate(Ferocity._SlashVFX, base.SafeCenter, rotation);
      tk2dSprite vfxSprite = vfx.gameObject.GetComponent<tk2dSprite>();
      if (!this.strong)
        vfxSprite.scale = new Vector3(0.5f, 0.5f, 1.0f);
      vfxSprite.ApplyGauntletShaderInternal(GauntletPath.FEROCITY);
      Material vfxMat = vfxSprite.renderer.material;
      vfxMat.SetFloat("_OverlayVisibility", 1.0f);
      vfxMat.SetFloat("_StrobeSpacing", 1.0f);
      vfxMat.SetFloat("_StrobeWidth", 1.0f);
      vfxMat.SetFloat("_EmissionPower", 1000.0f);
      vfx.transform.parent = base.Owner.transform;
      Vector2 hitPosition = base.SafeCenter + 1f * (rotation * Vector2.right).XY();
      float damage = base.baseData.damage;
      // vfx.DrawDebugCircle(hitPosition, HIT_RADIUS, Color.magenta.WithAlpha(0.1f));
      this.CollideWithAllEnemiesInRadius(this.strong ? HIT_RADIUS : WEAK_HIT_RADIUS, overrideCenter: hitPosition);
      base.gameObject.Play("ferocity_swing_sound");
      DieInAir(suppressInAirEffects: true, allowActorSpawns: false, allowProjectileSpawns: false, killedEarly: false);
    }
}
