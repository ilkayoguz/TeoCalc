using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeoCalc.Core.Catalog;
public sealed class TeoCalcModelFirmware
{
  [JsonPropertyName("RomBinary")]
  public string RomBinary { get; init; } = "";

  [JsonPropertyName("RomListing")]
  public string RomListing { get; init; } = "";

  [JsonPropertyName("RomMap")]
  public string RomMap { get; init; } = "";

  [JsonPropertyName("HandlerCatalog")]
  public string HandlerCatalog { get; init; } = "";
}
