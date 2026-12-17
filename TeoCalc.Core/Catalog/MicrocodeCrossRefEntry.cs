using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeoCalc.Core.Catalog;
public sealed class MicrocodeCrossRefEntry
{
  [JsonPropertyName("HandlerId")]
  public string HandlerId { get; init; } = "";

  [JsonPropertyName("NonpareilMnemonic")]
  public string NonpareilMnemonic { get; init; } = "";

  [JsonPropertyName("PatentTerm")]
  public string PatentTerm { get; init; } = "";

  [JsonPropertyName("Verified")]
  public JsonElement Verified { get; init; }
}
