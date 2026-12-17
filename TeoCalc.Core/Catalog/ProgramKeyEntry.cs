using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeoCalc.Core.Catalog;
public sealed class ProgramKeyEntry
{
  [JsonPropertyName("Index")]
  public int Index { get; init; }

  [JsonPropertyName("Char")]
  public string Char { get; init; } = "";

  [JsonPropertyName("KeyCode")]
  public int KeyCode { get; init; }
}
