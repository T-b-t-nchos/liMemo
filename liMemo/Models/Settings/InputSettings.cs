namespace liMemo.Models.Settings;

internal class InputSettings
{
    public MultilinePasteMode MultilinePasteMode { get; set; } =
        MultilinePasteMode.ReplaceLineBreaksWithSpaces;

    public void Validate()
    {
        AppSettingsValidator.Validate(MultilinePasteMode, nameof(MultilinePasteMode));
    }

    public void CopyFrom(InputSettings source)
    {
        ArgumentNullException.ThrowIfNull(source);

        MultilinePasteMode = source.MultilinePasteMode;
    }
}
