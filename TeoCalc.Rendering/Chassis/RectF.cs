using System.Numerics;
using TeoCalc.Rendering.Faceplate;

namespace TeoCalc.Rendering;
public readonly record struct RectF(float X, float Y, float Width, float Height)
{
  public Vector2 Min => new(X, Y);

  public Vector2 Max => new(X + Width, Y + Height);

  public Vector2 Size => new(Width, Height);
}
