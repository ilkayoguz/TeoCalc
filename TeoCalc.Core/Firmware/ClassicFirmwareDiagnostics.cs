using TeoCalc.Core.Engine.Classic;

namespace TeoCalc.Core.Firmware;
/// <summary>ClassicCpu-only batch diagnostics; null on emulator / non-Classic gateways.</summary>
public sealed record ClassicFirmwareDiagnostics(
  ClassicCpuFlags Flags,
  ClassicKeyInputState KeyInputState,
  int BranchOffset,
  int KeysToRomAddressCount,
  int BufferToRomAddressCount,
  bool KeyAvailable);
