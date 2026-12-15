using liMemo.Forms;
using liMemo.Services;

namespace liMemo;

internal sealed class AppContext : ApplicationContext
{
    private readonly HotkeyService _hotkeyService;
    private readonly TrayIconService _trayIconService;

    private MainForm? _mainForm;
    private SettingsForm? _settingsForm;

    public AppContext()
    {
        _hotkeyService = new HotkeyService();
        _trayIconService = new TrayIconService();

        _hotkeyService.HotkeyPressed += ShowMainForm;

        _trayIconService.ShowMainFormRequested += ShowMainForm;
        _trayIconService.ShowSettingsRequested += ShowSettingsForm;
        _trayIconService.ExitRequested += ExitApplication;

        // MainFormを事前生成
        PreloadMainForm();

        if (!_hotkeyService.Register())
        {
            MessageBox.Show(
                "Ctrl + Shift + Space の登録に失敗しました。\n"
                + "他のアプリケーションと競合している可能性があります。",
                "liMemo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        // タスクトレイ初期化
        _trayIconService.Initialize();
    }

    private void PreloadMainForm()
    {
        _mainForm = new MainForm();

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
            _settingsForm = new SettingsForm();

            _settingsForm.FormClosed += (_, _) =>
            {
                _settingsForm = null;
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
        // サービスの解放
        _hotkeyService.Dispose();
        _trayIconService.Dispose();

        // フォームの解放
        _mainForm?.Close();
        _settingsForm?.Close();

        base.ExitThreadCore();
    }
}