using TeoCalc.Core.Engine.Classic;

namespace TeoCalc.Core.Firmware;
public sealed record FirmwareDisplaySnapshot(
  string Text,
  bool Visible,
  bool BlankPulse,
  long Revision,
  long StepCount,
  int ProgramCounter);
