namespace liMemo.Models.Settings;

internal class DisplaySettings
{
    public int MarginX { get; set; } = 16;
    public int MarginY { get; set; } = 16;

    public int DefaultWidth { get; set; } = 535;

    public bool HideTitleBar { get; set; } = false;

    public WindowPosition StartPosition { get; set; } = WindowPosition.BottomLeft;

    public string DisplayDeviceName { get; set; } = string.Empty;

    public MessageDisplayMode MessageDisplayMode { get; set; } =
        MessageDisplayMode.WindowsNotification;

    public void Validate()
    {
        AppSettingsValidator.Validate(MarginX, 0, int.MaxValue, nameof(MarginX));
        AppSettingsValidator.Validate(MarginY, 0, int.MaxValue, nameof(MarginY));
        AppSettingsValidator.Validate(DefaultWidth, 400, 8000, nameof(DefaultWidth));

        AppSettingsValidator.Validate(StartPosition, nameof(StartPosition));
        AppSettingsValidator.Validate(MessageDisplayMode, nameof(MessageDisplayMode));
    }

    public void CopyFrom(DisplaySettings source)
    {
        ArgumentNullException.ThrowIfNull(source);

        MarginX = source.MarginX;
        MarginY = source.MarginY;
        DefaultWidth = source.DefaultWidth;
        HideTitleBar = source.HideTitleBar;
        StartPosition = source.StartPosition;
        DisplayDeviceName = source.DisplayDeviceName;
        MessageDisplayMode = source.MessageDisplayMode;
    }
}
