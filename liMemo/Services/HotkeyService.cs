using liMemo.Models;
using liMemo.Native;

namespace liMemo.Services;

internal sealed partial class HotkeyService : IDisposable
{
    private const int HotkeyId = 1;

    private readonly HotkeyWindow _window;

    private int _registeredKey;
    private HotkeyModifiers _registeredModifiers;
    private bool _isRegistered;

    public event Action? HotkeyPressed;

    public HotkeyService()
    {
        _window = new HotkeyWindow();

        _window.HotkeyPressed += () => HotkeyPressed?.Invoke();
    }

    public bool Register(int key, HotkeyModifiers modifiers)
    {
        uint nativeModifiers = ConvertModifiers(modifiers);

        if (_isRegistered &&
            _registeredKey == key &&
            _registeredModifiers == modifiers)
        {
            return true;
        }

        int previousKey = _registeredKey;
        HotkeyModifiers previousModifiers = _registeredModifiers;
        bool hadPreviousRegistration = _isRegistered;

        if (hadPreviousRegistration)
        {
            if (!NativeMethods.UnregisterHotKey(_window.Handle, HotkeyId))
            {
                return false;
            }

            _isRegistered = false;
        }

        bool success = NativeMethods.RegisterHotKey(
            _window.Handle,
            HotkeyId,
            nativeModifiers,
            (uint)key
        );

        if (success)
        {
            _registeredKey = key;
            _registeredModifiers = modifiers;
            _isRegistered = true;

            return true;
        }

        // Restore the previous registration if the new one fails.
        if (hadPreviousRegistration)
        {
            _isRegistered = NativeMethods.RegisterHotKey(
                _window.Handle,
                HotkeyId,
                ConvertModifiers(previousModifiers),
                (uint)previousKey
            );

            if (_isRegistered)
            {
                _registeredKey = previousKey;
                _registeredModifiers = previousModifiers;
            }
        }

        return false;
    }

    private static uint ConvertModifiers(HotkeyModifiers modifiers)
    {
        uint result = 0;

        if (modifiers.HasFlag(HotkeyModifiers.Control))
        {
            result |= NativeMethods.MOD_CONTROL;
        }

        if (modifiers.HasFlag(HotkeyModifiers.Shift))
        {
            result |= NativeMethods.MOD_SHIFT;
        }

        if (modifiers.HasFlag(HotkeyModifiers.Alt))
        {
            result |= NativeMethods.MOD_ALT;
        }

        return result;
    }

    public void Dispose()
    {
        if (_isRegistered)
        {
            NativeMethods.UnregisterHotKey(_window.Handle, HotkeyId);
            _isRegistered = false;
        }

        _window.Dispose();
    }

    private sealed partial class HotkeyWindow : NativeWindow, IDisposable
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
