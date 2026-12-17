using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeoCalc.Core.Catalog;
public sealed class TeoCalcModelHardware
{
  [JsonPropertyName("ButtonCount")]
  public int ButtonCount { get; init; }

  [JsonPropertyName("RamBytes")]
  public int RamBytes { get; init; } = 448;

  [JsonPropertyName("RegisterDigits")]
  public int RegisterDigits { get; init; } = 14;

  [JsonPropertyName("ProgramRamBase")]
  public int ProgramRamBase { get; init; }

  [JsonPropertyName("RomWordCount")]
  public int RomWordCount { get; init; }
}
