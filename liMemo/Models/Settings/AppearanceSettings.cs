using System.Text.RegularExpressions;

namespace liMemo.Models;

internal partial class AppearanceSettings
{
    public string FontFamily { get; set; } = "Yu Gothic UI";
    public float FontSize { get; set; } = 11f;

    public UiTheme Theme { get; set; } = UiTheme.Light;

    public string BackgroundColor { get; set; } = "#FFFFFF";
    public string ForegroundColor { get; set; } = "#000000";

    public void Validate()
    {
        AppSettingsValidator.Validate(FontFamily, nameof(FontFamily));
        AppSettingsValidator.Validate(FontSize, 1f, 200f, nameof(FontSize));

        AppSettingsValidator.Validate(Theme, nameof(Theme));

        AppSettingsValidator.Validate(BackgroundColor, nameof(BackgroundColor), IsValidColor);
        AppSettingsValidator.Validate(ForegroundColor, nameof(ForegroundColor), IsValidColor);
    }

    public void CopyFrom(AppearanceSettings source)
    {
        ArgumentNullException.ThrowIfNull(source);

        FontFamily = source.FontFamily;
        FontSize = source.FontSize;
        Theme = source.Theme;
        BackgroundColor = source.BackgroundColor;
        ForegroundColor = source.ForegroundColor;
    }

    [GeneratedRegex(@"^#[0-9A-Fa-f]{6}$")]
    private static partial Regex ColorRegex();

    private static bool IsValidColor(string value)
    {
        return ColorRegex().IsMatch(value);
    }
}
