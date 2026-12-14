namespace CwaffingTheGungy;

public class TatteredNote : CwaffPassive
{
  public static string ItemName         = "Tattered Note";
  public static string ShortDescription = "...";
  public static string LongDescription  = "The note reads:\n\n\"Abandon a bested titan's Token. Destroy it whence offered it once more. Only then will new paths present themselves.\"";
  public static string Lore             = "";

  public static void Init()
  {
    PassiveItem item = Lazy.SetupPassive<TatteredNote>(ItemName, ShortDescription, LongDescription, Lore, hideFromAmmonomicon: true);
    item.quality = ItemQuality.COMMON;
    item.UsesCustomCost = true;
    item.CustomCost = 1;
  }
}
