using System.Text.Json.Serialization;

namespace TeoCalc.Formats;
public sealed class TeoCardDataSection
{
  [JsonPropertyName("Registers")]
  public List<double> Registers { get; init; } = [];
}
