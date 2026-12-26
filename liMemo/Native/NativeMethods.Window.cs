using System.Runtime.InteropServices;

namespace liMemo.Native;

internal static partial class NativeMethods
{
    internal const int WM_NCHITTEST = 0x0084;
    internal const int HTCLIENT = 1;
    internal const int HTCAPTION = 2;

    [LibraryImport("dwmapi.dll")]
    internal static partial int DwmSetWindowAttribute(
        IntPtr hwnd,
        int dwAttribute,
        ref uint pvAttribute,
        int cbAttribute
    );

    [LibraryImport(
        "uxtheme.dll",
        EntryPoint = "SetWindowTheme",
        StringMarshalling = StringMarshalling.Utf16
    )]
    internal static partial int SetWindowTheme(
        IntPtr hwnd,
        string? pszSubAppName,
        string? pszSubIdList
    );

    internal const int DWMWA_CAPTION_COLOR = 35;
    internal const int DWMWA_TEXT_COLOR = 36;

    internal const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    internal const int DWMWA_SYSTEMBACKDROP_TYPE = 38;

    internal const uint DWMSBT_MAINWINDOW = 2;
}
