using TeoCalc.Core.Engine.Act;
using TeoCalc.Core.Engine.Classic;

namespace TeoCalc.Core.Engine.Teo67;
/// <summary>Optional MODE line payload for card files.</summary>
public sealed record Teo67CardMode(
  string Angle,
  string Display,
  int Digits,
  byte FlagsHi,
  byte FlagsLo);
