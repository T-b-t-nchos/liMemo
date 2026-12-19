using liMemo.Models;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using System.Diagnostics;

namespace liMemo.Services;

internal static class MessageService
{
    private static bool _isInitialized;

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
            string nowTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            titleBarAction($"liMemo - {status}: {message} ({nowTime})");
        }
    }

    private static void ShowDialog(string message, MessageStatus status, Form? owner)
    {
        MessageBoxIcon icon = status switch
        {
            MessageStatus.Error => MessageBoxIcon.Error,
            MessageStatus.Warn => MessageBoxIcon.Warning,
            MessageStatus.Info => MessageBoxIcon.Information,
            _ => MessageBoxIcon.Information
        };

        MessageBox.Show(
            owner,
            message,
            "liMemo",
            MessageBoxButtons.OK,
            icon
        );
    }

    private static void ShowWindowsNotification(string message, MessageStatus status)
    {
        try
        {
            EnsureInitialized();

            string title = status switch
            {
                MessageStatus.Success => "Success",
                MessageStatus.Error => "Error",
                MessageStatus.Warn => "Warning",
                MessageStatus.Info => "Information",
                _ => "liMemo"
            };

            var notification = new AppNotificationBuilder()
                .AddText($"liMemo - {title}")
                .AddText(message)
                .BuildNotification();

            AppNotificationManager.Default.Show(notification);
        }
        catch (Exception ex)
        {
            Trace.TraceError($"Failed to show Windows notification: {ex}");
        }
    }

    private static void EnsureInitialized()
    {
        if (_isInitialized)
        {
            return;
        }

        AppNotificationManager.Default.NotificationInvoked += OnNotificationInvoked;

        AppNotificationManager.Default.Register();

        _isInitialized = true;
    }

    private static void OnNotificationInvoked(AppNotificationManager sender, AppNotificationActivatedEventArgs args)
    {
        // Notification activation is not handled yet.
    }

    public static void Shutdown()
    {
        if (!_isInitialized)
        {
            return;
        }

        AppNotificationManager.Default.Unregister();

        AppNotificationManager.Default.NotificationInvoked -= OnNotificationInvoked;

        _isInitialized = false;
    }
}

internal enum MessageStatus
{
    Success,
    Error,
    Warn,
    Info
}
