
namespace TeoCalc.Core.Engine.Classic;
public readonly struct ClassicLedDisplaySlot
{
  public static ClassicLedDisplaySlot Blank => new(ClassicLedSlotKind.Blank, 0);

  public static ClassicLedDisplaySlot Minus => new(ClassicLedSlotKind.Minus, 0);

  public static ClassicLedDisplaySlot DecimalPoint => new(ClassicLedSlotKind.DecimalPoint, 0);

  public ClassicLedSlotKind Kind { get; }

  public byte Digit { get; }

  private ClassicLedDisplaySlot(ClassicLedSlotKind kind, byte digit)
  {
    Kind = kind;
    Digit = digit;
  }

  public static ClassicLedDisplaySlot FromDigit(byte mantissa) =>
    new(ClassicLedSlotKind.Digit, mantissa);
}
