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
    private readonly DefaultTextService _defaultText;
    private string _savedText = string.Empty;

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

    internal SettingsForm(AppSettings settings, HotkeyService hotkeyService, DefaultTextService defaultText)
    {
        InitializeComponent();

        _settings = settings;
        _hotkeyService = hotkeyService;
        _defaultText = defaultText;

        InitializeSettings();
        UpdateStartupStatus();
        UpdateApplyButtonState();

        ThemeService.Apply(this, _settings.Appearance.Theme);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // Include both padding edges after WinForms has scaled the rows for the display.
        int contentHeight = contentLayout.GetRowHeights().Sum() + contentLayout.Padding.Vertical;
        contentLayout.AutoScrollMinSize = new Size(0, contentHeight);

        try
        {
            DefaultTextSaved(_defaultText.Load());
        }
        catch (Exception ex)
        {
            defaultTextBox.Enabled = false;
            MessageBox.Show(this, ex.Message, "Failed to load default text",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        _defaultText.Saved += DefaultTextSaved;
        Disposed += (_, _) => _defaultText.Saved -= DefaultTextSaved;
    }

    private void DefaultTextSaved(string text)
    {
        bool editing = defaultTextBox.Text != _savedText;
        _savedText = text;
        if (!editing)
        {
            defaultTextBox.Text = text;
        }
        defaultTextBox.Enabled = true;
        UpdateApplyButtonState();
    }

    private void InitializeSettings()
    {
        // Appearance
        fontButton.Text = _settings.Appearance.FontFamily;
        fontSizeNumeric.Value = (decimal)_settings.Appearance.FontSize;

        backgroundColorButton.BackColor = ColorTranslator.FromHtml(_settings.Appearance.BackgroundColor);
        foregroundColorButton.BackColor = ColorTranslator.FromHtml(_settings.Appearance.ForegroundColor);

        themeComboBox.DataSource = Enum.GetValues<UiTheme>();
        themeComboBox.SelectedItem = _settings.Appearance.Theme;

        // Layout
        marginXNumeric.Value = _settings.Display.MarginX;
        marginYNumeric.Value = _settings.Display.MarginY;
        defaultWidthNumeric.Value = _settings.Display.DefaultWidth;

        hideTitleBarCheckBox.Checked = _settings.Display.HideTitleBar;

        startPositionComboBox.DataSource = Enum.GetValues<WindowPosition>();
        startPositionComboBox.SelectedItem = _settings.Display.StartPosition;

        InitializeDisplaySelector();

        // Behavior
        messageDialogCheckBox.Checked = _settings.Display.MessageDisplayMode.HasFlag(MessageDisplayMode.Dialog);
        messageNotificationCheckBox.Checked = _settings.Display.MessageDisplayMode.HasFlag(MessageDisplayMode.WindowsNotification);
        messageTitleBarCheckBox.Checked = _settings.Display.MessageDisplayMode.HasFlag(MessageDisplayMode.TitleBar);

        rightToLeftCheckBox.Checked = _settings.Input.RightToLeftText;
        multilinePasteModeComboBox.DataSource = Enum.GetValues<MultilinePasteMode>();
        multilinePasteModeComboBox.SelectedItem = _settings.Input.MultilinePasteMode;
        autoSaveDefaultCheckBox.Checked = _settings.Input.AutoSaveDefaultText;
        defaultTextBox.PasteMode = _settings.Input.MultilinePasteMode;

        _hotkeyKey = _settings.Hotkey.Key;
        _hotkeyModifiers = _settings.Hotkey.Modifiers;
        UpdateHotkeyText();

        // Startup
        startupEnabledCheckBox.Checked = _settings.Startup.Enabled;
        startupPathTextBox.Text = _settings.Startup.ExecutablePath;

        _appliedSettings.CopyFrom(_settings);
    }

    private void InitializeDisplaySelector()
    {
        Screen[] screens = [.. Screen.AllScreens
            .OrderByDescending(screen => screen.Primary)
            .ThenBy(screen => screen.DeviceName)];

        DisplayOption[] options = [.. screens
            .Select((screen, index) =>
            {
                string primaryLabel = screen.Primary ? " (Primary)" : string.Empty;
                string resolution = GetDisplayResolution(screen.DeviceName);

                return new DisplayOption(
                    screen.DeviceName,
                    $"Display {index + 1}{primaryLabel} — {resolution}",
                    screen.Primary
                );
            })];

        displayComboBox.DataSource = options;

        DisplayOption? selectedDisplay = options.FirstOrDefault(
            option => string.Equals(
                option.DeviceName,
                _settings.Display.DisplayDeviceName,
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

    private void FontButton_Click(object? sender, EventArgs e)
    {
        using Font initialFont = new(_settings.Appearance.FontFamily, (float)fontSizeNumeric.Value);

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

    private void BackgroundColorButton_Click(object? sender, EventArgs e)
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

    private void ForegroundColorButton_Click(object? sender, EventArgs e)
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

    private void HotkeyTextBox_Enter(object? sender, EventArgs e)
    {
        hotkeyTextBox.Text = $"Press new shortcut key... (current: {GetHotkeyText(_hotkeyKey, _hotkeyModifiers)})";
        hotkeyTextBox.SelectAll();
    }

    private void HotkeyTextBox_KeyDown(object? sender, KeyEventArgs e)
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

    private void StartupEnabledCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        startupPathTextBox.Enabled = startupEnabledCheckBox.Checked;
        startupBrowseButton.Enabled = startupEnabledCheckBox.Checked;

        UpdateStartupStatus();
        UpdateApplyButtonState();
    }

    private void StartupPathTextBox_TextChanged(object? sender, EventArgs e)
    {
        UpdateStartupStatus();
        UpdateApplyButtonState();
    }

    private void StartupBrowseButton_Click(object? sender, EventArgs e)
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

        if (!settings.Startup.Enabled)
        {
            key.DeleteValue(StartupRegistryValueName, false);
            return;
        }

        string executablePath = Path.GetFullPath(settings.Startup.ExecutablePath);

        if (!File.Exists(executablePath))
        {
            throw new FileNotFoundException("The startup executable does not exist.", executablePath);
        }

        key.SetValue(StartupRegistryValueName, $"\"{executablePath}\"", RegistryValueKind.String);
    }

    private void SettingControl_ValueChanged(object? sender, EventArgs e)
    {
        if (sender == rightToLeftCheckBox)
        {
            defaultTextBox.RightToLeft = rightToLeftCheckBox.Checked ? RightToLeft.Yes : RightToLeft.No;
        }

        UpdateApplyButtonState();
    }

    private void ApplyButton_Click(object? sender, EventArgs e)
    {
        ApplySettings();
    }

    private void OkButton_Click(object? sender, EventArgs e)
    {
        if (!ApplySettings())
        {
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void CancelButton_Click(object? sender, EventArgs e)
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
            updatedSettings.Appearance.FontFamily = fontButton.Text;
            updatedSettings.Appearance.FontSize = (float)fontSizeNumeric.Value;

            updatedSettings.Appearance.BackgroundColor = ToHex(backgroundColorButton.BackColor);
            updatedSettings.Appearance.ForegroundColor = ToHex(foregroundColorButton.BackColor);

            updatedSettings.Appearance.Theme = (UiTheme)themeComboBox.SelectedItem!;

            // Layout
            updatedSettings.Display.MarginX = (int)marginXNumeric.Value;
            updatedSettings.Display.MarginY = (int)marginYNumeric.Value;
            updatedSettings.Display.DefaultWidth = (int)defaultWidthNumeric.Value;

            updatedSettings.Display.HideTitleBar = hideTitleBarCheckBox.Checked;
            updatedSettings.Display.StartPosition = (WindowPosition)startPositionComboBox.SelectedItem!;

            if (displayComboBox.SelectedItem is DisplayOption selectedDisplay)
            {
                updatedSettings.Display.DisplayDeviceName = selectedDisplay.Value;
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

            updatedSettings.Display.MessageDisplayMode = displayMode;
            updatedSettings.Input.RightToLeftText = rightToLeftCheckBox.Checked;
            updatedSettings.Input.MultilinePasteMode = (MultilinePasteMode)multilinePasteModeComboBox.SelectedItem!;
            updatedSettings.Input.AutoSaveDefaultText = autoSaveDefaultCheckBox.Checked;

            // Hotkey
            updatedSettings.Hotkey.Key = _hotkeyKey;
            updatedSettings.Hotkey.Modifiers = _hotkeyModifiers;

            // Startup
            updatedSettings.Startup.Enabled = startupEnabledCheckBox.Checked;
            updatedSettings.Startup.ExecutablePath = startupPathTextBox.Text.Trim();

            updatedSettings.Validate();

            if (updatedSettings.Startup.Enabled &&
                !File.Exists(updatedSettings.Startup.ExecutablePath))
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
            if (!_hotkeyService.Register(updatedSettings.Hotkey.Key, updatedSettings.Hotkey.Modifiers))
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

            if (defaultTextBox.Text != _savedText)
            {
                _defaultText.Save(defaultTextBox.Text);
            }
            defaultTextBox.PasteMode = updatedSettings.Input.MultilinePasteMode;

            _settings.CopyFrom(updatedSettings);
            _appliedSettings.CopyFrom(updatedSettings);

            ThemeService.Apply(this, _settings.Appearance.Theme);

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
        currentSettings.Appearance.FontFamily = fontButton.Text;
        currentSettings.Appearance.FontSize = (float)fontSizeNumeric.Value;

        currentSettings.Appearance.BackgroundColor = ToHex(backgroundColorButton.BackColor);
        currentSettings.Appearance.ForegroundColor = ToHex(foregroundColorButton.BackColor);

        if (themeComboBox.SelectedItem is UiTheme theme)
        {
            currentSettings.Appearance.Theme = theme;
        }

        // Layout
        currentSettings.Display.MarginX = (int)marginXNumeric.Value;
        currentSettings.Display.MarginY = (int)marginYNumeric.Value;
        currentSettings.Display.DefaultWidth = (int)defaultWidthNumeric.Value;

        currentSettings.Display.HideTitleBar = hideTitleBarCheckBox.Checked;

        if (startPositionComboBox.SelectedItem is WindowPosition position)
        {
            currentSettings.Display.StartPosition = position;
        }

        if (displayComboBox.SelectedItem is DisplayOption selectedDisplay)
        {
            currentSettings.Display.DisplayDeviceName = selectedDisplay.Value;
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

        currentSettings.Display.MessageDisplayMode = displayMode;

        currentSettings.Input.RightToLeftText = rightToLeftCheckBox.Checked;
        if (multilinePasteModeComboBox.SelectedItem is MultilinePasteMode pasteMode)
        {
            currentSettings.Input.MultilinePasteMode = pasteMode;
        }

        // Hotkey
        currentSettings.Hotkey.Key = _hotkeyKey;
        currentSettings.Hotkey.Modifiers = _hotkeyModifiers;

        // Startup
        currentSettings.Startup.Enabled = startupEnabledCheckBox.Checked;
        currentSettings.Startup.ExecutablePath = startupPathTextBox.Text.Trim();

        currentSettings.Input.AutoSaveDefaultText = autoSaveDefaultCheckBox.Checked;
        bool settingsChanged = !SettingsAreEqual(currentSettings, _appliedSettings)
            || defaultTextBox.Text != _savedText;
        bool startupRegistrationOutOfSync = IsStartupRegistrationOutOfSync(currentSettings);

        applyButton.Enabled = settingsChanged || startupRegistrationOutOfSync;
    }

    private static bool IsStartupRegistrationOutOfSync(AppSettings settings)
    {
        string? registeredPath = GetRegisteredStartupPath();

        if (!settings.Startup.Enabled)
        {
            return registeredPath is not null;
        }

        if (string.IsNullOrWhiteSpace(settings.Startup.ExecutablePath))
        {
            return registeredPath is not null;
        }

        return registeredPath is null || !PathsEqual(registeredPath, settings.Startup.ExecutablePath);
    }

    private static bool SettingsAreEqual(AppSettings left, AppSettings right)
    {
        return
            left.Appearance.FontFamily == right.Appearance.FontFamily &&
            left.Appearance.FontSize == right.Appearance.FontSize &&
            left.Appearance.BackgroundColor == right.Appearance.BackgroundColor &&
            left.Appearance.ForegroundColor == right.Appearance.ForegroundColor &&
            left.Appearance.Theme == right.Appearance.Theme &&

            left.Display.MarginX == right.Display.MarginX &&
            left.Display.MarginY == right.Display.MarginY &&
            left.Display.DefaultWidth == right.Display.DefaultWidth &&
            left.Display.HideTitleBar == right.Display.HideTitleBar &&
            left.Display.StartPosition == right.Display.StartPosition &&
            left.Display.DisplayDeviceName == right.Display.DisplayDeviceName &&
            left.Display.MessageDisplayMode == right.Display.MessageDisplayMode &&

            left.Input.RightToLeftText == right.Input.RightToLeftText &&
            left.Input.MultilinePasteMode == right.Input.MultilinePasteMode &&
            left.Input.AutoSaveDefaultText == right.Input.AutoSaveDefaultText &&

            left.Hotkey.Key == right.Hotkey.Key &&
            left.Hotkey.Modifiers == right.Hotkey.Modifiers &&

            left.Startup.Enabled == right.Startup.Enabled &&
            left.Startup.ExecutablePath == right.Startup.ExecutablePath;
    }

    private static string ToHex(Color color)
    {
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}
