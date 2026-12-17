using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeoCalc.Core.Catalog;
public sealed class TeoCalcModelProgram
{
  [JsonPropertyName("MaxSteps")]
  public int MaxSteps { get; init; }

  [JsonPropertyName("Vocabulary")]
  public string Vocabulary { get; init; } = "";
}
