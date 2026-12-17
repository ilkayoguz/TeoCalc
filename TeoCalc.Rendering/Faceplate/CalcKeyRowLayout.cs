using System.Numerics;
using ImGuiNET;
using TeoCalc.Rendering;

namespace TeoCalc.Rendering.Faceplate;
public static class CalcKeyRowLayout
{
  public static void ApplyRowBands(
    IReadOnlyList<CalcKeyVisual> visuals,
    Vector2[] slotMins,
    Vector2[] slotMaxs,
    Vector2[] capMins,
    Vector2[] capMaxs,
    float scale,
    CalcModelDefinition? model = null)
  {
    if (visuals.Count == 0)
    {
      return;
    }

    float maxAbove = 0f;
    float maxBelow = 0f;
    for (int i = 0; i < visuals.Count; i++)
    {
      CalcKeyMetrics metrics = CalcKeyComponent.Measure(slotMins[i], slotMaxs[i], visuals[i], scale);
      maxAbove = MathF.Max(maxAbove, metrics.AboveBandHeight);
      maxBelow = MathF.Max(maxBelow, metrics.BelowBandHeight);
    }

    // Empty CapAbove keys share the row’s top band so gold labels stay aligned.
    // CapSkirt lives on the key etek (inside CapHeight); CapBelow alone needs the bottom band.
    // When the model reserves CapAbove (Measure always budgets LabelAboveRef), every row must
    // shrink CapFace by that band — even digit rows with no legends — or CapFace heights diverge.
    // CapBelow-only models (HP-67) still skip an empty CapAbove gutter.
    if (model is not null)
    {
      if (CalcModifierPlacement.ReservesCapAboveBand(model))
      {
        maxAbove = MathF.Max(maxAbove, CalcKeyPanelComponent.LabelAboveRef * scale);
      }

      if (CalcModifierPlacement.ReservesCapBelowBand(model))
      {
        maxBelow = MathF.Max(maxBelow, CalcKeyPanelComponent.LabelBelowRef * scale);
      }
    }
    else if (CalcModernBody.IsActive)
    {
      if (maxAbove > 0f)
      {
        maxAbove = MathF.Max(maxAbove, CalcKeyPanelComponent.LabelAboveRef * scale);
      }

      if (maxBelow > 0f)
      {
        maxBelow = MathF.Max(maxBelow, CalcKeyPanelComponent.LabelBelowRef * scale);
      }
    }

    for (int i = 0; i < visuals.Count; i++)
    {
      capMins[i] = new Vector2(slotMins[i].X, slotMins[i].Y + maxAbove);
      capMaxs[i] = new Vector2(slotMaxs[i].X, slotMaxs[i].Y - maxBelow);
    }
  }
}
