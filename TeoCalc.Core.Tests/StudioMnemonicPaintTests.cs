using TeoCalc.Core.Engine.Classic;
using TeoCalc.Rendering;
using TeoCalc.Rendering.Faceplate;

namespace TeoCalc.Core.Tests;

[TestClass]
public sealed class StudioMnemonicPaintTests
{
  [TestMethod]
  public void ChromeForToken_LabelLetters_AreFixedBlackCapWhiteInk()
  {
    foreach (string letter in new[] { "A", "B", "C", "D", "E" })
    {
      StudioMnemonicPaint.ChromeForToken(letter, "HP-65", out uint face, out uint ink);
      Assert.AreEqual(CalcChassisPalette.KeyBlackFace, face, letter);
      Assert.AreEqual(CalcKeyLabelPalette.PrimaryOnCap(CalcButtonStyle.Black), ink, letter);
    }
  }

  [TestMethod]
  public void ChromeForLabelKey_NumericLabel_IsBlackCapWhiteInk()
  {
    StudioMnemonicPaint.ChromeForLabelKey(out uint face, out uint ink);
    Assert.AreEqual(CalcChassisPalette.KeyBlackFace, face);
    Assert.AreEqual(CalcKeyLabelPalette.PrimaryOnCap(CalcButtonStyle.Black), ink);
  }

  [TestMethod]
  public void ChromeForToken_MapsFaceplateRoles()
  {
    StudioMnemonicPaint.ChromeForToken("f", null, out uint fFace, out uint fInk);
    Assert.AreEqual(CalcChassisPalette.KeyOrangeFace, fFace);
    Assert.AreEqual(CalcKeyLabelPalette.PrimaryOnCap(CalcButtonStyle.Orange), fInk);

    StudioMnemonicPaint.ChromeForToken("f-1", null, out uint fiFace, out _);
    Assert.AreEqual(CalcChassisPalette.KeyOrangeFace, fiFace);

    StudioMnemonicPaint.ChromeForToken("g", null, out uint gFace, out uint gInk);
    Assert.AreEqual(CalcChassisPalette.KeyBlueFace, gFace);
    Assert.AreEqual(CalcKeyLabelPalette.PrimaryOnCap(CalcButtonStyle.Blue), gInk);
    Assert.AreEqual(CalcChassisPalette.KeyCapDarkText, gInk);

    StudioMnemonicPaint.ChromeForToken("LBL", null, out uint lblFace, out uint lblInk);
    Assert.AreEqual(CalcChassisPalette.KeyOliveFace, lblFace);
    Assert.AreEqual(CalcKeyLabelPalette.PrimaryOnCap(CalcButtonStyle.Olive), lblInk);

    StudioMnemonicPaint.ChromeForToken("7", null, out uint digFace, out uint digInk);
    Assert.AreEqual(CalcChassisPalette.KeyWhiteFace, digFace);
    Assert.AreEqual(CalcKeyLabelPalette.PrimaryOnCap(CalcButtonStyle.White), digInk);

    StudioMnemonicPaint.ChromeForToken("RCL", null, out uint rclFace, out uint rclInk);
    Assert.AreEqual(CalcChassisPalette.KeyBlackFace, rclFace);
    Assert.AreEqual(CalcKeyLabelPalette.PrimaryOnCap(CalcButtonStyle.Black), rclInk);
  }

  [TestMethod]
  public void ChromeForToken_Hp65G_UsesFaceplateBlueDarkInk()
  {
    StudioMnemonicPaint.ChromeForToken("g", "HP-65", out uint face, out uint ink);
    Assert.AreEqual(CalcChassisPalette.KeyBlueFace, face);
    Assert.AreEqual(CalcChassisPalette.KeyCapDarkText, ink);
  }

  [TestMethod]
  public void Tokenize_SplitsOnWhitespace()
  {
    CollectionAssert.AreEqual(
      new[] { "RCL", "1" },
      StudioMnemonicPaint.Tokenize("RCL 1"));
  }
}
