namespace CwaffingTheGungy;

public abstract class GauntletGun : CwaffGun
{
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
