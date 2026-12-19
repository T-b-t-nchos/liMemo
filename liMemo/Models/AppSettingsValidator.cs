namespace liMemo.Models;

internal static class AppSettingsValidator
{
    internal static void Validate(
        string value,
        string propertyName,
        Func<string, bool>? predicate = null)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidDataException($"{propertyName} must not be empty.");
        }

        if (predicate is not null && !predicate(value))
        {
            throw new InvalidDataException($"{propertyName} is invalid.");
        }
    }

    internal static void Validate(
        int value,
        int min,
        int max,
        string propertyName)
    {
        if (value < min || value > max)
        {
            throw new InvalidDataException(
                $"{propertyName} must be between {min} and {max}.");
        }
    }

    internal static void Validate(
        float value,
        float min,
        float max,
        string propertyName)
    {
        if (float.IsNaN(value) ||
            float.IsInfinity(value) ||
            value < min ||
            value > max)
        {
            throw new InvalidDataException(
                $"{propertyName} must be between {min} and {max}.");
        }
    }

    internal static void Validate<TEnum>(
        TEnum value,
        string propertyName)
        where TEnum : struct, Enum
    {
        if (typeof(TEnum).IsDefined(typeof(FlagsAttribute), false))
        {
            ulong valueBits = Convert.ToUInt64(value);

            ulong validBits = Enum.GetValues<TEnum>()
                .Aggregate(0UL, (bits, item) => bits | Convert.ToUInt64(item));

            if ((valueBits & ~validBits) != 0)
            {
                throw new InvalidDataException($"{propertyName} is invalid.");
            }
        }
        else if (!Enum.IsDefined(value))
        {
            throw new InvalidDataException($"{propertyName} is invalid.");
        }
    }

    internal static void Validate(int key, string propertyName)
    {
        if (key < 1 || key > 0xFF)
        {
            throw new InvalidDataException($"{propertyName} is invalid.");
        }

        if (key is 0x10 or 0x11 or 0x12 or 0x5B or 0x5C)
        {
            throw new InvalidDataException(
                $"{propertyName} cannot be a modifier key.");
        }
    }

    internal static void Validate(
        HotkeyModifiers modifiers,
        string propertyName)
    {
        const HotkeyModifiers validModifiers =
            HotkeyModifiers.Alt |
            HotkeyModifiers.Control |
            HotkeyModifiers.Shift;

        if (modifiers == HotkeyModifiers.None ||
            (modifiers & ~validModifiers) != 0)
        {
            throw new InvalidDataException($"{propertyName} is invalid.");
        }
    }
}
