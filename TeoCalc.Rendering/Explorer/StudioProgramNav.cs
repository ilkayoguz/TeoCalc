using TeoCalc.Core;
using TeoCalc.Core.Catalog;
using TeoCalc.Core.Engine.Classic;
using TeoCalc.Core.Engine.Teo67;
using TeoCalc.Core.Firmware;
using TeoCalc.Formats;
using TeoCalc.Game.Explorer;
using TeoCalc.Rendering.Faceplate;
using System.Text;

namespace TeoCalc.Rendering;
/// <summary>Studio listing selection navigation (arrows / Home / End / page).</summary>
public enum StudioProgramNav : byte
{
  Home = 0,
  End = 1,
  PageUp = 2,
  PageDown = 3,
  Up = 4,
  Down = 5,
}
