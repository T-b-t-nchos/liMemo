using System.Runtime.InteropServices;

namespace liMemo.Native;

internal static partial class NativeMethods
{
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
}
