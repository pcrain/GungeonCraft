namespace CwaffingTheGungy;

public class Ferocity : GauntletGun
{
    public static string ItemName         = "Ferocity";
    public static string ShortDescription = "";
    public static string LongDescription  = "";
    public static string Lore             = "";

    protected override GauntletPath Path => GauntletPath.FEROCITY;

    public static void Init()
    {
        Lazy.SetupGun<Ferocity>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true)
          .SetAttributes(quality: ItemQuality.SPECIAL, gunClass: GunClass.NONE, reloadTime: 0.75f, ammo: 1000, shootFps: 30, reloadFps: 12,
            dynamicBarrelOffsets: true);
    }
}
