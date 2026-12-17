using TeoCalc.Core.Engine.Classic;

namespace TeoCalc.Core.Firmware;
public sealed record FirmwareDisplayChangedEventArgs(FirmwareDisplaySnapshot Snapshot)
{
  public string Text => Snapshot.Text;

  public bool Visible => Snapshot.Visible;
}
