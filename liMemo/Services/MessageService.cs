using liMemo.Models;
using System.Diagnostics;

namespace liMemo.Services;

internal static class MessageService
{
    private static NotifyIcon? _notifyIcon;

    public static void Show(AppSettings settings, string message, MessageStatus status, Form? owner = null, Action<string>? titleBarAction = null)
    {
        MessageDisplayMode displayMode = settings.Display.MessageDisplayMode;

        if (displayMode.HasFlag(MessageDisplayMode.Dialog))
        {
            ShowDialog(message, status, owner);
        }

        if (displayMode.HasFlag(MessageDisplayMode.WindowsNotification))
        {
            ShowWindowsNotification(message, status);
        }

        if (displayMode.HasFlag(MessageDisplayMode.TitleBar) && !settings.Display.HideTitleBar && titleBarAction is not null)
        {
            titleBarAction($"liMemo - {status}: {message} ({DateTime.Now:yyyy-MM-dd HH:mm:ss})");
        }
    }

    private static void ShowDialog(string message, MessageStatus status, Form? owner)
    {
        MessageBox.Show(
            owner,
            message,
            "liMemo",
            MessageBoxButtons.OK,
            status switch
            {
                MessageStatus.Error => MessageBoxIcon.Error,
                MessageStatus.Warn => MessageBoxIcon.Warning,
                _ => MessageBoxIcon.Information
            }
        );
    }

    private static void ShowWindowsNotification(string message, MessageStatus status)
    {
        try
        {
            _notifyIcon ??= new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Text = "liMemo",
                Visible = true
            };

            _notifyIcon.ShowBalloonTip(
                3000,
                $"liMemo - {status switch
                {
                    MessageStatus.Success => "Success",
                    MessageStatus.Error => "Error",
                    MessageStatus.Warn => "Warning",
                    MessageStatus.Info => "Information",
                    _ => "liMemo"
                }}",
                message,
                status switch
                {
                    MessageStatus.Error => ToolTipIcon.Error,
                    MessageStatus.Warn => ToolTipIcon.Warning,
                    _ => ToolTipIcon.Info
                }
            );
        }
        catch (Exception ex)
        {
            Trace.TraceError($"Failed to show Windows notification: {ex}");
        }
    }

    public static void Shutdown()
    {
        _notifyIcon?.Dispose();
        _notifyIcon = null;
    }
}

internal enum MessageStatus
{
    Success,
    Error,
    Warn,
    Info
}
