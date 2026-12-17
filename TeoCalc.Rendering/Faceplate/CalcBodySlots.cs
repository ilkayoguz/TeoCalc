using System.Numerics;

namespace TeoCalc.Rendering.Faceplate;
public readonly record struct CalcBodySlots(
  RectF Display,
  RectF Switches,
  RectF Keypad,
  RectF Logo);
