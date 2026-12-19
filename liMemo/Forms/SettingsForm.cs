using liMemo.Models;
using liMemo.Native;
using liMemo.Services;
using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace liMemo.Forms;

public partial class SettingsForm : Form
{
    public event EventHandler? SettingsApplied;

    private const string StartupRegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupRegistryValueName = "liMemo";

    private readonly AppSettings _settings;
    private readonly AppSettings _appliedSettings = new();
    private readonly HotkeyService _hotkeyService;

    private int _hotkeyKey;
    private HotkeyModifiers _hotkeyModifiers;

    private sealed record DisplayOption(string DeviceName, string DisplayName, bool IsPrimary)
    {
        public override string ToString()
        {
            return DisplayName;
        }

        public string Value => IsPrimary ? string.Empty : DeviceName;
    }

    internal SettingsForm(AppSettings settings, HotkeyService hotkeyService)
    {
        InitializeComponent();

        _settings = settings;
        _hotkeyService = hotkeyService;

        InitializeSettings();
        UpdateStartupStatus();
        UpdateApplyButtonState();

        ThemeService.Apply(this, _settings.Theme);
    }

    private void InitializeSettings()
    {
        // Appearance
        fontButton.Text = _settings.FontFamily;
        fontSizeNumeric.Value = (decimal)_settings.FontSize;

        backgroundColorButton.BackColor = ColorTranslator.FromHtml(_settings.BackgroundColor);
        foregroundColorButton.BackColor = ColorTranslator.FromHtml(_settings.ForegroundColor);

        themeComboBox.DataSource = Enum.GetValues<UiTheme>();
        themeComboBox.SelectedItem = _settings.Theme;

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

        _hotkeyKey = _settings.HotkeyKey;
        _hotkeyModifiers = _settings.HotkeyModifiers;
        UpdateHotkeyText();

        // Startup
        startupEnabledCheckBox.Checked = _settings.StartupEnabled;
        startupPathTextBox.Text = _settings.StartupExecutablePath;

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

        fontSizeNumeric.Value = Math.Clamp(
            (decimal)dialog.Font.Size,
            fontSizeNumeric.Minimum,
            fontSizeNumeric.Maximum
        );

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

    private void hotkeyTextBox_Enter(object? sender, EventArgs e)
    {
        hotkeyTextBox.Text = $"Press new shortcut key... (current: {GetHotkeyText(_hotkeyKey, _hotkeyModifiers)})";
        hotkeyTextBox.SelectAll();
    }

    private void hotkeyTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        e.SuppressKeyPress = true;
        e.Handled = true;

        if (e.KeyCode == Keys.Escape)
        {
            UpdateHotkeyText();
            return;
        }

        Keys key = e.KeyCode;
        Keys modifiers = e.Modifiers;

        if (key is Keys.ControlKey or Keys.ShiftKey or Keys.Menu)
        {
            return;
        }

        HotkeyModifiers selectedModifiers = HotkeyModifiers.None;

        if (modifiers.HasFlag(Keys.Control))
        {
            selectedModifiers |= HotkeyModifiers.Control;
        }

        if (modifiers.HasFlag(Keys.Shift))
        {
            selectedModifiers |= HotkeyModifiers.Shift;
        }

        if (modifiers.HasFlag(Keys.Alt))
        {
            selectedModifiers |= HotkeyModifiers.Alt;
        }

        if (selectedModifiers == HotkeyModifiers.None)
        {
            hotkeyTextBox.Text = "Please use Ctrl, Shift or Alt";
            return;
        }

        _hotkeyKey = (int)key;
        _hotkeyModifiers = selectedModifiers;

        UpdateHotkeyText();
        UpdateApplyButtonState();
    }

    private void UpdateHotkeyText()
    {
        hotkeyTextBox.Text = GetHotkeyText(_hotkeyKey, _hotkeyModifiers);
    }

    private static string GetHotkeyText(int key, HotkeyModifiers modifiers)
    {
        List<string> parts = [];

        if (modifiers.HasFlag(HotkeyModifiers.Control))
        {
            parts.Add("Ctrl");
        }

        if (modifiers.HasFlag(HotkeyModifiers.Shift))
        {
            parts.Add("Shift");
        }

        if (modifiers.HasFlag(HotkeyModifiers.Alt))
        {
            parts.Add("Alt");
        }

        parts.Add(((Keys)key).ToString());

        return string.Join(" + ", parts);
    }

    private void startupEnabledCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        startupPathTextBox.Enabled = startupEnabledCheckBox.Checked;
        startupBrowseButton.Enabled = startupEnabledCheckBox.Checked;

        UpdateStartupStatus();
        UpdateApplyButtonState();
    }

    private void startupPathTextBox_TextChanged(object? sender, EventArgs e)
    {
        UpdateStartupStatus();
        UpdateApplyButtonState();
    }

    private void startupBrowseButton_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            Title = "Select executable",
            Filter = "Executable files (*.exe)|*.exe|All files (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (File.Exists(startupPathTextBox.Text))
        {
            dialog.InitialDirectory = Path.GetDirectoryName(startupPathTextBox.Text);
            dialog.FileName = Path.GetFileName(startupPathTextBox.Text);
        }

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        startupPathTextBox.Text = dialog.FileName;
    }

    private void UpdateStartupStatus()
    {
        bool enabled = startupEnabledCheckBox.Checked;
        string configuredPath = startupPathTextBox.Text.Trim();

        if (!enabled)
        {
            startupStatusLabel.Text = "NO";
            startupStatusLabel.ForeColor = SystemColors.GrayText;
            return;
        }

        if (string.IsNullOrWhiteSpace(configuredPath) || !File.Exists(configuredPath))
        {
            startupStatusLabel.Text = "WARN: Invalid executable path";
            startupStatusLabel.ForeColor = Color.DarkOrange;
            return;
        }

        string currentExecutablePath = Application.ExecutablePath;

        if (!PathsEqual(configuredPath, currentExecutablePath))
        {
            startupStatusLabel.Text = "WARN: Path differs from current executable";
            startupStatusLabel.ForeColor = Color.DarkOrange;
            return;
        }

        string? registeredPath = GetRegisteredStartupPath();

        if (registeredPath is null)
        {
            startupStatusLabel.Text = "NO";
            startupStatusLabel.ForeColor = SystemColors.GrayText;
            return;
        }

        if (PathsEqual(registeredPath, configuredPath))
        {
            startupStatusLabel.Text = "OK";
            startupStatusLabel.ForeColor = Color.ForestGreen;
            return;
        }

        startupStatusLabel.Text = "WARN: Registry path differs";
        startupStatusLabel.ForeColor = Color.DarkOrange;
    }

    private static string? GetRegisteredStartupPath()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(StartupRegistryPath);

        string? command = key?.GetValue(StartupRegistryValueName) as string;

        if (string.IsNullOrWhiteSpace(command))
        {
            return null;
        }

        command = Environment.ExpandEnvironmentVariables(command.Trim());

        if (command.StartsWith('"'))
        {
            int closingQuoteIndex = command.IndexOf('"', 1);

            if (closingQuoteIndex > 1)
            {
                return command[1..closingQuoteIndex];
            }
        }

        int argumentSeparatorIndex = command.IndexOf(' ');

        return argumentSeparatorIndex >= 0
            ? command[..argumentSeparatorIndex]
            : command;
    }

    private static bool PathsEqual(string left, string right)
    {
        try
        {
            return string.Equals(
                Path.GetFullPath(left.Trim().Trim('"')),
                Path.GetFullPath(right.Trim().Trim('"')),
                StringComparison.OrdinalIgnoreCase
            );
        }
        catch
        {
            return false;
        }
    }

    private static void ApplyStartupSettings(AppSettings settings)
    {
        using RegistryKey key = Registry.CurrentUser.CreateSubKey(StartupRegistryPath)
            ?? throw new InvalidOperationException("Unable to access the startup registry key.");

        if (!settings.StartupEnabled)
        {
            key.DeleteValue(StartupRegistryValueName, false);
            return;
        }

        string executablePath = Path.GetFullPath(settings.StartupExecutablePath);

        if (!File.Exists(executablePath))
        {
            throw new FileNotFoundException("The startup executable does not exist.", executablePath);
        }

        key.SetValue(StartupRegistryValueName, $"\"{executablePath}\"", RegistryValueKind.String);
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

            updatedSettings.Theme = (UiTheme)themeComboBox.SelectedItem!;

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

            // Hotkey
            updatedSettings.HotkeyKey = _hotkeyKey;
            updatedSettings.HotkeyModifiers = _hotkeyModifiers;

            // Startup
            updatedSettings.StartupEnabled = startupEnabledCheckBox.Checked;
            updatedSettings.StartupExecutablePath = startupPathTextBox.Text.Trim();

            updatedSettings.Validate();

            if (updatedSettings.StartupEnabled &&
                !File.Exists(updatedSettings.StartupExecutablePath))
            {
                MessageBox.Show(
                    this,
                    "The specified startup executable does not exist.",
                    "Invalid startup path",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            // Register the new shortcut before applying the settings.
            if (!_hotkeyService.Register(updatedSettings.HotkeyKey, updatedSettings.HotkeyModifiers))
            {
                MessageBox.Show(
                    this,
                    "The selected shortcut could not be registered.\n"
                    + "It may already be in use by another application.",
                    "Hotkey registration failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            ApplyStartupSettings(updatedSettings);

            _settings.CopyFrom(updatedSettings);
            _appliedSettings.CopyFrom(updatedSettings);

            ThemeService.Apply(this, _settings.Theme);

            SettingsApplied?.Invoke(this, EventArgs.Empty);

            UpdateStartupStatus();
            UpdateApplyButtonState();

            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                ex.Message,
                "Invalid settings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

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

        if (themeComboBox.SelectedItem is UiTheme theme)
        {
            currentSettings.Theme = theme;
        }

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

        // Hotkey
        currentSettings.HotkeyKey = _hotkeyKey;
        currentSettings.HotkeyModifiers = _hotkeyModifiers;

        // Startup
        currentSettings.StartupEnabled = startupEnabledCheckBox.Checked;
        currentSettings.StartupExecutablePath = startupPathTextBox.Text.Trim();

        bool settingsChanged = !SettingsAreEqual(currentSettings, _appliedSettings);
        bool startupRegistrationOutOfSync = IsStartupRegistrationOutOfSync(currentSettings);

        applyButton.Enabled = settingsChanged || startupRegistrationOutOfSync;
    }

    private static bool IsStartupRegistrationOutOfSync(AppSettings settings)
    {
        string? registeredPath = GetRegisteredStartupPath();

        if (!settings.StartupEnabled)
        {
            return registeredPath is not null;
        }

        if (string.IsNullOrWhiteSpace(settings.StartupExecutablePath))
        {
            return registeredPath is not null;
        }

        return registeredPath is null || !PathsEqual(registeredPath, settings.StartupExecutablePath);
    }

    private static bool SettingsAreEqual(AppSettings left, AppSettings right)
    {
        return
            left.FontFamily == right.FontFamily &&
            left.FontSize == right.FontSize &&
            left.BackgroundColor == right.BackgroundColor &&
            left.ForegroundColor == right.ForegroundColor &&
            left.Theme == right.Theme &&
            left.MarginX == right.MarginX &&
            left.MarginY == right.MarginY &&
            left.DefaultWidth == right.DefaultWidth &&
            left.HideTitleBar == right.HideTitleBar &&
            left.StartPosition == right.StartPosition &&
            left.DisplayDeviceName == right.DisplayDeviceName &&
            left.MessageDisplayMode == right.MessageDisplayMode &&
            left.MultilinePasteMode == right.MultilinePasteMode &&
            left.HotkeyKey == right.HotkeyKey &&
            left.HotkeyModifiers == right.HotkeyModifiers &&
            left.StartupEnabled == right.StartupEnabled &&
            left.StartupExecutablePath == right.StartupExecutablePath;
    }

    private static string ToHex(Color color)
    {
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}
