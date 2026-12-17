using TeoCalc.Core.Engine.Classic;

namespace TeoCalc.Core.Firmware;
public sealed record FirmwareBatchSnapshot(
  int StepCount,
  int ProgramCounter,
  ushort Status,
  byte KeyBuffer,
  string? LastHandlerId,
  bool KeyLineHeld,
  FirmwareKeyCommand? ActiveKey,
  FirmwareDisplaySnapshot? Display,
  byte Rom,
  byte Grp,
  byte P,
  ClassicFirmwareDiagnostics? Classic = null);
