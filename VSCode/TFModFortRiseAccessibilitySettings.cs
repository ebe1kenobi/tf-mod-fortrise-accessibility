using FortRise;

namespace TFModFortRiseAccessibility
{
  public class TFModFortRiseAccessibilitySettings : ModuleSettings
  {
    public static readonly string[] ColorModes = ["Colorblind-safe", "Archer colors"];

    public override void Create(ISettingsCreate settings)
    {
      settings.CreateNumber("Outline (pixels)", outline, (x) => outline = x, 0, 3);
      settings.CreateOnOff("Player labels P1-P8", labels, (x) => labels = x);
      settings.CreateNumber("Label size", labelSize, (x) => labelSize = x, 1, 3);
      settings.CreateOptions("Colors", colors, ColorModes, (x) => colors = x.Item1);
    }

    // Deux pixels de couleur autour du trait noir du jeu : visible sans empater l'archer.
    public int outline { get; set; } = 2;

    public bool labels { get; set; } = true;

    public int labelSize { get; set; } = 1;

    public string colors { get; set; } = "Colorblind-safe";
  }
}
