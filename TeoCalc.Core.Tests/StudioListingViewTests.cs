using TeoCalc.Core.Engine.Classic;
using TeoCalc.Rendering;
using TeoCalc.Rendering.Faceplate;

namespace TeoCalc.Core.Tests;
[TestClass]
public sealed class StudioListingViewTests
{
  [TestMethod]
  public void Build_HidesStartAndPtr()
  {
    ClassicProgramLine[] lines =
    [
      new(0, ClassicProgramCodes.Start, "START"),
      new(1, ClassicProgramCodes.Pointer, "PTR"),
      new(2, ClassicProgramCodes.Label, "LBL"),
      new(3, 1, "A"),
      new(4, 1, "1"),
      new(5, 24, "RTN"),
    ];

    IReadOnlyList<StudioListingView.Row> rows = StudioListingView.Build(lines);
    Assert.IsTrue(rows.Count >= 1);
    Assert.AreEqual(StudioListingView.MergeKind.LabelPair, rows[0].Kind);
    Assert.AreEqual("LBL A", rows[0].DisplayMnemonic);
    // RAM address of first user step remains 2 (0=START, 1=PTR). Studio # uses
    // DisplayStepNumber (1-based filtered span), not the RAM Index.
    Assert.AreEqual(2, rows[0].Index);
    Assert.AreEqual(1, StudioListingView.DisplayStepNumber(rows, 0));
    Assert.IsFalse(rows.Any(r =>
      string.Equals(r.Mnemonic, "START", StringComparison.OrdinalIgnoreCase)
      || string.Equals(r.Mnemonic, "PTR", StringComparison.OrdinalIgnoreCase)));
  }

  [TestMethod]
  public void DisplayStepNumber_FusedStoRegister_AdvancesByTwo()
  {
    IReadOnlyList<StudioListingView.Row> rows =
    [
      new(0, ClassicProgramCodes.Label, "LBL", 11, "A", StudioListingView.MergeKind.LabelPair),
      new(2, 45, "STO 1", null, null, StudioListingView.MergeKind.Single),
      new(3, 1, "2", null, null, StudioListingView.MergeKind.Single),
      new(4, 45, "STO 2", null, null, StudioListingView.MergeKind.Single),
    ];

    Assert.AreEqual(2, rows[1].StepSpan);
    Assert.AreEqual(1, StudioListingView.DisplayStepNumber(rows, 0));
    Assert.AreEqual(3, StudioListingView.DisplayStepNumber(rows, 1));
    Assert.AreEqual(5, StudioListingView.DisplayStepNumber(rows, 2));
    Assert.AreEqual(6, StudioListingView.DisplayStepNumber(rows, 3));
  }

  [TestMethod]
  public void Build_MergesGtoTargetPair()
  {
    ClassicProgramLine[] lines =
    [
      new(0, ClassicProgramCodes.Label, "LBL"),
      new(1, 11, "A"),
      new(2, 22, "GTO"),
      new(3, 1, "1"),
      new(4, 24, "RTN"),
    ];

    IReadOnlyList<StudioListingView.Row> rows = StudioListingView.Build(lines);
    Assert.AreEqual(2, rows.Count(r => r.Kind != StudioListingView.MergeKind.LabelPair));
    StudioListingView.Row branch = rows.First(r => r.DisplayMnemonic.StartsWith("GTO", StringComparison.OrdinalIgnoreCase));
    Assert.AreEqual(StudioListingView.MergeKind.BranchPair, branch.Kind);
    Assert.AreEqual("GTO 1", branch.DisplayMnemonic);
    Assert.AreEqual(2, branch.StepSpan);
  }

  [TestMethod]
  public void DisplayStepNumber_AdvancesByStepSpan_OnMergedPairs()
  {
    // LBL+A (span 2) → #1; next single → #3; shift pair (span 2) → #4; last → #6
    IReadOnlyList<StudioListingView.Row> rows =
    [
      new(0, ClassicProgramCodes.Label, "LBL", 11, "A", StudioListingView.MergeKind.LabelPair),
      new(2, 1, "1", null, null, StudioListingView.MergeKind.Single),
      new(3, 8, "g", 22, "GTO", StudioListingView.MergeKind.ShiftPair),
      new(5, 24, "RTN", null, null, StudioListingView.MergeKind.Single),
    ];

    Assert.AreEqual(2, rows[0].StepSpan);
    Assert.AreEqual(1, rows[1].StepSpan);
    Assert.AreEqual(2, rows[2].StepSpan);
    Assert.AreEqual(1, StudioListingView.DisplayStepNumber(rows, 0));
    Assert.AreEqual(3, StudioListingView.DisplayStepNumber(rows, 1));
    Assert.AreEqual(4, StudioListingView.DisplayStepNumber(rows, 2));
    Assert.AreEqual(6, StudioListingView.DisplayStepNumber(rows, 3));
    Assert.AreEqual(6, StudioListingView.MaxDisplayStepNumber(rows));
  }

  [TestMethod]
  public void Build_MergesShiftPair_GPlus7()
  {
    ClassicProgramLine[] lines =
    [
      new(0, 8, "g"),
      new(1, 23, "7"),
      new(2, 34, "R/S"),
    ];

    IReadOnlyList<StudioListingView.Row> rows = StudioListingView.Build(lines);
    Assert.AreEqual(2, rows.Count);
    Assert.AreEqual(StudioListingView.MergeKind.ShiftPair, rows[0].Kind);
    Assert.AreEqual("g 7", rows[0].DisplayMnemonic);
    Assert.AreEqual(StudioListingView.MergeKind.Single, rows[1].Kind);
  }

  [TestMethod]
  public void ResolvePaint_Rdown_ExpandsToGPlus8AndLegend()
  {
    StudioListingView.Row row = new(
      Index: 3,
      Code: 13,
      Mnemonic: "RDOWN",
      SecondCode: null,
      SecondMnemonic: null,
      Kind: StudioListingView.MergeKind.Single);
    StudioListingView.Paint paint = StudioListingView.ResolvePaint(row, "HP-65");
    Assert.AreEqual("g 8", paint.KeysMnemonic);
    Assert.AreEqual("R↓", paint.Legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.Blue, paint.LegendKind);
  }

  [TestMethod]
  public void ResolvePaint_Rcl1_KeepsKeycaps_NoShiftLegend()
  {
    StudioListingView.Row row = new(
      Index: 4,
      Code: 33,
      Mnemonic: "RCL 1",
      SecondCode: null,
      SecondMnemonic: null,
      Kind: StudioListingView.MergeKind.Single);
    StudioListingView.Paint paint = StudioListingView.ResolvePaint(row, "HP-65");
    Assert.AreEqual("RCL 1", paint.KeysMnemonic);
    Assert.AreEqual(string.Empty, paint.Legend);
  }

  [TestMethod]
  public void ResolvePaint_ShiftPair_GPlus4_LegendIs1OverX()
  {
    StudioListingView.Row row = new(
      Index: 1,
      Code: 8,
      Mnemonic: "g",
      SecondCode: 20,
      SecondMnemonic: "4",
      Kind: StudioListingView.MergeKind.ShiftPair);
    StudioListingView.Paint paint = StudioListingView.ResolvePaint(row, "HP-65");
    Assert.AreEqual("g 4", paint.KeysMnemonic);
    Assert.AreEqual("1/x", paint.Legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.Blue, paint.LegendKind);
  }

  [TestMethod]
  public void ResolvePaint_LabelPair_LblA_ShowsStripCaptionAsCardStrip()
  {
    string[] captions = ["+123", "", "", "", ""];
    StudioListingView.Row row = new(
      Index: 2,
      Code: 43,
      Mnemonic: "LBL",
      SecondCode: 11,
      SecondMnemonic: "A",
      Kind: StudioListingView.MergeKind.LabelPair);
    StudioListingView.Paint paint = StudioListingView.ResolvePaint(row, "HP-65", captions);
    Assert.AreEqual("LBL A", paint.KeysMnemonic);
    Assert.AreEqual("+123", paint.Legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.CardStrip, paint.LegendKind);
  }

  [TestMethod]
  public void ResolvePaint_LabelPair_NoCaption_LegendEmpty()
  {
    string[] captions = ["+123", "", "", "", ""];
    StudioListingView.Row row = new(
      Index: 4,
      Code: 43,
      Mnemonic: "LBL",
      SecondCode: 12,
      SecondMnemonic: "B",
      Kind: StudioListingView.MergeKind.LabelPair);
    StudioListingView.Paint paint = StudioListingView.ResolvePaint(row, "HP-65", captions);
    Assert.AreEqual("LBL B", paint.KeysMnemonic);
    Assert.AreEqual(string.Empty, paint.Legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.None, paint.LegendKind);
  }

  [TestMethod]
  public void ResolvePaint_LabelPair_NoCard_FallsBackToBuiltInStripLegends()
  {
    StudioListingView.Row rowA = new(
      Index: 2,
      Code: 43,
      Mnemonic: "LBL",
      SecondCode: 11,
      SecondMnemonic: "A",
      Kind: StudioListingView.MergeKind.LabelPair);
    StudioListingView.Paint paintA = StudioListingView.ResolvePaint(rowA, "HP-65", cardStripCaptions: null);
    Assert.AreEqual("LBL A", paintA.KeysMnemonic);
    Assert.AreEqual("1/x", paintA.Legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.NoCardStrip, paintA.LegendKind);

    StudioListingView.Row rowB = new(
      Index: 4,
      Code: 43,
      Mnemonic: "LBL",
      SecondCode: 12,
      SecondMnemonic: "B",
      Kind: StudioListingView.MergeKind.LabelPair);
    StudioListingView.Paint paintB = StudioListingView.ResolvePaint(rowB, "HP-65");
    Assert.AreEqual("\u221ax", paintB.Legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.NoCardStrip, paintB.LegendKind);

    StudioListingView.Row rowC = new(
      Index: 6,
      Code: 43,
      Mnemonic: "LBL",
      SecondCode: 13,
      SecondMnemonic: "C",
      Kind: StudioListingView.MergeKind.LabelPair);
    Assert.AreEqual("y^x", StudioListingView.ResolvePaint(rowC, "HP-65").Legend);

    StudioListingView.Row rowD = new(
      Index: 8,
      Code: 43,
      Mnemonic: "LBL",
      SecondCode: 14,
      SecondMnemonic: "D",
      Kind: StudioListingView.MergeKind.LabelPair);
    Assert.AreEqual("R\u2193", StudioListingView.ResolvePaint(rowD, "HP-65").Legend);

    StudioListingView.Row rowE = new(
      Index: 10,
      Code: 43,
      Mnemonic: "LBL",
      SecondCode: 15,
      SecondMnemonic: "E",
      Kind: StudioListingView.MergeKind.LabelPair);
    StudioListingView.Paint paintE = StudioListingView.ResolvePaint(rowE, "HP-65");
    Assert.AreEqual("x\u2194y", paintE.Legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.NoCardStrip, paintE.LegendKind);
  }

  [TestMethod]
  public void ResolvePaint_FusedLblA_ShowsStripCaption()
  {
    string[] captions = ["+123", "GTO1", "", "", ""];
    StudioListingView.Row row = new(
      Index: 2,
      Code: 43,
      Mnemonic: "LBL A",
      SecondCode: null,
      SecondMnemonic: null,
      Kind: StudioListingView.MergeKind.Single);
    StudioListingView.Paint paint = StudioListingView.ResolvePaint(row, "HP-65", captions);
    Assert.AreEqual("LBL A", paint.KeysMnemonic);
    Assert.AreEqual("+123", paint.Legend);
    Assert.AreEqual(StudioShiftLegend.ShiftKind.CardStrip, paint.LegendKind);
  }

  [TestMethod]
  public void FilterForClipboard_DropsRuntimeMarkers()
  {
    ClassicProgramLine[] lines =
    [
      new(0, ClassicProgramCodes.Start, "START"),
      new(1, 43, "LBL"),
      new(2, ClassicProgramCodes.Pointer, "PTR"),
      new(3, 1, "A"),
    ];

    ClassicProgramLine[] filtered = StudioListingView.FilterForClipboard(lines).ToArray();
    Assert.AreEqual(2, filtered.Length);
    Assert.AreEqual("LBL", filtered[0].Mnemonic);
    Assert.AreEqual("A", filtered[1].Mnemonic);
  }

  [TestMethod]
  public void ResolvePointerHighlight_SkipsHiddenPtr()
  {
    ClassicProgramLine[] lines =
    [
      new(0, ClassicProgramCodes.Start, "START"),
      new(1, ClassicProgramCodes.Pointer, "PTR"),
      new(2, 43, "LBL"),
      new(3, 1, "A"),
      new(4, 1, "1"),
      new(5, 24, "RTN"),
    ];
    IReadOnlyList<StudioListingView.Row> rows = StudioListingView.Build(lines);
    Assert.AreEqual(2, StudioListingView.ResolvePointerHighlightIndex(lines, rows));
  }

  [TestMethod]
  public void ContainsIndex_FusedSingle_DoesNotStealNextRamIndex()
  {
    // Display StepSpan is 2 for fused RCL 1, but RAM is one byte at Index 5.
    StudioListingView.Row fused = new(
      5,
      45,
      "RCL 1",
      null,
      null,
      StudioListingView.MergeKind.Single);
    Assert.AreEqual(2, fused.StepSpan);
    Assert.AreEqual(1, fused.RamSpan);
    Assert.IsTrue(fused.ContainsIndex(5));
    Assert.IsFalse(fused.ContainsIndex(6), "Must not own the next opcode's address.");
  }

  [TestMethod]
  public void Build_BareLbl_DoesNotMergeWithNonTarget()
  {
    ClassicProgramLine[] lines =
    [
      new(0, ClassicProgramCodes.Start, "START"),
      new(1, ClassicProgramCodes.Pointer, "PTR"),
      new(2, ClassicProgramCodes.Label, "LBL"),
      new(3, 10, "RCL"),
      new(4, 24, "RTN"),
    ];

    IReadOnlyList<StudioListingView.Row> rows = StudioListingView.Build(lines);
    Assert.AreEqual(StudioListingView.MergeKind.Single, rows[0].Kind, "Bare LBL must not eat RCL.");
    Assert.AreEqual("LBL", rows[0].DisplayMnemonic);
    Assert.AreEqual("RCL", rows[1].DisplayMnemonic);
    Assert.AreEqual(3, rows.Count);
  }

  [TestMethod]
  public void Build_PtrBetweenLabelPair_StillMerges()
  {
    // SST parked between LBL and A must not split the Studio row / shrink the listing.
    ClassicProgramLine[] lines =
    [
      new(0, ClassicProgramCodes.Start, "START"),
      new(1, 43, "LBL"),
      new(2, ClassicProgramCodes.Pointer, "PTR"),
      new(3, 11, "A"),
      new(4, 1, "1"),
      new(5, 24, "RTN"),
    ];
    IReadOnlyList<StudioListingView.Row> rows = StudioListingView.Build(lines);
    Assert.AreEqual(StudioListingView.MergeKind.LabelPair, rows[0].Kind);
    Assert.AreEqual("LBL", rows[0].Mnemonic);
    Assert.AreEqual("A", rows[0].SecondMnemonic);
    Assert.IsTrue(rows.Count >= 3);
  }
}
