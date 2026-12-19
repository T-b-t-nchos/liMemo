using System.Runtime.InteropServices;

namespace liMemo.Native;

internal static partial class NativeMethods
{
    // Hotkey related methods
    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool RegisterHotKey(
        IntPtr hWnd,
        int id,
        uint fsModifiers,
        uint vk
    );

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool UnregisterHotKey(
        IntPtr hWnd,
        int id
    );

    internal const int WM_HOTKEY = 0x0312;

    internal const uint MOD_ALT = 0x0001;
    internal const uint MOD_CONTROL = 0x0002;
    internal const uint MOD_SHIFT = 0x0004;
    internal const uint MOD_WIN = 0x0008;


    // Context menu related methods
    [LibraryImport("user32.dll", SetLastError = true)]
    internal static partial IntPtr CreatePopupMenu();

    [LibraryImport(
        "user32.dll",
        EntryPoint = "AppendMenuW",
        SetLastError = true,
        StringMarshalling = StringMarshalling.Utf16
    )]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool AppendMenuW(
        IntPtr hMenu,
        uint uFlags,
        nuint uIDNewItem,
        string? lpNewItem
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

    internal const uint TPM_RIGHTBUTTON = 0x0002;
    internal const uint TPM_RETURNCMD = 0x0100;

    internal const uint WM_NULL = 0x0000;

    [StructLayout(LayoutKind.Sequential)]
    internal struct POINT
    {
        public int X;
        public int Y;
    }


    // Window message constants
    [LibraryImport("dwmapi.dll")]
    internal static partial int DwmSetWindowAttribute(
        IntPtr hwnd,
        int dwAttribute,
        ref uint pvAttribute,
        int cbAttribute
    );

    // Window theme related methods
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


    // Display related methods
    [LibraryImport(
        "user32.dll",
        EntryPoint = "EnumDisplaySettingsW",
        StringMarshalling = StringMarshalling.Utf16
    )]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool EnumDisplaySettings(
        string? deviceName,
        int modeNum,
        ref DEVMODE devMode
    );

    internal const int ENUM_CURRENT_SETTINGS = -1;


    [StructLayout(LayoutKind.Sequential)]
    internal struct POINTL
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    internal struct DEVMODE_DISPLAY_UNION
    {
        [FieldOffset(0)]
        public POINTL Position;

        [FieldOffset(8)]
        public uint DisplayOrientation;

        [FieldOffset(12)]
        public uint DisplayFixedOutput;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct DEVMODE
    {
        public fixed char dmDeviceName[32];

        public ushort dmSpecVersion;
        public ushort dmDriverVersion;
        public ushort dmSize;
        public ushort dmDriverExtra;

        public uint dmFields;

        public DEVMODE_DISPLAY_UNION dmDisplayUnion;

        public short dmColor;
        public short dmDuplex;
        public short dmYResolution;
        public short dmTTOption;
        public short dmCollate;

        public fixed char dmFormName[32];

        public ushort dmLogPixels;
        public uint dmBitsPerPel;
        public uint dmPelsWidth;
        public uint dmPelsHeight;
        public uint dmDisplayFlags;
        public uint dmDisplayFrequency;

        public uint dmICMMethod;
        public uint dmICMIntent;
        public uint dmMediaType;
        public uint dmDitherType;
        public uint dmReserved1;
        public uint dmReserved2;
        public uint dmPanningWidth;
        public uint dmPanningHeight;
    }

    // Native menu theme related methods

    [LibraryImport(
        "kernel32.dll",
        EntryPoint = "LoadLibraryW",
        StringMarshalling = StringMarshalling.Utf16,
        SetLastError = true
    )]
    private static partial IntPtr LoadLibrary(string lpLibFileName);

    [LibraryImport(
        "kernel32.dll",
        EntryPoint = "GetProcAddress",
        SetLastError = true
    )]
    private static partial IntPtr GetProcAddress(
        IntPtr hModule,
        IntPtr lpProcName
    );

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate int SetPreferredAppModeDelegate(int appMode);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void FlushMenuThemesDelegate();

    private static readonly IntPtr UxThemeModule =
        LoadLibrary("uxtheme.dll");

    private static readonly SetPreferredAppModeDelegate? SetPreferredAppModeFunction =
        GetOrdinalFunction<SetPreferredAppModeDelegate>(135);

    private static readonly FlushMenuThemesDelegate? FlushMenuThemesFunction =
        GetOrdinalFunction<FlushMenuThemesDelegate>(136);

    private static T? GetOrdinalFunction<T>(int ordinal)
        where T : Delegate
    {
        if (UxThemeModule == IntPtr.Zero)
        {
            return null;
        }

        IntPtr address = GetProcAddress(
            UxThemeModule,
            new IntPtr(ordinal)
        );

        return address == IntPtr.Zero
            ? null
            : Marshal.GetDelegateForFunctionPointer<T>(address);
    }

    internal static void SetPreferredAppMode(bool darkMode)
    {
        // PreferredAppMode:
        // 1 = AllowDark
        // 3 = ForceLight

        SetPreferredAppModeFunction?.Invoke(
            darkMode ? 1 : 3
        );

        FlushMenuThemesFunction?.Invoke();
    }
}