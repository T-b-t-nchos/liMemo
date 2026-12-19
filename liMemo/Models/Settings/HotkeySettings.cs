namespace liMemo.Models.Settings;

internal class HotkeySettings
{
    public int Key { get; set; } = 0x20;

    public HotkeyModifiers Modifiers { get; set; } =
        HotkeyModifiers.Control | HotkeyModifiers.Shift;

    public void Validate()
    {
        AppSettingsValidator.Validate(Key, nameof(Key));
        AppSettingsValidator.Validate(Modifiers, nameof(Modifiers));
    }

    public void CopyFrom(HotkeySettings source)
    {
        ArgumentNullException.ThrowIfNull(source);

        Key = source.Key;
        Modifiers = source.Modifiers;
    }
}
