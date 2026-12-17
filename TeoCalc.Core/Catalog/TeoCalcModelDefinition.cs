using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeoCalc.Core.Catalog;

public sealed class TeoCalcModelDefinition
{
  [JsonPropertyName("Model")]
  public string Model { get; init; } = "";

  [JsonPropertyName("DisplayName")]
  public string DisplayName { get; init; } = "";

  [JsonPropertyName("Family")]
  public string Family { get; init; } = "";

  [JsonPropertyName("Hardware")]
  public TeoCalcModelHardware Hardware { get; init; } = new();

  [JsonPropertyName("Program")]
  public TeoCalcModelProgram? Program { get; init; }

  [JsonPropertyName("Firmware")]
  public TeoCalcModelFirmware Firmware { get; init; } = new();

  /// <summary>Optional faceplate/UI metadata; when absent, Rendering applies family heuristics.</summary>
  [JsonPropertyName("Faceplate")]
  public TeoCalcModelFaceplate? Faceplate { get; init; }

  public static TeoCalcModelDefinition Load(string path)
  {
    string json = File.ReadAllText(path);
    TeoCalcModelDefinition? model = JsonSerializer.Deserialize<TeoCalcModelDefinition>(json, JsonOptions);
    return model ?? throw new InvalidDataException($"Failed to load {path}");
  }

  private static JsonSerializerOptions JsonOptions => new()
  {
    PropertyNameCaseInsensitive = true,
  };
}
