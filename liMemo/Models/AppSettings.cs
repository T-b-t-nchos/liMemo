using System.Reflection;
using System.Text.RegularExpressions;

namespace liMemo.Models;

internal partial class AppSettings
{
    public string FontFamily { get; set; } = "Yu Gothic UI";
    public float FontSize { get; set; } = 11f;

    public UiTheme Theme { get; set; } = UiTheme.Light;

    public string BackgroundColor { get; set; } = "#FFFFFF";
    public string ForegroundColor { get; set; } = "#000000";

    public int MarginX { get; set; } = 16;
    public int MarginY { get; set; } = 16;

    public int DefaultWidth { get; set; } = 535;

    public bool HideTitleBar { get; set; } = false;

    public WindowPosition StartPosition { get; set; } = WindowPosition.BottomLeft;

    public string DisplayDeviceName { get; set; } = string.Empty;

    public MessageDisplayMode MessageDisplayMode { get; set; } = MessageDisplayMode.WindowsNotification;

    public MultilinePasteMode MultilinePasteMode { get; set; } = MultilinePasteMode.ReplaceLineBreaksWithSpaces;

    public int HotkeyKey { get; set; } = 0x20;

    public HotkeyModifiers HotkeyModifiers { get; set; } =
        HotkeyModifiers.Control | HotkeyModifiers.Shift;

    public void Validate()
    {
        Validate(FontFamily, nameof(FontFamily));
        Validate(FontSize, 1f, 200f, nameof(FontSize));

        Validate(Theme, nameof(Theme));

        Validate(BackgroundColor, nameof(BackgroundColor), IsValidColor);
        Validate(ForegroundColor, nameof(ForegroundColor), IsValidColor);

        Validate(MarginX, 0, int.MaxValue, nameof(MarginX));
        Validate(MarginY, 0, int.MaxValue, nameof(MarginY));
        Validate(DefaultWidth, 400, 8000, nameof(DefaultWidth));

        Validate(StartPosition, nameof(StartPosition));
        Validate(MessageDisplayMode, nameof(MessageDisplayMode));
        Validate(MultilinePasteMode, nameof(MultilinePasteMode));

        Validate(HotkeyKey, nameof(HotkeyKey));
        Validate(HotkeyModifiers, nameof(HotkeyModifiers));
    }

    public void CopyFrom(AppSettings source)
    {
        ArgumentNullException.ThrowIfNull(source);

        foreach (PropertyInfo property in typeof(AppSettings).GetProperties())
        {
            if (property.CanWrite && property.CanRead)
            {
                property.SetValue(this, property.GetValue(source));
            }
        }
    }

    private static void Validate(string value, string propertyName, Func<string, bool>? predicate = null)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidDataException(
                $"{propertyName} must not be empty."
            );
        }

        if (predicate is not null && !predicate(value))
        {
            throw new InvalidDataException(
                $"{propertyName} is invalid."
            );
        }
    }

    private static void Validate(int value, int min, int max, string propertyName)
    {
        if (value < min || value > max)
        {
            throw new InvalidDataException(
                $"{propertyName} must be between {min} and {max}."
            );
        }
    }

    private static void Validate(float value, float min, float max, string propertyName)
    {
        if (float.IsNaN(value) || float.IsInfinity(value)
            || value < min || value > max)
        {
            throw new InvalidDataException(
                $"{propertyName} must be between {min} and {max}."
            );
        }
    }

    private static void Validate<TEnum>(TEnum value, string propertyName)
        where TEnum : struct, Enum
    {
        if (typeof(TEnum).IsDefined(typeof(FlagsAttribute), false))
        {
            ulong valueBits = Convert.ToUInt64(value);

            ulong validBits = Enum.GetValues<TEnum>()
                .Aggregate(0UL, (bits, item) => bits | Convert.ToUInt64(item));

            if ((valueBits & ~validBits) != 0)
            {
                throw new InvalidDataException(
                    $"{propertyName} is invalid."
                );
            }
        }
        else if (!Enum.IsDefined(value))
        {
            throw new InvalidDataException(
                $"{propertyName} is invalid."
            );
        }
    }

    private static void Validate(int key, string propertyName)
    {
        // Valid virtual-key range.
        if (key < 1 || key > 0xFF)
        {
            throw new InvalidDataException(
                $"{propertyName} is invalid."
            );
        }

        // Modifier keys cannot be used as the main key.
        if (key is 0x10 or 0x11 or 0x12 or 0x5B or 0x5C)
        {
            throw new InvalidDataException(
                $"{propertyName} cannot be a modifier key."
            );
        }
    }

    private static void Validate(HotkeyModifiers modifiers, string propertyName)
    {
        const HotkeyModifiers validModifiers =
            HotkeyModifiers.Alt |
            HotkeyModifiers.Control |
            HotkeyModifiers.Shift;

        if (modifiers == HotkeyModifiers.None ||
            (modifiers & ~validModifiers) != 0)
        {
            throw new InvalidDataException(
                $"{propertyName} is invalid."
            );
        }
    }

    [GeneratedRegex(@"^#[0-9A-Fa-f]{6}$")]
    private static partial Regex ColorRegex();

    private static bool IsValidColor(string value)
    {
        return ColorRegex().IsMatch(value);
    }
}
