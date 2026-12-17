
namespace TeoCalc.Formats;
/// <summary>Optional calculator mode carried with a T-67 card snapshot.</summary>
public sealed record Teo67CardModeSnapshot(
  string Angle,
  string Display,
  int Digits,
  byte FlagsHi,
  byte FlagsLo);
