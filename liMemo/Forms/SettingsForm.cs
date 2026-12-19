using liMemo.Models;
using liMemo.Native;
using System.Runtime.InteropServices;

namespace liMemo.Forms;

public partial class SettingsForm : Form
{
    public event EventHandler? SettingsApplied;

    private readonly AppSettings _settings;
    private readonly AppSettings _appliedSettings = new();

    private sealed record DisplayOption(string DeviceName, string DisplayName, bool IsPrimary)
    {
        public override string ToString()
        {
            return DisplayName;
        }

        public string Value => IsPrimary ? string.Empty : DeviceName;
    }

    internal SettingsForm(AppSettings settings)
    {
        InitializeComponent();

        _settings = settings;

        InitializeSettings();
        UpdateApplyButtonState();
    }

    private void InitializeSettings()
    {
        // Appearance
        fontButton.Text = _settings.FontFamily;
        fontSizeNumeric.Value = (decimal)_settings.FontSize;

        backgroundColorButton.BackColor = ColorTranslator.FromHtml(_settings.BackgroundColor);
        foregroundColorButton.BackColor = ColorTranslator.FromHtml(_settings.ForegroundColor);

        // Layout
        marginXNumeric.Value = _settings.MarginX;
        marginYNumeric.Value = _settings.MarginY;
        defaultWidthNumeric.Value = _settings.DefaultWidth;

        hideTitleBarCheckBox.Checked = _settings.HideTitleBar;

        startPositionComboBox.DataSource = Enum.GetValues<WindowPosition>();
        startPositionComboBox.SelectedItem = _settings.StartPosition;

        InitializeDisplaySelector();

        // Behavior
        messageDialogCheckBox.Checked = _settings.MessageDisplayMode.HasFlag(MessageDisplayMode.Dialog);
        messageNotificationCheckBox.Checked = _settings.MessageDisplayMode.HasFlag(MessageDisplayMode.WindowsNotification);
        messageTitleBarCheckBox.Checked = _settings.MessageDisplayMode.HasFlag(MessageDisplayMode.TitleBar);

        multilinePasteModeComboBox.DataSource = Enum.GetValues<MultilinePasteMode>();
        multilinePasteModeComboBox.SelectedItem = _settings.MultilinePasteMode;

        _appliedSettings.CopyFrom(_settings);
    }

    private void InitializeDisplaySelector()
    {
        Screen[] screens = Screen.AllScreens
            .OrderByDescending(screen => screen.Primary)
            .ThenBy(screen => screen.DeviceName)
            .ToArray();

        DisplayOption[] options = screens
            .Select((screen, index) =>
            {
                string primaryLabel = screen.Primary ? " (Primary)" : string.Empty;

                string resolution = GetDisplayResolution(screen.DeviceName);

                return new DisplayOption(
                    screen.DeviceName,
                    $"Display {index + 1}{primaryLabel} — {resolution}",
                    screen.Primary
                );
            })
            .ToArray();

        displayComboBox.DataSource = options;

        DisplayOption? selectedDisplay = options.FirstOrDefault(
            option => string.Equals(
                option.DeviceName,
                _settings.DisplayDeviceName,
                StringComparison.OrdinalIgnoreCase
            )
        );

        // An empty setting means the primary display.
        selectedDisplay ??= options.FirstOrDefault(option => option.IsPrimary);

        displayComboBox.SelectedItem = selectedDisplay;
    }

    private static string GetDisplayResolution(string deviceName)
    {
        NativeMethods.DEVMODE devMode = new()
        {
            dmSize = (ushort)Marshal.SizeOf<NativeMethods.DEVMODE>()
        };

        bool success = NativeMethods.EnumDisplaySettings(
            deviceName,
            NativeMethods.ENUM_CURRENT_SETTINGS,
            ref devMode
        );

        return success
            ? $"{devMode.dmPelsWidth} × {devMode.dmPelsHeight}"
            : "Unknown";
    }

    private void fontButton_Click(object? sender, EventArgs e)
    {
        using Font initialFont = new(_settings.FontFamily, (float)fontSizeNumeric.Value);

        using FontDialog dialog = new()
        {
            Font = initialFont,
            ShowEffects = false,
            ShowColor = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        fontButton.Text = dialog.Font.FontFamily.Name;

        fontSizeNumeric.Value = Math.Clamp((decimal)dialog.Font.Size, fontSizeNumeric.Minimum, fontSizeNumeric.Maximum);

        UpdateApplyButtonState();
    }

    private void backgroundColorButton_Click(object? sender, EventArgs e)
    {
        using ColorDialog dialog = new()
        {
            Color = backgroundColorButton.BackColor,
            FullOpen = true,
            AnyColor = true,
            SolidColorOnly = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        backgroundColorButton.BackColor = dialog.Color;

        UpdateApplyButtonState();
    }

    private void foregroundColorButton_Click(object? sender, EventArgs e)
    {
        using ColorDialog dialog = new()
        {
            Color = foregroundColorButton.BackColor,
            FullOpen = true,
            AnyColor = true,
            SolidColorOnly = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        foregroundColorButton.BackColor = dialog.Color;

        UpdateApplyButtonState();
    }

    private void SettingControl_ValueChanged(object? sender, EventArgs e)
    {
        UpdateApplyButtonState();
    }

    private void applyButton_Click(object? sender, EventArgs e)
    {
        ApplySettings();
    }

    private void okButton_Click(object? sender, EventArgs e)
    {
        if (!ApplySettings())
        {
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void cancelButton_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private bool ApplySettings()
    {
        try
        {
            AppSettings updatedSettings = new();

            updatedSettings.CopyFrom(_settings);

            // Appearance
            updatedSettings.FontFamily = fontButton.Text;
            updatedSettings.FontSize = (float)fontSizeNumeric.Value;

            updatedSettings.BackgroundColor = ToHex(backgroundColorButton.BackColor);
            updatedSettings.ForegroundColor = ToHex(foregroundColorButton.BackColor);

            // Layout
            updatedSettings.MarginX = (int)marginXNumeric.Value;
            updatedSettings.MarginY = (int)marginYNumeric.Value;
            updatedSettings.DefaultWidth = (int)defaultWidthNumeric.Value;

            updatedSettings.HideTitleBar = hideTitleBarCheckBox.Checked;

            updatedSettings.StartPosition = (WindowPosition)startPositionComboBox.SelectedItem!;

            if (displayComboBox.SelectedItem is DisplayOption selectedDisplay)
            {
                updatedSettings.DisplayDeviceName = selectedDisplay.Value;
            }

            // Behavior
            MessageDisplayMode displayMode = MessageDisplayMode.None;

            if (messageDialogCheckBox.Checked)
            {
                displayMode |= MessageDisplayMode.Dialog;
            }

            if (messageNotificationCheckBox.Checked)
            {
                displayMode |= MessageDisplayMode.WindowsNotification;
            }

            if (messageTitleBarCheckBox.Checked)
            {
                displayMode |= MessageDisplayMode.TitleBar;
            }

            updatedSettings.MessageDisplayMode = displayMode;
            updatedSettings.MultilinePasteMode = (MultilinePasteMode)multilinePasteModeComboBox.SelectedItem!;

            updatedSettings.Validate();

            _settings.CopyFrom(updatedSettings);

            // Update applied settings snapshot
            _appliedSettings.CopyFrom(updatedSettings);

            SettingsApplied?.Invoke(this, EventArgs.Empty);

            UpdateApplyButtonState();

            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Invalid settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            return false;
        }
    }

    private void UpdateApplyButtonState()
    {
        AppSettings currentSettings = new();

        currentSettings.CopyFrom(_appliedSettings);

        // Appearance
        currentSettings.FontFamily = fontButton.Text;
        currentSettings.FontSize = (float)fontSizeNumeric.Value;

        currentSettings.BackgroundColor = ToHex(backgroundColorButton.BackColor);
        currentSettings.ForegroundColor = ToHex(foregroundColorButton.BackColor);

        // Layout
        currentSettings.MarginX = (int)marginXNumeric.Value;
        currentSettings.MarginY = (int)marginYNumeric.Value;
        currentSettings.DefaultWidth = (int)defaultWidthNumeric.Value;

        currentSettings.HideTitleBar = hideTitleBarCheckBox.Checked;

        if (startPositionComboBox.SelectedItem is WindowPosition position)
        {
            currentSettings.StartPosition = position;
        }

        if (displayComboBox.SelectedItem is DisplayOption selectedDisplay)
        {
            currentSettings.DisplayDeviceName = selectedDisplay.Value;
        }

        // Behavior
        MessageDisplayMode displayMode = MessageDisplayMode.None;

        if (messageDialogCheckBox.Checked)
        {
            displayMode |= MessageDisplayMode.Dialog;
        }

        if (messageNotificationCheckBox.Checked)
        {
            displayMode |= MessageDisplayMode.WindowsNotification;
        }

        if (messageTitleBarCheckBox.Checked)
        {
            displayMode |= MessageDisplayMode.TitleBar;
        }

        currentSettings.MessageDisplayMode = displayMode;

        if (multilinePasteModeComboBox.SelectedItem is MultilinePasteMode pasteMode)
        {
            currentSettings.MultilinePasteMode = pasteMode;
        }

        applyButton.Enabled = !SettingsAreEqual(currentSettings, _appliedSettings);
    }

    private static bool SettingsAreEqual(AppSettings left, AppSettings right)
    {
        return
            left.FontFamily == right.FontFamily &&
            left.FontSize == right.FontSize &&
            left.BackgroundColor == right.BackgroundColor &&
            left.ForegroundColor == right.ForegroundColor &&
            left.MarginX == right.MarginX &&
            left.MarginY == right.MarginY &&
            left.DefaultWidth == right.DefaultWidth &&
            left.HideTitleBar == right.HideTitleBar &&
            left.StartPosition == right.StartPosition &&
            left.DisplayDeviceName == right.DisplayDeviceName &&
            left.MessageDisplayMode == right.MessageDisplayMode &&
            left.MultilinePasteMode == right.MultilinePasteMode;
    }

    private static string ToHex(Color color)
    {
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}