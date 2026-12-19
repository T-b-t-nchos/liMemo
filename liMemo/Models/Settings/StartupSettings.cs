namespace liMemo.Models.Settings;

internal class StartupSettings
{
    public bool Enabled { get; set; } = false;

    public string ExecutablePath { get; set; } =
        Environment.ProcessPath ?? string.Empty;

    public void Validate()
    {
        AppSettingsValidator.Validate(ExecutablePath, nameof(ExecutablePath));
    }

    public void CopyFrom(StartupSettings source)
    {
        ArgumentNullException.ThrowIfNull(source);

        Enabled = source.Enabled;
        ExecutablePath = source.ExecutablePath;
    }
}
