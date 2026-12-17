using System.Numerics;
using ImGuiNET;
using TeoCalc.Rendering;

namespace TeoCalc.Rendering.Faceplate;
public readonly record struct CalcKeyMetrics(
  float AboveBandHeight,
  float BelowBandHeight,
  Vector2 CapMin,
  Vector2 CapMax);
