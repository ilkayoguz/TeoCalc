
namespace TeoCalc.Core.Firmware;
/// <summary>One hardware return-stack slot.</summary>
/// <param name="Index">Slot index (0 = Ret0 / Stack[0]).</param>
/// <param name="Address">Saved return address.</param>
/// <param name="IsTop">True for the slot Return would pop next (when known).</param>
public sealed record FirmwareCallStackSlot(
  int Index,
  ushort Address,
  bool IsTop);
