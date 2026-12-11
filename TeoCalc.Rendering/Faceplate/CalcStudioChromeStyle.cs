using System.Numerics;
using ImGuiNET;
using Teo.Theme;

namespace TeoCalc.Rendering.Faceplate;

/// <summary>TeoTheme Control* / PrimaryButton* for Studio toolbar (follows AppTheme).</summary>
internal static class CalcStudioChromeStyle
{
  private const int ToolbarColorCount = 4;
  private const int PrimaryColorCount = 4;

  public static void PushToolbar()
  {
    CalcAppTheme.EnsureInitialized();
    ThemePalette palette = CalcAppTheme.Current;
    ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, 4f);
    ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 1f);
    ImGui.PushStyleColor(ImGuiCol.Button, CalcAppThemeColors.ToVector4(palette, ThemeTokens.FieldEnabledValidLeaveBackgroundColor));
    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, CalcAppThemeColors.ToVector4(palette, ThemeTokens.FieldEnabledValidLeaveBackgroundColor));
    ImGui.PushStyleColor(ImGuiCol.ButtonActive, CalcAppThemeColors.ToVector4(palette, ThemeTokens.FieldEnabledValidLeaveBackgroundColor));
    ImGui.PushStyleColor(ImGuiCol.Border, CalcAppThemeColors.ToVector4(palette, ThemeTokens.FieldEnabledValidLeaveBorderColor));
  }

  public static void PopToolbar()
  {
    ImGui.PopStyleColor(ToolbarColorCount);
    ImGui.PopStyleVar(2);
  }

  public static void PushPrimary()
  {
    CalcAppTheme.EnsureInitialized();
    ThemePalette palette = CalcAppTheme.Current;
    ImGui.PushStyleColor(ImGuiCol.Button, CalcAppThemeColors.ToVector4(palette, ThemeTokens.ButtonEnabledValidLeaveBackgroundColor));
    ImGui.PushStyleColor(ImGuiCol.ButtonHovered, CalcAppThemeColors.ToVector4(palette, ThemeTokens.ButtonEnabledValidHoverBorderColor));
    ImGui.PushStyleColor(ImGuiCol.ButtonActive, CalcAppThemeColors.ToVector4(palette, ThemeTokens.ButtonEnabledValidFocusBorderColor));
    ImGui.PushStyleColor(ImGuiCol.Text, CalcAppThemeColors.ToVector4(palette, ThemeTokens.ButtonEnabledValidLeaveForegroundColor));
  }

  public static void PopPrimary() => ImGui.PopStyleColor(PrimaryColorCount);
}
