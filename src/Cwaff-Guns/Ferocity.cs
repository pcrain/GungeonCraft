namespace CwaffingTheGungy;

public class Ferocity : CwaffGun
{
    public static string ItemName         = "Ferocity";
    public static string ShortDescription = "";
    public static string LongDescription  = "";
    public static string Lore             = "";

    private Material _mat;

    public static void Init()
    {
        Lazy.SetupGun<Ferocity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 0.75f, ammo: 1000, shootFps: 30, reloadFps: 12,
            dynamicBarrelOffsets: true);
    }

    private void UpdateShaders()
    {
        if (this._mat && this._mat.shader == CwaffShaders.ConduitGunShader)
          return;

        this._mat = this.gun.sprite.renderer.material;
        GauntletPathData gpd = GauntletPathData.Data[(int)GauntletPath.FEROCITY];
        this.gun.sprite.SetUpConduitGunShaders(true, accentColor: gpd.color, conduitColor: gpd.conduitColor);
    }

    private void Start()
    {
        UpdateShaders();
    }

    public override void Update()
    {
        base.Update();
        UpdateShaders();
    }
}
