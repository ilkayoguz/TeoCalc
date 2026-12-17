using System.Numerics;
using ImGuiNET;
using TeoCalc.Rendering;

namespace TeoCalc.Rendering.Faceplate;
public sealed class CalcKeyVisual
{
  public required string CapFace { get; init; }

  public CalcButtonStyle CapStyle { get; init; } = CalcButtonStyle.Black;

  public CalcButtonKind Kind { get; init; } = CalcButtonKind.Standard;

  public IReadOnlyList<CalcKeyAnnotation> Annotations { get; init; } = [];

  public uint? CapFaceInkOverride { get; init; }

  public uint? CapSkirtInkOverride { get; init; }

  /// <summary>When set (e.g. shift preview swapped primary onto CapAbove), overrides theme gold/blue ink.</summary>
  public uint? CapAboveInkOverride { get; init; }

  public static CalcKeyVisual FromLegacy(
    KeyLegendVisual legacy,
    CalcButtonStyle capStyle,
    CalcButtonKind kind,
    CalcModelDefinition? model = null)
  {
    CalcModelDefinition bindings = model ?? CalcModelCatalog.Hp65;
    CalcLabelAnchor fAnchor = CalcModifierPlacement.PrimaryAnchor(bindings, CalcModifierKey.F);
    CalcLabelAnchor gAnchor = CalcModifierPlacement.PrimaryAnchor(bindings, CalcModifierKey.G);
    bool dualCapAbove = fAnchor == CalcLabelAnchor.CapAbove
      && gAnchor == CalcLabelAnchor.CapAbove
      && !string.IsNullOrEmpty(legacy.GoldShift)
      && !string.IsNullOrEmpty(legacy.BlueShift);
    bool dualCapBelow = fAnchor == CalcLabelAnchor.CapBelow
      && gAnchor == CalcLabelAnchor.CapBelow
      && !string.IsNullOrEmpty(legacy.GoldShift)
      && !string.IsNullOrEmpty(legacy.BlueShift);
    bool spaceSavingCapAbove = dualCapAbove
      && CalcCapAboveComposite.IsSpaceSavingDualInk(legacy.GoldShift, legacy.BlueShift);
    // HP-67 CapBelow composites: trig SIN+^-1 and unit conversions R→/←P (same as CapAbove dual-ink).
    bool spaceSavingCapBelow = dualCapBelow
      && CalcCapAboveComposite.IsSpaceSavingDualInk(legacy.GoldShift, legacy.BlueShift);
    bool splitDualBand = (dualCapAbove && !spaceSavingCapAbove)
      || (dualCapBelow && !spaceSavingCapBelow);
    List<CalcKeyAnnotation> annotations = [];
    if (!string.IsNullOrEmpty(legacy.GoldShift))
    {
      CalcLabelAlign goldAlign = splitDualBand || !string.IsNullOrEmpty(legacy.GoldShiftRight)
        ? CalcLabelAlign.Left
        : CalcLabelAlign.Center;
      annotations.Add(CalcModifierPlacement.Annotate(
        bindings,
        CalcModifierKey.F,
        legacy.GoldShift,
        align: goldAlign));
    }

    if (!string.IsNullOrEmpty(legacy.GoldShiftRight))
    {
      annotations.Add(CalcModifierPlacement.Annotate(
        bindings,
        CalcModifierKey.F,
        legacy.GoldShiftRight,
        align: CalcLabelAlign.Right));
    }

    if (!string.IsNullOrEmpty(legacy.GoldInverseShift))
    {
      annotations.Add(CalcModifierPlacement.Annotate(
        bindings,
        CalcModifierKey.F,
        legacy.GoldInverseShift,
        CalcLabelAnchor.CapFace));
    }

    if (!string.IsNullOrEmpty(legacy.BlueShift))
    {
      CalcLabelAlign blueAlign = splitDualBand ? CalcLabelAlign.Right : CalcLabelAlign.Center;
      annotations.Add(CalcModifierPlacement.Annotate(
        bindings,
        CalcModifierKey.G,
        legacy.BlueShift,
        align: blueAlign));
    }

    if (!string.IsNullOrEmpty(legacy.BlackShift))
    {
      annotations.Add(CalcModifierPlacement.Annotate(bindings, CalcModifierKey.H, legacy.BlackShift));
    }

    return new CalcKeyVisual
    {
      CapFace = legacy.Primary,
      CapStyle = capStyle,
      Kind = kind,
      Annotations = annotations,
      CapSkirtInkOverride = !string.IsNullOrEmpty(legacy.BlackShift)
        ? CalcKeyLabelPalette.HShiftSkirtInk(capStyle, bindings.Id)
        : null,
    };
  }
}
