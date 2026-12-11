using Silk.NET.Core;
using Silk.NET.Windowing;
using Teo;

namespace TeoCalc.Rendering;

/// <summary>Title-bar T-mark: Origin ico on light chrome, committed Soft1 sibling on dark.</summary>
internal static class CalcWindowIcon
{
  private static readonly List<IWindow> Windows = [];

  public static void TryApply(IWindow window)
  {
    ArgumentNullException.ThrowIfNull(window);
    if (!Windows.Contains(window))
      Windows.Add(window);
    Apply(window);
  }

  public static void RefreshAll()
  {
    for (int i = Windows.Count - 1; i >= 0; i--)
    {
      IWindow window = Windows[i];
      if (window.IsClosing)
      {
        Windows.RemoveAt(i);
        continue;
      }

      Apply(window);
    }
  }

  private static void Apply(IWindow window)
  {
    string[] origins =
    [
      Path.Combine(AppContext.BaseDirectory, "TeoCalc.ico"),
      Path.Combine(AppContext.BaseDirectory, "Assets", "App.ico"),
      Path.Combine(AppContext.BaseDirectory, "App.ico"),
    ];

    foreach (string origin in origins)
    {
      if (!TeoBrandRasterGate.TryLoadRgba(origin, CalcAppTheme.IsDarkChrome, out int width, out int height, out byte[] rgba))
        continue;
      RawImage raw = new(width, height, new Memory<byte>(rgba));
      window.SetWindowIcon(ref raw);
      return;
    }
  }
}
