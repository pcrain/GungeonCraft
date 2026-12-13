namespace CwaffingTheGungy;

public abstract class GauntletGun : CwaffGun
{
    internal static CwaffTrailController _TrailPrefab = null;
    internal static CwaffTrailController _SmallTrailPrefab = null;

    protected Material _mat;

    protected abstract GauntletPath Path { get; }

    public static readonly GameObject[] ImpactParticles = new GameObject[9];

    private bool _lastReloading = false;

    public static void InitAllGuns()
    {
      Ferocity.Init();
      Alacrity.Init();
      Dexterity.Init();
      Duplicity.Init();
      Temerity.Init();
      Tenacity.Init();
      Acuity.Init();

      _TrailPrefab = VFX.CreateSpriteTrailObject("gauntlet_gun_projectile_trail", fps: 10, cascadeTimer: C.FRAME, softMaxLength: 1f, destroyOnEmpty: false, dispersalPrefab: Lazy.DispersalParticles(Color.white));
      _SmallTrailPrefab = VFX.CreateSpriteTrailObject("gauntlet_gun_projectile_small_trail", fps: 5, cascadeTimer: C.FRAME, softMaxLength: 1f, destroyOnEmpty: false, dispersalPrefab: Lazy.DispersalParticles(Color.white));

      for (int i = 1; i <= 7; ++i)
      {
        GauntletPathData gpd = GauntletPathData.Data[i];
        ImpactParticles[i] = VFX.Create(gpd.pathName.ToLowerInvariant() + "_impact_particle", emissivePower: 100f, emissiveColour: gpd.conduitColor, useBetterEmission: true);
      }
    }

    protected void UpdateShaders()
    {
        if (!this._mat || this._mat.shader != CwaffShaders.ConduitGunShader)
        {
          this._mat = this.gun.sprite.renderer.material;
          GauntletPathData gpd = GauntletPathData.Data[(int)this.Path];
          this.gun.sprite.SetUpConduitGunShaders(true, accentColor: gpd.color, conduitColor: gpd.conduitColor);
        }
        bool isReloading = this.gun.IsReloading;
        if (this._lastReloading != isReloading)
        {
          if (isReloading)
          {
            base.gameObject.Play("gauntlet_gun_reload_sound");
            this._mat.SetFloat("_StrobeInterval", 0.15f);
            // this._mat.SetFloat("_EmissionPower", 200.0f);
            // this._mat.SetFloat("_IsOverlay", 1f);
            // this._mat.SetFloat("_RotateOverlay", 1f);
          }
          else
          {
            this._mat.SetFloat("_StrobeInterval", GauntletPedestal._STROBE_INTERVAL);
            // this._mat.SetFloat("_EmissionPower", 200.0f);
            // this._mat.SetFloat("_IsOverlay", 0f);
            // this._mat.SetFloat("_RotateOverlay", 0f);
          }
        }
        this._lastReloading = isReloading;
    }

    protected virtual void Start()
    {
        UpdateShaders();
    }

    public override void Update()
    {
        base.Update();
        UpdateShaders();
    }
}

public abstract class GauntletGunProjectile : Projectile
{
    protected abstract GauntletPath Path { get; }

    public override void Start()
    {
      base.Start();
      this.ApplyGauntletGunProjectileEffects(Path);
    }

    public override void OnDestroy()
    {
      base.OnDestroy();
      CwaffVFX.SpawnBurst(
        prefab           : GauntletGun.ImpactParticles[(int)Path],
        numToSpawn       : 10,
        basePosition     : base.SafeCenter,
        positionVariance : 1f,
        velType          : CwaffVFX.Vel.AwayRadial,
        velocityVariance : 4f,
        rotType          : CwaffVFX.Rot.Random,
        lifetime         : 0.5f,
        startScale       : 1.0f,
        endScale         : 0.2f,
        copyShaders      : true);
    }
}

public static class GauntletGunHelpers
{
  public static void ApplyGauntletProjectileShader(this tk2dBaseSprite sprite, GauntletPath path)
  {
    GauntletPathData gpd = GauntletPathData.Data[(int)path];
    sprite.SetUpConduitGunShaders(true, accentColor: Color.white, conduitColor: gpd.conduitColor);
    Material mat = sprite.renderer.material;
    mat.SetFloat("_Visible", 0f);
    mat.SetFloat("_IsOverlay", 1f);
    mat.SetFloat("_BlackIsTransparent", 1f);
    mat.SetFloat("_RotateOverlay", 1f);
    mat.SetFloat("_StrobeInterval", 0.2f);
    mat.SetFloat("_StrobeSpacing", 0.75f);
    mat.SetFloat("_StrobeWidth", 0.5f);
    mat.SetTexture("_CircuitTexture", CwaffShaders.CircuitTexture);
  }

  public static void ApplyGauntletGunProjectileEffects(this Projectile proj, GauntletPath path)
  {
    GauntletPathData gpd = GauntletPathData.Data[(int)path];
    proj.sprite.ApplyGauntletProjectileShader(path);

    CwaffTrailController trail = proj.AddTrail((path == GauntletPath.DEXTERITY) ? GauntletGun._SmallTrailPrefab : GauntletGun._TrailPrefab);
    tk2dBaseSprite trailSprite = trail.gameObject.GetComponent<tk2dBaseSprite>();

    trailSprite.SetUpConduitConnectorMaterial(gpd.conduitColor);
    Material trailMat = trailSprite.renderer.material;
    trailMat.SetFloat("_StrobeInterval", 10.0f);
    trailMat.SetFloat("_StrobeSpacing", 1.25f);
    trailMat.SetFloat("_StrobeWidth", 0.5f);
    trailMat.SetFloat("_PositionIndependent", 1.0f);
  }
}
