using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeoCalc.Core.Catalog;
public sealed class MicrocodeMapEntry
{
  [JsonPropertyName("Address")]
  public int Address { get; init; }

  [JsonPropertyName("AddressHex")]
  public string AddressHex { get; init; } = "";

  [JsonPropertyName("RomWord")]
  public int RomWord { get; init; }

  [JsonPropertyName("RomWordHex")]
  public string RomWordHex { get; init; } = "";

  [JsonPropertyName("Mnemonic")]
  public string Mnemonic { get; init; } = "";

  [JsonPropertyName("HandlerId")]
  public string HandlerId { get; init; } = "";

  [JsonPropertyName("Title")]
  public string Title { get; init; } = "";

  [JsonPropertyName("OpcodeAlias")]
  public string OpcodeAlias { get; init; } = "";
}
