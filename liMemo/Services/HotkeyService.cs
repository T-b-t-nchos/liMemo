using liMemo.Native;

namespace liMemo.Services;

internal sealed class HotkeyService : IDisposable
{
    private const int HotkeyId = 1;

    private readonly HotkeyWindow _window;

    public event Action? HotkeyPressed;

    public HotkeyService()
    {
        _window = new HotkeyWindow();

        _window.HotkeyPressed += () => HotkeyPressed?.Invoke();
    }

    public bool Register()
    {
        return NativeMethods.RegisterHotKey(
            _window.Handle,
            HotkeyId,
            NativeMethods.MOD_CONTROL | NativeMethods.MOD_SHIFT,
            (uint)Keys.Space
        );
    }

    public void Dispose()
    {
        NativeMethods.UnregisterHotKey(_window.Handle, HotkeyId);
        _window.Dispose();
    }

    private sealed class HotkeyWindow : NativeWindow, IDisposable
    {
        public event Action? HotkeyPressed;

        public HotkeyWindow()
        {
            CreateHandle(new CreateParams());
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY &&
                m.WParam.ToInt32() == HotkeyId)
            {
                HotkeyPressed?.Invoke();
            }

            base.WndProc(ref m);
        }

        public void Dispose()
        {
            DestroyHandle();
        }
    }
}