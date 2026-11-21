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

public class GauntletPathData
{
  public static readonly List<GauntletPathData> Data = [
    /*         */ new(GauntletPath.NONE,      "???",                         Lazy.IntColor(255, 255, 255)),
    /* pink    */ new(GauntletPath.DEXTERITY, "Watch Every Step",            Lazy.IntColor(255, 160, 192)),
    /* red     */ new(GauntletPath.TEMERITY,  "Look Death in the Eyes",      Lazy.IntColor(255,   0,   0), Lazy.IntColor(255,  80,  64)),
    /* orange  */ new(GauntletPath.FEROCITY,  "Hold Nothing Back",           Lazy.IntColor(255,  90,   0), Lazy.IntColor(255, 128,  32)),
    /* yellow  */ new(GauntletPath.TENACITY,  "Make Every Shot Count",       Lazy.IntColor(255, 191,   0), Lazy.IntColor(192, 192,  32)),
    /* green   */ new(GauntletPath.DUPLICITY, "Trust Instincts, Not Senses", Lazy.IntColor( 80, 255,  60)),
    /* blue    */ new(GauntletPath.ALACRITY,  "Waste Not a Second",          Lazy.IntColor( 57, 202, 219)),
    /* purple  */ new(GauntletPath.ACUITY,    "Let Memory Guide You",        Lazy.IntColor( 92,  92, 255)),
  ];

  public GauntletPath path;
  public string pathName;
  public string pathSubtitle;
  public Color color;
  public Color conduitColor;

  public GauntletPathData(GauntletPath path, string pathSubtitle, Color color, Color? conduitColor = null)
  {
    this.path = path;
    this.pathName = path.ToString().ToLowerInvariant().ToTitleCaseInvariant();
    this.pathSubtitle = pathSubtitle;
    this.color = color;
    this.conduitColor = conduitColor ?? color;
  }
}
