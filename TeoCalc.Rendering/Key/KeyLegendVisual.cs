using System.Numerics;
using ImGuiNET;

namespace TeoCalc.Rendering;
/// <summary>Legacy key legend DTO — prefer <see cref="Faceplate.CalcKeyVisual"/> / <see cref="Faceplate.CalcKeyComponent"/>.</summary>
public readonly record struct KeyLegendVisual(
  string Primary,
  string? GoldShift = null,
  string? BlueShift = null,
  string? GoldInverseShift = null,
  /// <summary>Optional second CapAbove gold legend (right-aligned; e.g. HP-31E ENTER PREFIX).</summary>
  string? GoldShiftRight = null,
  /// <summary>HP-34C h-shift CapSkirt (black ink).</summary>
  string? BlackShift = null,
  FaceplateLabelStyle LabelStyle = FaceplateLabelStyle.Normal);
