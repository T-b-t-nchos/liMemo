using liMemo.Forms;
using liMemo.Models;
using liMemo.Services;

namespace liMemo;

internal sealed partial class AppContext : ApplicationContext
{
    private readonly HotkeyService _hotkeyService;
    private readonly TrayIconService _trayIconService;
    private readonly SettingsService _settingsService;
    private readonly DefaultTextService _defaultText = new();

    private readonly AppSettings _settings;

    private MainForm? _mainForm;
    private SettingsForm? _settingsForm;

    public AppContext()
    {
        _settingsService = new SettingsService();

        try
        {
            _settings = _settingsService.Load();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to load settings.\n{ex.Message}\n\n"
                + "The application will start with default settings.",
                "liMemo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            _settings = new AppSettings();
        }

        ThemeService.SetApplicationTheme(_settings.Appearance.Theme);

        _hotkeyService = new HotkeyService();
        _trayIconService = new TrayIconService();

        _hotkeyService.HotkeyPressed += ShowMainForm;

        _trayIconService.ShowMainFormRequested += ShowMainForm;
        _trayIconService.ShowSettingsRequested += ShowSettingsForm;
        _trayIconService.ExitRequested += ExitApplication;

        PreloadMainForm();

        if (!_hotkeyService.Register(
            _settings.Hotkey.Key,
            _settings.Hotkey.Modifiers
        ))
        {
            MessageBox.Show(
                "Failed to register the configured shortcut.\n"
                + "The shortcut may already be in use by another application.",
                "liMemo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        _trayIconService.Initialize();
    }

    private void PreloadMainForm()
    {
        _mainForm = new MainForm(_settings, _defaultText);

        _mainForm.ShowSettingsRequested += ShowSettingsForm;

        _mainForm.FormClosed += (_, _) =>
        {
            _mainForm = null;
        };

        _ = _mainForm.Handle;
    }

    private void ShowMainForm()
    {
        if (_mainForm is null || _mainForm.IsDisposed)
        {
            PreloadMainForm();
        }

        if (!_mainForm!.Visible)
        {
            _mainForm.Show();
        }

        if (_mainForm.WindowState == FormWindowState.Minimized)
        {
            _mainForm.WindowState = FormWindowState.Normal;
        }

        _mainForm.Activate();
    }

    private void ShowSettingsForm()
    {
        if (_settingsForm is null || _settingsForm.IsDisposed)
        {
            _settingsForm = new SettingsForm(_settings, _hotkeyService, _defaultText);

            _settingsForm.FormClosed += (_, _) =>
            {
                _settingsForm = null;
            };

            _settingsForm.SettingsApplied += (_, _) =>
            {
                _mainForm?.ApplyTextDirection();
                try
                {
                    _settingsService.Save(_settings);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Failed to save settings.\n{ex.Message}",
                        "liMemo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            };
        }

        if (!_settingsForm.Visible)
        {
            _settingsForm.Show();
        }

        if (_settingsForm.WindowState == FormWindowState.Minimized)
        {
            _settingsForm.WindowState = FormWindowState.Normal;
        }

        _settingsForm.Activate();
    }

    private void ExitApplication()
    {
        ExitThread();
    }

    protected override void ExitThreadCore()
    {
        try
        {
            _settingsService.Save(_settings);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to save settings.\n{ex.Message}",
                "liMemo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        _hotkeyService.Dispose();
        _trayIconService.Dispose();

        _mainForm?.Close();
        _settingsForm?.Close();

        base.ExitThreadCore();
    }
}
