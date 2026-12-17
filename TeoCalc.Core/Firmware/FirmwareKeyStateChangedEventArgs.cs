using TeoCalc.Core.Engine.Classic;

namespace TeoCalc.Core.Firmware;
public sealed record FirmwareKeyStateChangedEventArgs(FirmwareKeyCommand? Key, bool Held);
