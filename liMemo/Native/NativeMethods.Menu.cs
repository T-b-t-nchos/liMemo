using System.Runtime.InteropServices;

namespace liMemo.Native;

internal static partial class NativeMethods
{
    [LibraryImport("user32.dll", SetLastError = true)]
    internal static partial IntPtr CreatePopupMenu();

    [LibraryImport("user32.dll", EntryPoint = "AppendMenuW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool AppendMenuW(
        IntPtr hMenu,
        uint uFlags,
        nuint uIDNewItem,
        string? lpNewItem
    );

    [LibraryImport("user32.dll", EntryPoint = "InsertMenuW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool InsertMenuW(
        IntPtr hMenu,
        uint uPosition,
        uint uFlags,
        nuint uIDNewItem,
        string? lpNewItem
    );

    [LibraryImport("user32.dll", SetLastError = true)]
    internal static partial int GetMenuItemCount(IntPtr hMenu);

    [LibraryImport("user32.dll", SetLastError = true)]
    internal static partial IntPtr GetSystemMenu(
        IntPtr hWnd,
        [MarshalAs(UnmanagedType.Bool)] bool bRevert
    );

    [LibraryImport("user32.dll", SetLastError = true)]
    internal static partial uint TrackPopupMenu(
        IntPtr hMenu,
        uint uFlags,
        int x,
        int y,
        int nReserved,
        IntPtr hWnd,
        IntPtr prcRect
    );

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool DestroyMenu(IntPtr hMenu);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool GetCursorPos(out POINT lpPoint);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool SetForegroundWindow(IntPtr hWnd);

    [LibraryImport("user32.dll", EntryPoint = "PostMessageW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool PostMessage(
        IntPtr hWnd,
        uint msg,
        IntPtr wParam,
        IntPtr lParam
    );

    internal const uint MF_STRING = 0x0000;
    internal const uint MF_SEPARATOR = 0x0800;
    internal const uint MF_BYPOSITION = 0x0400;

    internal const uint TPM_RIGHTBUTTON = 0x0002;
    internal const uint TPM_RETURNCMD = 0x0100;

    internal const uint WM_NULL = 0x0000;
    internal const uint WM_SYSCOMMAND = 0x0112;

    internal const nuint ID_SETTINGS = 0x1F00;

    [StructLayout(LayoutKind.Sequential)]
    internal struct POINT
    {
        public int X;
        public int Y;
    }
}
