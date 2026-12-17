using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeoCalc.Core.Catalog;
public sealed class MicrocodeHandlerEntry
{
  [JsonPropertyName("HandlerId")]
  public string HandlerId { get; init; } = "";

  [JsonPropertyName("Mnemonic")]
  public string Mnemonic { get; init; } = "";

  [JsonPropertyName("OpcodeAlias")]
  public string OpcodeAlias { get; init; } = "";

  [JsonPropertyName("Title")]
  public string Title { get; init; } = "";
}
