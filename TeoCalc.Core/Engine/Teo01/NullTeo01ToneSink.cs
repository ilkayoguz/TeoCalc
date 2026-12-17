
namespace TeoCalc.Core.Engine.Teo01;
/// <summary>No-op tone sink — audio is intentionally stubbed for Core.</summary>
public sealed class NullTeo01ToneSink : ITeo01ToneSink
{
  public static NullTeo01ToneSink Instance { get; } = new();

  public void Beep()
  {
  }

  public void Alarm()
  {
  }
}
