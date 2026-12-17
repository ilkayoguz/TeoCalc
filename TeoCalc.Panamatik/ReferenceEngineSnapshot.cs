
namespace TeoCalc.ReferenceEmulator;
public readonly record struct ReferenceEngineSnapshot(
  ushort ProgramCounter,
  ushort Status,
  byte KeyBuffer,
  byte Flags,
  byte P,
  byte Rom,
  byte Grp);
