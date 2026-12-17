namespace TeoCalc.Formats;

/// <summary>Mag-card style program + register snapshot for ACT HasCardSlot models (T-67 packing).</summary>
public sealed record Teo67CardSnapshot(
  IReadOnlyList<byte> ProgramCodes,
  IReadOnlyList<double> Registers,
  Teo67CardModeSnapshot? Mode = null)
{
  public const int DefaultProgramCapacity = 224;

  public const int DefaultRegisterCount = 26;
}
