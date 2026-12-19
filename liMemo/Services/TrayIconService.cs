using liMemo.Native;

namespace liMemo.Services;

internal sealed partial class TrayIconService : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly MenuOwnerWindow _ownerWindow;

    private bool _disposed;

    private const uint ID_MAIN = 1;
    private const uint ID_SETTINGS = 2;
    private const uint ID_EXIT = 3;

    public event Action? ShowMainFormRequested;
    public event Action? ShowSettingsRequested;
    public event Action? ExitRequested;

    public TrayIconService()
    {
        _ownerWindow = new MenuOwnerWindow();

        _notifyIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "liMemo",
            Visible = false
        };

        _notifyIcon.MouseUp += OnNotifyIconMouseUp;

        _notifyIcon.DoubleClick += (_, _) =>
            ShowMainFormRequested?.Invoke();
    }

    public void Initialize()
    {
        _notifyIcon.Visible = true;
    }

    private void OnNotifyIconMouseUp(
        object? sender,
        MouseEventArgs e
    )
    {
        if (e.Button == MouseButtons.Right)
        {
            ShowContextMenu();
        }
    }

    private void ShowContextMenu()
    {
        IntPtr hMenu = NativeMethods.CreatePopupMenu();

        if (hMenu == IntPtr.Zero)
        {
            return;
        }

        try
        {
            NativeMethods.AppendMenuW(
                hMenu,
                NativeMethods.MF_STRING,
                ID_MAIN,
                "Open liMemo"
            );

            NativeMethods.AppendMenuW(
                hMenu,
                NativeMethods.MF_STRING,
                ID_SETTINGS,
                "Settings"
            );

            NativeMethods.AppendMenuW(
                hMenu,
                NativeMethods.MF_SEPARATOR,
                0,
                null
            );

            NativeMethods.AppendMenuW(
                hMenu,
                NativeMethods.MF_STRING,
                ID_EXIT,
                "Exit"
            );

            NativeMethods.GetCursorPos(out var point);

            NativeMethods.SetForegroundWindow(
                _ownerWindow.Handle
            );

            uint command = NativeMethods.TrackPopupMenu(
                hMenu,
                NativeMethods.TPM_RIGHTBUTTON |
                NativeMethods.TPM_RETURNCMD,
                point.X,
                point.Y,
                0,
                _ownerWindow.Handle,
                IntPtr.Zero
            );

            // メニュー終了後の通知
            NativeMethods.PostMessage(
                _ownerWindow.Handle,
                NativeMethods.WM_NULL,
                IntPtr.Zero,
                IntPtr.Zero
            );

            switch (command)
            {
                case ID_MAIN:
                    ShowMainFormRequested?.Invoke();
                    break;

                case ID_SETTINGS:
                    ShowSettingsRequested?.Invoke();
                    break;

                case ID_EXIT:
                    ExitRequested?.Invoke();
                    break;
            }
        }
        finally
        {
            NativeMethods.DestroyMenu(hMenu);
        }
    }

    public void SetIcon(Icon icon)
    {
        _notifyIcon.Icon = icon;
    }

    public void SetTooltip(string text)
    {
        _notifyIcon.Text = text;
    }

    public void ShowBalloonTip(
        string title,
        string text,
        ToolTipIcon icon = ToolTipIcon.Info
    )
    {
        _notifyIcon.BalloonTipTitle = title;
        _notifyIcon.BalloonTipText = text;
        _notifyIcon.BalloonTipIcon = icon;

        _notifyIcon.ShowBalloonTip(3000);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();

        _ownerWindow.Dispose();
    }

    private sealed partial class MenuOwnerWindow : NativeWindow, IDisposable
    {
        public MenuOwnerWindow()
        {
            CreateHandle(new CreateParams());
        }

        public void Dispose()
        {
            DestroyHandle();
        }
    }
}
