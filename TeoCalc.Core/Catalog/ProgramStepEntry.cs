using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeoCalc.Core.Catalog;
public sealed class ProgramStepEntry
{
  [JsonPropertyName("Code")]
  public int Code { get; init; }

  [JsonPropertyName("Mnemonic")]
  public string Mnemonic { get; init; } = "";

  [JsonPropertyName("StepId")]
  public string StepId { get; init; } = "";

  [JsonPropertyName("Title")]
  public string Title { get; init; } = "";
}
