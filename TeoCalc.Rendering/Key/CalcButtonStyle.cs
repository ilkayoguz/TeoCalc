using System.Numerics;
using ImGuiNET;
using TeoCalc.Rendering.Faceplate;

namespace TeoCalc.Rendering;
public enum CalcButtonStyle
{
  Black,
  Grey,
  White,
  Orange,
  Blue,
  /// <summary>HP-27 Woodstock rows 1–3 function keys (olive khaki).</summary>
  Olive,
  /// <summary>HP-35 row 2 inverse-trig keys (charcoal grey, lighter than black).</summary>
  DarkGrey,
  /// <summary>HP-55 T-55 light grey function / ENTER / ops keys (açık gri).</summary>
  LightGrey,
  /// <summary>HP-80 cement/slate keys (photo sample face SlateGray #708090).</summary>
  Cement,
}
