using TeoCalc.Core.Engine.Classic;
using TeoCalc.Rendering;
using TeoCalc.Rendering.Faceplate;

namespace TeoCalc.Core.Tests;
[TestClass]
public sealed class StudioMuseumKeycodesTests
{
  [TestMethod]
  public void FormatMachineDisplay_FusedRcl1_IsMuseumPair()
  {
    // TeoCalc fused byte 33 = RCL 1; museum W/PRGM shows RCL key 34 + digit 01.
    string display = StudioMuseumKeycodes.FormatMachineDisplay(33, "RCL 1", "HP-65");
    Assert.AreEqual("34 01", display);
  }

  [TestMethod]
  public void FormatMachineDisplay_FusedSto5_IsMuseumPair()
  {
    string display = StudioMuseumKeycodes.FormatMachineDisplay(45, "STO 5", "HP-65");
    Assert.AreEqual("33 05", display);
  }

  [TestMethod]
  public void FormatMachineDisplay_Digit_Uses00Through09()
  {
    Assert.AreEqual("04", StudioMuseumKeycodes.FormatMachineDisplay(20, "4", "HP-65"));
  }

  [TestMethod]
  public void FormatMachineDisplay_UnknownModel_FallsBackToTeoCalcByte()
  {
    Assert.AreEqual("33", StudioMuseumKeycodes.FormatMachineDisplay(33, "RCL 1", "HP-25"));
  }

  [TestMethod]
  public void FormatMachineDisplay_FusedRdown_IsMuseumGPlus8()
  {
    StudioListingView.Row row = new(
      Index: 3,
      Code: 13,
      Mnemonic: "RDOWN",
      SecondCode: null,
      SecondMnemonic: null,
      Kind: StudioListingView.MergeKind.Single);
    // g key museum + digit 08
    Assert.AreEqual("35 08", StudioMuseumKeycodes.FormatMachineDisplay(row, "HP-65"));
  }

  [TestMethod]
  public void FormatMachineDisplay_ShiftPair_GPlus7_IsMuseum35_07()
  {
    StudioListingView.Row row = new(
      Index: 5,
      Code: 8,
      Mnemonic: "g",
      SecondCode: 23,
      SecondMnemonic: "7",
      Kind: StudioListingView.MergeKind.ShiftPair);
    Assert.AreEqual("35 07", StudioMuseumKeycodes.FormatMachineDisplay(row, "HP-65"));
  }

  [TestMethod]
  public void FormatMachineDisplay_LabelPair_LblA_IsMuseumPair()
  {
    Assert.IsTrue(StudioMuseumKeycodes.TryMuseumCodeForCapFace("HP-65", "LBL", out string lbl));
    Assert.IsTrue(StudioMuseumKeycodes.TryMuseumCodeForCapFace("HP-65", "A", out string a));
    StudioListingView.Row row = new(
      Index: 2,
      Code: 43,
      Mnemonic: "LBL",
      SecondCode: 11,
      SecondMnemonic: "A",
      Kind: StudioListingView.MergeKind.LabelPair);
    Assert.AreEqual($"{lbl} {a}", StudioMuseumKeycodes.FormatMachineDisplay(row, "HP-65"));
  }

  [TestMethod]
  public void TryParseFusedStoRcl_AcceptsMergedSteps()
  {
    Assert.IsTrue(StudioMuseumKeycodes.TryParseFusedStoRcl("RCL 1", out string op, out int d));
    Assert.AreEqual("RCL", op);
    Assert.AreEqual(1, d);
    Assert.IsTrue(StudioMuseumKeycodes.TryParseFusedStoRcl("STO4", out op, out d));
    Assert.AreEqual("STO", op);
    Assert.AreEqual(4, d);
    Assert.IsTrue(StudioMuseumKeycodes.TryParseFusedStoRcl("RCL1", out op, out d));
    Assert.AreEqual("RCL", op);
    Assert.AreEqual(1, d);
    Assert.IsFalse(StudioMuseumKeycodes.TryParseFusedStoRcl("RCL 9", out _, out _));
    Assert.IsFalse(StudioMuseumKeycodes.TryParseFusedStoRcl("RCL", out _, out _));
  }
}
