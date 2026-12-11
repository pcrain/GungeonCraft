namespace CwaffingTheGungy;

public enum GauntletPath
{
  NONE,
  DEXTERITY,
  TEMERITY,
  FEROCITY,
  TENACITY,
  DUPLICITY,
  ALACRITY,
  ACUITY,
}

public class StringOrIntegerPickup
{
  public int pickupId                = -1;
  public string pickupString         = null;
  public PickupObject resolvedPickup = null;
  public bool didResolve             = false;

  public StringOrIntegerPickup(Items pickupId)
  {
    this.pickupId = (int)pickupId;
  }

  public StringOrIntegerPickup(string pickupString)
  {
    this.pickupString = pickupString;
  }

  public PickupObject ResolvedPickup()
  {
    if (this.didResolve)
      return this.resolvedPickup;
    this.didResolve = true;
    if (this.pickupId >= 0)
      return this.resolvedPickup = PickupObjectDatabase.GetById(this.pickupId);
    return this.resolvedPickup = Lazy.GetModdedItem(this.pickupString);
  }
}

public class GauntletPathData
{
  private static readonly List<StringOrIntegerPickup> NonePool      = [new(Items.Akey47)];
  private static readonly List<StringOrIntegerPickup> DexterityPool = [new(Items.AbyssalTentacle)];
  private static readonly List<StringOrIntegerPickup> TemerityPool  = [new(Items.AirStrike)];
  private static readonly List<StringOrIntegerPickup> FerocityPool  = [new(Items.Magnum)];
  private static readonly List<StringOrIntegerPickup> TenacityPool  = [new(Items.AlienEngine)];
  private static readonly List<StringOrIntegerPickup> DuplicityPool = [new(Items.AlienSidearm)];
  private static readonly List<StringOrIntegerPickup> AlacrityPool  = [new(Items.CatClaw)];
  private static readonly List<StringOrIntegerPickup> AcuityPool    = [new(Items.Cactus)];

  public static readonly List<GauntletPathData> Data = [
    /*         */ new(GauntletPath.NONE,      "???",                         null,              NonePool,      Lazy.IntColor(255, 255, 255)),
    /* pink    */ new(GauntletPath.DEXTERITY, "Watch Every Step",            typeof(Dexterity), DexterityPool, Lazy.IntColor(225, 111, 193), Lazy.IntColor(255, 160, 192)),
    /* red     */ new(GauntletPath.TEMERITY,  "Look Death in the Eyes",      typeof(Temerity),  TemerityPool,  Lazy.IntColor(255,   0,   0), Lazy.IntColor(255,  80,  64)),
    /* orange  */ new(GauntletPath.FEROCITY,  "Hold Nothing Back",           typeof(Ferocity),  FerocityPool,  Lazy.IntColor(255,  90,   0), Lazy.IntColor(255, 128,  32)),
    /* yellow  */ new(GauntletPath.TENACITY,  "Make Every Shot Count",       typeof(Tenacity),  TenacityPool,  Lazy.IntColor(255, 191,   0), Lazy.IntColor(192, 192,  32)),
    /* green   */ new(GauntletPath.DUPLICITY, "Trust Instincts, Not Senses", typeof(Duplicity), DuplicityPool, Lazy.IntColor(183, 255, 118), Lazy.IntColor( 80, 255,  60)),
    /* blue    */ new(GauntletPath.ALACRITY,  "Waste Not a Second",          typeof(Alacrity),  AlacrityPool,  Lazy.IntColor( 57, 202, 219)),
    /* purple  */ new(GauntletPath.ACUITY,    "Let Memory Guide You",        typeof(Acuity),    AcuityPool,    Lazy.IntColor(152,  63, 234), Lazy.IntColor( 92,  92, 255)),
  ];

  public GauntletPath path;
  public string pathName;
  public string pathSubtitle;
  public Type gunType;
  public Color color;
  public Color conduitColor;
  public WeightedGameObjectCollection resolvedLootPool;

  private List<StringOrIntegerPickup> _unresolvedLootPool;

  public GauntletPathData(GauntletPath path, string pathSubtitle, Type gunType, List<StringOrIntegerPickup> lootPool, Color color, Color? conduitColor = null)
  {
    this.path = path;
    this.pathName = path.ToString().ToLowerInvariant().ToTitleCaseInvariant();
    this.pathSubtitle = pathSubtitle;
    this.gunType = gunType;
    this.color = color;
    this.conduitColor = conduitColor ?? color;
    this._unresolvedLootPool = lootPool;
  }

  public void ResolveLootPool()
  {
    if (this.resolvedLootPool != null)
      return;
    // Lazy.DebugConsoleLog($"resolving loot pool for {this.pathName}");
    this.resolvedLootPool = new();
    foreach (StringOrIntegerPickup maybeItem in this._unresolvedLootPool)
    {
      if (maybeItem.ResolvedPickup() is not PickupObject item)
        continue;
      // Lazy.DebugConsoleLog($"adding {item.quality} quality item {item.EncounterNameOrDisplayName}");
      this.resolvedLootPool.Add(new(){
        pickupId                = item.PickupObjectId,
        weight                  = item.GauntletRewardWeightFromQuality(),
        additionalPrerequisites = []
      });
    }
  }
}
