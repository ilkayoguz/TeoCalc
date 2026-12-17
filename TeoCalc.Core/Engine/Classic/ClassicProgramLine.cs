using System.Globalization;
using System.Text;

namespace TeoCalc.Core.Engine.Classic;
/// <summary>One user-program step: address, internal machine byte, and resolved mnemonic.</summary>
public readonly record struct ClassicProgramLine(int Index, byte Code, string Mnemonic)
{
  public string Body(ClassicProgramListingStyle style) =>
    style == ClassicProgramListingStyle.Machine
      ? Code.ToString(CultureInfo.InvariantCulture)
      : (string.IsNullOrEmpty(Mnemonic) ? $"#{Code}" : Mnemonic);

  public string Format(ClassicProgramListingStyle style) =>
    $"{Index,3}  {Body(style)}";

  public override string ToString() => Format(ClassicProgramListingStyle.Mnemonic);
}
