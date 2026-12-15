using System;
using System.IO;
using FortRise;
using Microsoft.Extensions.Logging;

namespace TFModFortRiseAccessibility
{
  /// <summary>
  /// Accessibilite : un contour epais a la couleur du joueur autour de chaque archer, un
  /// repere P1..P8 permanent au-dessus de lui, et une palette qui reste distincte pour
  /// les daltoniens. Une option d'affichage, active des que le mod l'est.
  /// </summary>
  public class TFModFortRiseAccessibilityModule : Mod
  {
    private const string SHADER = "Content/Shaders/silhouette.fxb";

    public static TFModFortRiseAccessibilityModule Instance;

    internal Type[] Hookables = [
        typeof(Outline),
        typeof(Labels),
    ];

    public static TFModFortRiseAccessibilitySettings Settings =>
        Instance != null ? Instance.GetSettings<TFModFortRiseAccessibilitySettings>()! : new TFModFortRiseAccessibilitySettings();

    public TFModFortRiseAccessibilityModule(IModContent content, IModuleContext context, ILogger logger) : base(content, context, logger)
    {
      Instance = this;
      TFModFortRiseAccessibility.Logger.Init(logger);

      // Les octets seulement : la carte graphique n'existe pas encore.
      try
      {
        using Stream stream = content.OpenStream(SHADER);
        Outline.Hold(stream);
      }
      catch (Exception e)
      {
        TFModFortRiseAccessibility.Logger.Error($"shader non lu ({SHADER}) : {e.InnerException?.Message ?? e.Message}");
      }

      foreach (var hookable in Hookables)
      {
        try
        {
          hookable.GetMethod(nameof(IHookable.Load))!.Invoke(null, [context.Harmony]);
        }
        catch (Exception e)
        {
          TFModFortRiseAccessibility.Logger.Error($"{hookable.Name} non accroche : {e.InnerException?.Message ?? e.Message}");
        }
      }
    }

    public override ModuleSettings CreateSettings()
    {
      return new TFModFortRiseAccessibilitySettings();
    }
  }
}
