
namespace TeoCalc.Core.Firmware;
/// <summary>Hardware return stack for Machine debug (Classic/Act/Teo01: 2 slots).</summary>
public sealed record FirmwareCallStackSnapshot(
  IReadOnlyList<FirmwareCallStackSlot> Slots,
  int? StackPointer)
{
  public static FirmwareCallStackSnapshot FromHardware(
    IReadOnlyList<ushort> slots,
    int? stackPointer = null)
  {
    List<FirmwareCallStackSlot> list = new(slots.Count);
    int topIndex = stackPointer is int sp && slots.Count > 0
      ? (sp - 1) & (slots.Count - 1)
      : 0;
    for (int i = 0; i < slots.Count; i++)
    {
      list.Add(new FirmwareCallStackSlot(i, slots[i], IsTop: i == topIndex));
    }

    return new FirmwareCallStackSnapshot(list, stackPointer);
  }
}
