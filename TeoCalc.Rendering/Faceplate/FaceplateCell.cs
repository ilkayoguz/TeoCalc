using System.Numerics;
using TeoCalc.Core.Catalog;
using TeoCalc.Formats;

namespace TeoCalc.Rendering;
public readonly record struct FaceplateCell(
  int KeyChartIndex,
  int Row,
  int Column,
  int RowSpan = 1,
  int ColSpan = 1,
  FaceplateLabelStyle LabelStyle = FaceplateLabelStyle.Normal);
