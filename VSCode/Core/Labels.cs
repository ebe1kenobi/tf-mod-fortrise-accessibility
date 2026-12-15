using System;
using FortRise;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Monocle;
using TowerFall;

namespace TFModFortRiseAccessibility
{
  /// <summary>
  /// Un repere permanent au-dessus de chaque archer : son numero de joueur, P1 a P8, a
  /// la couleur de sa palette.
  ///
  /// Le jeu ne montre ce repere qu'au debut de la manche. Ensuite on reconnait les
  /// archers a leur couleur - et c'est justement ce qui manque a qui confond le vert et
  /// le rouge. Un numero se lit sans couleur.
  ///
  /// Dessine a la fin du HUD de la couche de jeu (<c>GameplayLayer.BatchedRender</c>), avec
  /// la camera : il suit l'archer. Sa taille a l'ecran reste la meme quel que soit le
  /// recul de la camera - le mode Zoom montre le monde a moitie, pas les reperes.
  /// </summary>
  public class Labels : IHookable
  {
    public static void Load(IHarmony harmony)
    {
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(GameplayLayer), nameof(GameplayLayer.BatchedRender)),
          postfix: new HarmonyMethod(BatchedRender_postfix)
      );
    }

    public static void BatchedRender_postfix(GameplayLayer __instance)
    {
      var settings = TFModFortRiseAccessibilityModule.Settings;
      if (!settings.labels || !(__instance.Scene is Level level))
      {
        return;
      }

      try
      {
        float zoom = level.Camera != null && level.Camera.Zoom > 0f ? level.Camera.Zoom : 1f;
        float size = Math.Max(1, settings.labelSize);

        foreach (Entity e in level[GameTags.Player])
        {
          Player player = (Player)e;

          // Un archer invisible (variante, pouvoir) le reste : le repere ne le trahit pas.
          if (player.Dead || !player.DrawSelf || player.InvisOpacity < 0.8f)
          {
            continue;
          }

          // Au-dessus du compteur de fleches (22 pixels au-dessus du centre), a
          // distance constante a l'ecran.
          Vector2 at = player.Position + new Vector2(0f, -(28f + 5f * size) / zoom);
          Draw.OutlineTextCentered(TFGame.Font, "P" + (player.PlayerIndex + 1), at.Floor(),
              Palette.Of(player), size / zoom);
        }
      }
      catch (Exception ex)
      {
        Logger.Error("[Labels] " + ex.Message);
      }
    }
  }
}
