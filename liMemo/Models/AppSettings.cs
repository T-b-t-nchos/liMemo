using liMemo.Models.Settings;

namespace liMemo.Models;

internal class AppSettings
{
    public AppearanceSettings Appearance { get; set; } = new();
    public DisplaySettings Display { get; set; } = new();
    public InputSettings Input { get; set; } = new();
    public HotkeySettings Hotkey { get; set; } = new();
    public StartupSettings Startup { get; set; } = new();

    public void Validate()
    {
        Appearance.Validate();
        Display.Validate();
        Input.Validate();
        Hotkey.Validate();
        Startup.Validate();
    }

    public void CopyFrom(AppSettings source)
    {
        ArgumentNullException.ThrowIfNull(source);

        Appearance.CopyFrom(source.Appearance);
        Display.CopyFrom(source.Display);
        Input.CopyFrom(source.Input);
        Hotkey.CopyFrom(source.Hotkey);
        Startup.CopyFrom(source.Startup);
    }
}
