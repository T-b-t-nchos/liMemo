namespace liMemo.Models;

internal class AppSettings
{
    public string FontFamily { get; set; } = "Yu Gothic UI";
    public float FontSize { get; set; } = 11f;

    public string BackgroundColor { get; set; } = "#FFFFFF";
    public string ForegroundColor { get; set; } = "#000000";

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(FontFamily))
        {
            throw new InvalidDataException("Font family is not specified.");
        }

        if (FontSize < 1f || FontSize > 200f)
        {
            throw new InvalidDataException("Font size is invalid.");
        }

        ValidateColor(BackgroundColor);
        ValidateColor(ForegroundColor);
    }

    private static void ValidateColor(string color)
    {
        if (!System.Text.RegularExpressions.Regex.IsMatch(
            color,
            @"^#[0-9A-Fa-f]{6}$"
        ))
        {
            throw new InvalidDataException($"Invalid color value: {color}");
        }
    }

    public void CopyFrom(AppSettings source)
    {
        FontFamily = source.FontFamily;
        FontSize = source.FontSize;

        BackgroundColor = source.BackgroundColor;
        ForegroundColor = source.ForegroundColor;
    }
}