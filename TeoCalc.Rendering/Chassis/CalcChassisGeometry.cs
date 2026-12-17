using System.Numerics;
using TeoCalc.Rendering.Faceplate;

namespace TeoCalc.Rendering;

/// <summary>Calculator chassis proportions from a <see cref="CalcBodyLayout"/>.</summary>
public static class CalcChassisGeometry
{
  public static CalcChassisMetrics Fit(Vector2 available, CalcBodyLayout layout)
  {
    float scale = Math.Min(available.X / layout.ReferenceWidth, available.Y / layout.ReferenceHeight);
    if (!float.IsFinite(scale) || scale <= 0f)
    {
      scale = 1f;
    }

    return new CalcChassisMetrics(layout, scale);
  }

  public static CalcChassisMetrics FitHp65(Vector2 available) =>
    Fit(available, Hp65CalcBodyLayout.Instance);
}
