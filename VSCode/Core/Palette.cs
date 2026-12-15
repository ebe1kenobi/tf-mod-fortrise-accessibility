using Microsoft.Xna.Framework;
using Monocle;
using TowerFall;

namespace TFModFortRiseAccessibility
{
  /// <summary>
  /// La couleur qui designe un joueur : celle de son archer, ou une couleur de la palette
  /// d'Okabe et Ito, choisie pour rester distincte avec les daltonismes les plus courants
  /// (deuteranopie, protanopie, tritanopie).
  ///
  /// Les archers du jeu se distinguent surtout par des verts, des rouges et des roses -
  /// exactement les paires que ces daltonismes confondent. Le repere P1..P8 double de
  /// toute facon la couleur par un numero : on n'a jamais a compter sur la teinte seule.
  /// </summary>
  public static class Palette
  {
    private static readonly Color[] Safe =
    {
      Calc.HexToColor("E69F00"), // orange
      Calc.HexToColor("56B4E9"), // bleu ciel
      Calc.HexToColor("009E73"), // vert bleute
      Calc.HexToColor("F0E442"), // jaune
      Calc.HexToColor("0072B2"), // bleu
      Calc.HexToColor("D55E00"), // vermillon
      Calc.HexToColor("CC79A7"), // pourpre
      Calc.HexToColor("FFFFFF"), // blanc
    };

    // En equipes, deux camps : bleu et orange, la paire la plus sure de la palette.
    private static readonly Color TeamBlue = Calc.HexToColor("0072B2");
    private static readonly Color TeamRed = Calc.HexToColor("E69F00");

    public static Color Of(Player player)
    {
      int index = player.PlayerIndex;
      Level level = player.Level;
      bool teams = level?.Session?.MatchSettings != null && level.Session.MatchSettings.TeamMode;
      Allegiance team = teams ? level.Session.MatchSettings.GetPlayerAllegiance(index) : Allegiance.Neutral;

      if (TFModFortRiseAccessibilityModule.Settings.colors != "Colorblind-safe")
      {
        return ArcherData.GetColorA(index, team);
      }

      if (teams)
      {
        return team == Allegiance.Blue ? TeamBlue : TeamRed;
      }

      return Safe[((index % Safe.Length) + Safe.Length) % Safe.Length];
    }
  }
}
