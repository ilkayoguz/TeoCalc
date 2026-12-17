namespace TeoCalc.Core.Engine.Teo01;

/// <summary>
/// Optional tone hook for T-01 alarm / stopwatch events.
/// Default is <see cref="NullTeo01ToneSink"/>; hosts wire via <c>CalcFirmwareBootstrap.Teo01ToneSink</c>.
/// </summary>
public interface ITeo01ToneSink
{
  /// <summary>Short beep (e.g. stopwatch underflow).</summary>
  void Beep();

  /// <summary>Alarm notification tone.</summary>
  void Alarm();
}
