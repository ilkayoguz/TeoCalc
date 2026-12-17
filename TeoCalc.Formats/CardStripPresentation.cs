
namespace TeoCalc.Formats;
/// <summary>Strip captions (A–E) plus whether each column has a matching <c>LBL</c> subroutine.</summary>
public sealed class CardStripPresentation
{
  public string[] Captions { get; init; } = ["", "", "", "", ""];

  public bool[] Enabled { get; init; } = [true, true, true, true, true];
}
