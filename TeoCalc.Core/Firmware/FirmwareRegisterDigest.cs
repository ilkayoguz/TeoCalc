
namespace TeoCalc.Core.Firmware;
/// <summary>Compact working-register digests for the DEBUG/TRACE panel.</summary>
public sealed record FirmwareRegisterDigest(
  string Name,
  string DigitsHex);
