using TeoCalc.Core.Engine.Classic;
using TeoCalc.Rendering;
using TeoCalc.Rendering.Faceplate;

namespace TeoCalc.Core.Tests;
[TestClass]
public sealed class StudioShiftLegendTests
{
  [TestMethod]
  public void TryResolve_GPlus4_YieldsReciprocalBlueLegend()
  {
    Assert.IsTrue(
      StudioShiftLegend.TryResolve(
        "HP-65", "g", "4", out string legend, out StudioShiftLegend.ShiftKind kind));
    Assert.AreEqual("1/x", legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.Blue, kind);
  }

  [TestMethod]
  public void TryResolve_GPlus7_YieldsSwapBlueLegend()
  {
    Assert.IsTrue(
      StudioShiftLegend.TryResolve(
        "HP-65", "g", "7", out string legend, out StudioShiftLegend.ShiftKind kind));
    Assert.AreEqual("x↔y", legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.Blue, kind);
  }

  [TestMethod]
  public void TryResolve_FPlus4_YieldsSinGold()
  {
    Assert.IsTrue(
      StudioShiftLegend.TryResolve(
        "HP-65", "f", "4", out string legend, out StudioShiftLegend.ShiftKind kind));
    Assert.AreEqual("SIN", legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.Gold, kind);
  }

  [TestMethod]
  public void TryResolve_FInversePlus4_YieldsArcsin()
  {
    Assert.IsTrue(
      StudioShiftLegend.TryResolve(
        "HP-65", "f-1", "4", out string legend, out StudioShiftLegend.ShiftKind kind));
    Assert.AreEqual("SIN^-1", legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.GoldInverse, kind);
  }

  [TestMethod]
  public void TryResolve_Hp65_UnicodeLegends_MatchFaceplateCapAboveCapSkirt()
  {
    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "g", "DSP", out string ne, out _));
    Assert.AreEqual("x≠y", ne);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "g", "GTO", out string le, out _));
    Assert.AreEqual("x≤y", le);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "f", "9", out string sqrt, out _));
    Assert.AreEqual("√x", sqrt);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "f-1", "9", out string sq, out _));
    Assert.AreEqual("x²", sq);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "g", "8", out string rdn, out _));
    Assert.AreEqual("R↓", rdn);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "g", "9", out string rup, out _));
    Assert.AreEqual("R↑", rup);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "g", "2", out string pi, out _));
    Assert.AreEqual("π", pi);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "f", "1", out string r2p, out _));
    Assert.AreEqual("R→P", r2p);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "f-1", "1", out string p2r, out _));
    Assert.AreEqual("P→R", p2r);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "f", "3", out string dms, out _));
    Assert.AreEqual("→D.MS", dms);

    Assert.IsTrue(StudioShiftLegend.TryResolve("HP-65", "f", "0", out string oct, out _));
    Assert.AreEqual("→OCT", oct);
  }

  [TestMethod]
  public void TryResolve_Hp65_ShiftLegends_AreFaceplateStrings()
  {
    string[] digits = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", ".", "-", "+", "*", "/",
      "ENTER", "CHS", "EEX", "CLX", "DSP", "GTO", "LBL", "RTN", "SST", "R/S"];
    string[] prefixes = ["f", "g", "f-1"];
    foreach (string prefix in prefixes)
    {
      foreach (string key in digits)
      {
        if (!StudioShiftLegend.TryResolve("HP-65", prefix, key, out string legend, out _))
        {
          continue;
        }

        Assert.IsFalse(string.IsNullOrWhiteSpace(legend), $"Empty legend for {prefix}+{key}");
        // Resolve must not strip to ASCII mnemonics like RDOWN / SQRT.
        Assert.AreNotEqual("RDOWN", legend);
        Assert.AreNotEqual("SQRT", legend);
        Assert.AreNotEqual("PI", legend);
      }
    }
  }

  [TestMethod]
  public void ToAsciiSafe_MapsFaceplateUnicodeSnapshots()
  {
    Assert.AreEqual("x<>y", StudioShiftLegend.ToAsciiSafe("x↔y"));
    Assert.AreEqual("x<=y", StudioShiftLegend.ToAsciiSafe("x≤y"));
    Assert.AreEqual("x!=y", StudioShiftLegend.ToAsciiSafe("x≠y"));
    Assert.AreEqual("SQRT", StudioShiftLegend.ToAsciiSafe("√x"));
    Assert.AreEqual("PI", StudioShiftLegend.ToAsciiSafe("π"));
    Assert.AreEqual("1/x", StudioShiftLegend.ToAsciiSafe("1/x"));
    Assert.AreEqual("SIN^-1", StudioShiftLegend.ToAsciiSafe("SIN^-1"));
    Assert.AreEqual("E+", StudioShiftLegend.ToAsciiSafe("Σ+"));
    Assert.AreEqual("P<>S", StudioShiftLegend.ToAsciiSafe("P↔S"));
    Assert.AreEqual("R->P", StudioShiftLegend.ToAsciiSafe("R→P"));
    Assert.AreEqual("RDOWN", StudioShiftLegend.ToAsciiSafe("R↓"));
  }

  [TestMethod]
  public void IsShiftPrefix_IncludesH()
  {
    Assert.IsTrue(StudioShiftLegend.IsShiftPrefix("h"));
    Assert.AreEqual(StudioShiftLegend.ShiftKind.Black, StudioShiftLegend.KindForPrefix("h"));
  }

  [TestMethod]
  public void NormalizeLabel_MapsFaceplateGlyphs()
  {
    Assert.AreEqual("f-1", StudioShiftLegend.NormalizeLabel("f⁻¹"));
    Assert.AreEqual(".", StudioShiftLegend.NormalizeLabel("·"));
    Assert.AreEqual("*", StudioShiftLegend.NormalizeLabel("×"));
  }

  [TestMethod]
  public void TryExpandFusedMnemonic_Rdown_IsGPlus8()
  {
    Assert.IsTrue(
      StudioShiftLegend.TryExpandFusedMnemonic(
        "HP-65",
        "RDOWN",
        out string prefix,
        out string key,
        out string legend,
        out StudioShiftLegend.ShiftKind kind));
    Assert.AreEqual("g", prefix);
    Assert.AreEqual("8", key);
    Assert.AreEqual("R↓", legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.Blue, kind);
  }

  [TestMethod]
  public void TryExpandFusedMnemonic_XSwap_IsGPlus7()
  {
    Assert.IsTrue(
      StudioShiftLegend.TryExpandFusedMnemonic(
        "HP-65",
        "X<>Y",
        out string prefix,
        out string key,
        out string legend,
        out _));
    Assert.AreEqual("g", prefix);
    Assert.AreEqual("7", key);
    Assert.AreEqual("x↔y", legend);
  }

  [TestMethod]
  public void TryExpandFusedMnemonic_Lstx_IsGPlus0()
  {
    Assert.IsTrue(
      StudioShiftLegend.TryExpandFusedMnemonic(
        "HP-65",
        "LSTX",
        out string prefix,
        out string key,
        out string legend,
        out _));
    Assert.AreEqual("g", prefix);
    Assert.AreEqual("0", key);
    Assert.AreEqual("LST X", legend);
  }

  [TestMethod]
  public void TryExpandFusedMnemonic_Nop_IsGPlus1()
  {
    Assert.IsTrue(
      StudioShiftLegend.TryExpandFusedMnemonic(
        "HP-65",
        "NOP",
        out string prefix,
        out string key,
        out string legend,
        out _));
    Assert.AreEqual("g", prefix);
    Assert.AreEqual("1", key);
    Assert.AreEqual("NOP", legend);
  }

  [TestMethod]
  public void TryExpandFusedMnemonic_PrimaryCapFace_DoesNotExpand()
  {
    Assert.IsFalse(
      StudioShiftLegend.TryExpandFusedMnemonic(
        "HP-65", "RCL", out _, out _, out _, out _));
    Assert.IsFalse(
      StudioShiftLegend.TryExpandFusedMnemonic(
        "HP-65", "ENTER", out _, out _, out _, out _));
  }
}
