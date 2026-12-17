using TeoCalc.Core.Engine.Classic;

namespace TeoCalc.Core.Firmware;
public sealed record FirmwareKeyProcessedEventArgs(
  FirmwareKeyCommand Key,
  string DisplayText,
  bool DisplayVisible);
