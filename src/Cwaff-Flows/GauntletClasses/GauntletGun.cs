namespace CwaffingTheGungy;

public abstract class GauntletGun : CwaffGun
{
    internal static CwaffTrailController _TrailPrefab = null;

    protected Material _mat;

    protected abstract GauntletPath Path { get; }

    public static void InitAllGuns()
    {
      Ferocity.Init();
      Alacrity.Init();
      Dexterity.Init();
      Duplicity.Init();
      Temerity.Init();
      Tenacity.Init();
      Acuity.Init();

      _TrailPrefab = VFX.CreateSpriteTrailObject("gauntlet_gun_projectile_trail", fps: 10, cascadeTimer: C.FRAME, softMaxLength: 1f, destroyOnEmpty: false,
        dispersalPrefab: Lazy.DispersalParticles(Color.white));
    }

    protected void UpdateShaders()
    {
        if (this._mat && this._mat.shader == CwaffShaders.ConduitGunShader)
          return;

        this._mat = this.gun.sprite.renderer.material;
        GauntletPathData gpd = GauntletPathData.Data[(int)this.Path];
        this.gun.sprite.SetUpConduitGunShaders(true, accentColor: gpd.color, conduitColor: gpd.conduitColor);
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

    CwaffTrailController trail = proj.AddTrail(GauntletGun._TrailPrefab);
    tk2dBaseSprite trailSprite = trail.gameObject.GetComponent<tk2dBaseSprite>();

    trailSprite.SetUpConduitConnectorMaterial(gpd.conduitColor);
    Material trailMat = trailSprite.renderer.material;
    trailMat.SetFloat("_StrobeInterval", 10.0f);
    trailMat.SetFloat("_StrobeSpacing", 1.25f);
    trailMat.SetFloat("_StrobeWidth", 0.5f);
    trailMat.SetFloat("_PositionIndependent", 1.0f);
  }
}
