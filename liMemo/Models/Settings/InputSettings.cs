namespace liMemo.Models.Settings;

internal class InputSettings
{
    public bool RightToLeftText { get; set; }
    public bool AutoSaveDefaultText { get; set; }

    public MultilinePasteMode MultilinePasteMode { get; set; } =
        MultilinePasteMode.ReplaceLineBreaksWithSpaces;

    public void Validate()
    {
        AppSettingsValidator.Validate(MultilinePasteMode, nameof(MultilinePasteMode));
    }

    public void CopyFrom(InputSettings source)
    {
        ArgumentNullException.ThrowIfNull(source);

        RightToLeftText = source.RightToLeftText;
        MultilinePasteMode = source.MultilinePasteMode;
        AutoSaveDefaultText = source.AutoSaveDefaultText;
    }
}
