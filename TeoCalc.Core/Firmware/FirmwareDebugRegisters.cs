
namespace TeoCalc.Core.Firmware;
/// <summary>Optional register bank exposed by native gateways for debug UI / DUMP.</summary>
public sealed record FirmwareDebugRegisters(
  IReadOnlyList<FirmwareRegisterDigest> Working);
