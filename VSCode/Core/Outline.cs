using System;
using System.IO;
using FortRise;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monocle;
using TowerFall;

namespace TFModFortRiseAccessibility
{
  /// <summary>
  /// Un contour epais, a la couleur du joueur, autour de chaque archer.
  ///
  /// Le jeu entoure deja ses archers d'un pixel noir : juste avant de dessiner le corps,
  /// la tete, l'arc et les ailes, il appelle <c>DrawOutline</c>, qui pose la piece decalee
  /// d'un pixel dans les huit directions, teintee en noir. On s'accroche la : le sprite y
  /// est deja oriente et pose, et l'on dessine AVANT le trait noir un anneau de couleur
  /// d'un a trois pixels. Le trait noir reste, entre l'anneau et l'archer, pour le
  /// contraste.
  ///
  /// <b>Sur la surcharge a couleur, pas sur l'autre.</b> <c>DrawOutline(int)</c> tient en une
  /// ligne - elle appelle <c>DrawOutline(Color.Black, offset)</c> - et le compilateur
  /// l'integre dans son appelant : un patch dessus ne serait jamais atteint.
  ///
  /// <b>Un shader, parce qu'une teinte ne suffit pas.</b> Teinter multiplie les couleurs du
  /// sprite : on obtient du noir, pas du bleu. Le shader "silhouette" garde la forme et
  /// la remplit de la couleur demandee.
  /// </summary>
  public class Outline : IHookable
  {
    private static byte[] bytecode;
    private static Effect effect;
    private static bool broken;

    // Vrai pendant qu'on dessine l'anneau : l'appel a Render ne doit pas nous rappeler.
    private static bool drawing;

    // L'archer deja entoure pendant ce trace : le jeu appelle DrawOutline une fois par
    // piece, l'anneau ne se dessine qu'au premier appel. Remis a zero a la fin de chaque
    // Player.DoWrapRender - chaque image, chaque copie de bord, et meme en pause, ou le
    // compteur d'images du niveau ne bouge plus.
    private static Player ringed;

    public static void Hold(Stream stream)
    {
      using var memory = new MemoryStream();
      stream.CopyTo(memory);
      bytecode = memory.ToArray();
    }

    public static void Load(IHarmony harmony)
    {
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(GraphicsComponent), nameof(GraphicsComponent.DrawOutline), [typeof(Color), typeof(int)]),
          prefix: new HarmonyMethod(DrawOutline_prefix)
      );
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(Player), nameof(Player.DoWrapRender)),
          postfix: new HarmonyMethod(DoWrapRender_postfix)
      );
    }

    public static void DrawOutline_prefix(GraphicsComponent __instance, Color color)
    {
      if (drawing || color != Color.Black)
      {
        return;
      }

      int thickness = TFModFortRiseAccessibilityModule.Settings.outline;
      if (thickness <= 0 || !(__instance.Entity is Player player) || player.Dead
          || !(player.Scene is Level level) || !Ready())
      {
        return;
      }

      if (ReferenceEquals(player, ringed))
      {
        return;
      }

      ringed = player;

      try
      {
        Ring(player, level, Palette.Of(player) * player.InvisOpacity, thickness);
      }
      catch (Exception e)
      {
        broken = true;
        Logger.Error("[Outline] contour abandonne : " + e.Message);
      }
    }

    public static void DoWrapRender_postfix()
    {
      ringed = null;
    }

    /// <summary>
    /// Pose toutes les pieces visibles de l'archer decalees de 2 a 1 + epaisseur pixels,
    /// remplies de couleur, puis rend le lot dans l'etat de la couche de jeu. Les traits
    /// noirs du jeu viennent ensuite, au premier pixel, puis l'archer lui-meme.
    ///
    /// Au premier appel de contour, le jeu a deja oriente le corps et pose la tete :
    /// toutes les pieces sont a leur place.
    /// </summary>
    private static void Ring(Player player, Level level, Color color, int thickness)
    {
      Matrix camera = level.Camera.Matrix;
      int radius = 1 + thickness;

      Draw.SpriteBatch.End();
      Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
          DepthStencilState.None, RasterizerState.CullNone, effect, camera);

      drawing = true;
      try
      {
        foreach (Component component in player.Components)
        {
          if (!(component is GraphicsComponent part) || !part.Visible)
          {
            continue;
          }

          Vector2 at = part.Position;
          Color before = part.Color;
          try
          {
            part.Color = color;
            for (int dx = -radius; dx <= radius; dx++)
            {
              for (int dy = -radius; dy <= radius; dy++)
              {
                // Seulement la couronne exterieure : l'interieur est couvert par la
                // piece et par le trait noir.
                if (Math.Max(Math.Abs(dx), Math.Abs(dy)) < 2)
                {
                  continue;
                }

                part.Position = at + new Vector2(dx, dy);
                part.Render();
              }
            }
          }
          finally
          {
            part.Position = at;
            part.Color = before;
          }
        }
      }
      finally
      {
        drawing = false;
      }

      Draw.SpriteBatch.End();
      Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
          DepthStencilState.None, RasterizerState.CullNone, null, camera);
    }

    private static bool Ready()
    {
      if (effect != null)
      {
        return true;
      }

      if (broken || bytecode == null || bytecode.Length == 0 || Engine.Instance?.GraphicsDevice == null)
      {
        return false;
      }

      try
      {
        effect = new Effect(Engine.Instance.GraphicsDevice, bytecode);
        return true;
      }
      catch (Exception e)
      {
        broken = true;
        Logger.Error("[Outline] shader indisponible : " + e.Message);
        return false;
      }
    }
  }
}
