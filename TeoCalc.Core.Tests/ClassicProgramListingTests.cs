using TeoCalc.Core.Engine.Classic;
using TeoCalc.Formats;

namespace TeoCalc.Core.Tests;

[TestClass]
public sealed class ClassicProgramListingTests
{
  [TestMethod]
  public void Enumerate_FromBytes_StopsAtTrailingZero()
  {
    byte[] codes = [ClassicProgramCodes.Start, ClassicProgramCodes.Pointer, 43, 1, 0, 99];
    ClassicProgramLine[] lines = ClassicProgramListing.ToList(codes, c => $"#{c}").ToArray();

    Assert.AreEqual(4, lines.Length);
    Assert.AreEqual(0, lines[0].Index);
    Assert.AreEqual(ClassicProgramCodes.Start, lines[0].Code);
    Assert.AreEqual(3, lines[3].Index);
    Assert.AreEqual(1, lines[3].Code);
  }

  [TestMethod]
  public void Format_Machine_UsesDecimalBytes()
  {
    ClassicProgramLine[] lines =
    [
      new(0, 63, "START"),
      new(1, 61, "PTR"),
      new(2, 43, "LBL"),
    ];

    string text = ClassicProgramListing.Format(lines, ClassicProgramListingStyle.Machine);
    Assert.Contains("  0  63", text, StringComparison.Ordinal);
    Assert.Contains("  1  61", text, StringComparison.Ordinal);
    Assert.Contains("  2  43", text, StringComparison.Ordinal);
  }

  [TestMethod]
  public void FindPointerIndex_FindsClassicPointer()
  {
    ClassicProgramLine[] lines =
    [
      new(0, ClassicProgramCodes.Start, "START"),
      new(1, ClassicProgramCodes.Pointer, "PTR"),
      new(2, 1, "1"),
    ];

    Assert.AreEqual(1, ClassicProgramListing.FindPointerIndex(lines));
  }

  [TestMethod]
  public void FindPointerIndex_Missing_ReturnsMinusOne()
  {
    ClassicProgramLine[] lines =
    [
      new(0, 1, "1"),
      new(1, 2, "2"),
    ];

    Assert.AreEqual(-1, ClassicProgramListing.FindPointerIndex(lines));
  }
}
