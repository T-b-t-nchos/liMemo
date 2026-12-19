using System.Runtime.InteropServices;

namespace liMemo.Native;

internal static partial class NativeMethods
{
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
