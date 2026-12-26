using liMemo.Models;
using liMemo.Native;
using liMemo.Services;
using System.Runtime.InteropServices;

namespace liMemo.Forms;

public partial class MainForm : Form
{
    const string DefaultTitle = "liMemo";

    private readonly AppSettings _settings;
    private readonly DefaultTextService _defaultText;
    private readonly System.Windows.Forms.Timer _autoSaveTimer;
    private string _lastDefault = string.Empty;

    public event Action? ShowSettingsRequested;

    private float DpiScale => DeviceDpi / 96f;

    internal MainForm(AppSettings settings, DefaultTextService defaultText)
    {
        InitializeComponent();

        _settings = settings;
        _defaultText = defaultText;
        components ??= new System.ComponentModel.Container();
        _autoSaveTimer = new System.Windows.Forms.Timer(components) { Interval = 500 };
        _autoSaveTimer.Tick += (_, _) => FlushAutoSave();

        Width = _settings.Display.DefaultWidth;

        if (_settings.Display.HideTitleBar)
        {
            ControlBox = !_settings.Display.HideTitleBar;
            Text = string.Empty;
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ApplyTextDirection();
        textBox.PasteMode = _settings.Input.MultilinePasteMode;
        try
        {
            _lastDefault = _defaultText.Load();
            textBox.Text = _lastDefault;
        }
        catch (Exception ex)
        {
            ShowMessage($"Failed to load default text: {ex.Message}", MessageStatus.Error);
        }

        _defaultText.Saved += DefaultTextSaved;
        Disposed += (_, _) => _defaultText.Saved -= DefaultTextSaved;
        textBox.TextChanged += ScheduleAutoSave;
    }

    private void DefaultTextSaved(string text)
    {
        // Preserve an unsaved draft when the default changes in Settings.
        if (textBox.Text == _lastDefault && textBox.Text != text)
        {
            textBox.Text = text;
        }
        _lastDefault = text;
        _autoSaveTimer.Stop();
    }

    private void ScheduleAutoSave(object? sender, EventArgs e)
    {
        _autoSaveTimer.Stop();
        if (_settings.Input.AutoSaveDefaultText)
        {
            _autoSaveTimer.Start();
        }
    }

    private void FlushAutoSave()
    {
        if (_autoSaveTimer.Enabled && _settings.Input.AutoSaveDefaultText)
        {
            SaveDefaultText(showSuccess: false);
        }
        _autoSaveTimer.Stop();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        FlushAutoSave();
        base.OnFormClosing(e);
    }

    private void SaveDefaultText(bool showSuccess)
    {
        _autoSaveTimer.Stop();
        try
        {
            _defaultText.Save(textBox.Text);
            if (showSuccess)
            {
                ShowMessage("Default text saved", MessageStatus.Success);
            }
        }
        catch (Exception ex)
        {
            ShowMessage($"Failed to save default text: {ex.Message}", MessageStatus.Error);
        }
    }

    internal void ApplyTextDirection()
    {
        textBox.RightToLeft = _settings.Input.RightToLeftText ? RightToLeft.Yes : RightToLeft.No;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        ForeColor = ColorTranslator.FromHtml(_settings.Appearance.ForegroundColor);
        BackColor = ColorTranslator.FromHtml(_settings.Appearance.BackgroundColor);

        textBox.ForeColor = ForeColor;
        textBox.BackColor = BackColor;
        textBox.Font = new Font(
            _settings.Appearance.FontFamily,
            _settings.Appearance.FontSize
        );

        UpdateWindowPosition();
        UpdateTitleBarColor();

        AddContentsToSystemMenu();
    }

    private void AddContentsToSystemMenu()
    {
        if (_settings.Display.HideTitleBar)
        {
            return;
        }

        IntPtr hMenu = NativeMethods.GetSystemMenu(Handle, false);

        if (hMenu == IntPtr.Zero)
        {
            return;
        }

        int itemCount = NativeMethods.GetMenuItemCount(hMenu);

        if (itemCount < 2)
        {
            return;
        }

        // Insert Settings before Close.
        NativeMethods.InsertMenuW(
            hMenu,
            (uint)(itemCount - 1),
            NativeMethods.MF_BYPOSITION | NativeMethods.MF_STRING,
            NativeMethods.ID_SETTINGS,
            "Settings"
        );

        // Insert a separator between Settings and Close.
        itemCount = NativeMethods.GetMenuItemCount(hMenu);

        NativeMethods.InsertMenuW(
            hMenu,
            (uint)(itemCount - 1),
            NativeMethods.MF_BYPOSITION | NativeMethods.MF_SEPARATOR,
            0,
            null
        );
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WM_SYSCOMMAND &&
            (nuint)m.WParam == NativeMethods.ID_SETTINGS)
        {
            ShowSettingsRequested?.Invoke();
            return;
        }

        base.WndProc(ref m);

        if (m.Msg == NativeMethods.WM_NCHITTEST && m.Result == NativeMethods.HTCLIENT)
        {
            var point = PointToClient(new Point(unchecked((int)m.LParam)));
            if (!textBox.Bounds.Contains(point))
            {
                m.Result = NativeMethods.HTCAPTION;
            }
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        UpdateWindowSize();
    }

    // Update the window size based on the text box font size
    private void UpdateWindowSize()
    {
        const float VerticalPaddingRatio = 0.4f;

        float fontSize = textBox.Font.Size;
        float dpiScale = DpiScale;

        int horizontalPadding = (int)Math.Ceiling(9 * dpiScale);

        int verticalPadding = (int)Math.Ceiling(fontSize * VerticalPaddingRatio * dpiScale);

        int textHeight = TextRenderer.MeasureText(
            "abcdefghijklmnopqrstuvwxyz" +
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
            "0123456789" +
            "!@#$%^&*()-+" +
            "あア漢",
            textBox.Font,
            Size.Empty,
            TextFormatFlags.NoPadding
        ).Height;

        int windowHeight = textHeight + verticalPadding * 2;

        int nonClientHeight = Height - ClientSize.Height;
        int formHeight = windowHeight + nonClientHeight;

        MinimumSize = new Size(400, formHeight);
        MaximumSize = new Size(8000, formHeight);

        Height = formHeight;

        textBox.Location = new Point(
            horizontalPadding,
            ClientSize.Height - textHeight - verticalPadding
        );

        textBox.Size = new Size(
            ClientSize.Width - horizontalPadding * 2,
            textHeight
        );
    }

    // Update the title bar color
    private void UpdateTitleBarColor()
    {
        uint color = (uint)ColorTranslator.ToWin32(BackColor);

        int result = NativeMethods.DwmSetWindowAttribute(
            Handle,
            NativeMethods.DWMWA_CAPTION_COLOR,
            ref color,
            sizeof(uint)
        );

        Marshal.ThrowExceptionForHR(result);
    }

    // Position the form based on the configured start position
    private void UpdateWindowPosition()
    {
        float dpiScale = DpiScale;

        int marginX = (int)Math.Ceiling(_settings.Display.MarginX * dpiScale);
        int marginY = (int)Math.Ceiling(_settings.Display.MarginY * dpiScale);

        Screen targetScreen = Screen.AllScreens.FirstOrDefault(screen => string.Equals(screen.DeviceName, _settings.Display.DisplayDeviceName, StringComparison.OrdinalIgnoreCase)) ?? Screen.PrimaryScreen ?? Screen.FromControl(this);

        Rectangle workingArea = targetScreen.WorkingArea;

        int x = _settings.Display.StartPosition switch
        {
            Models.WindowPosition.TopLeft or
            Models.WindowPosition.CenterLeft or
            Models.WindowPosition.BottomLeft
                => workingArea.Left + marginX,

            Models.WindowPosition.TopCenter or
            Models.WindowPosition.CenterCenter or
            Models.WindowPosition.BottomCenter
                => workingArea.Left + (workingArea.Width - Width) / 2,

            Models.WindowPosition.TopRight or
            Models.WindowPosition.CenterRight or
            Models.WindowPosition.BottomRight
                => workingArea.Right - Width - marginX,

            _ => workingArea.Left + marginX
        };

        int y = _settings.Display.StartPosition switch
        {
            Models.WindowPosition.TopLeft or
            Models.WindowPosition.TopCenter or
            Models.WindowPosition.TopRight
                => workingArea.Top + marginY,

            Models.WindowPosition.CenterLeft or
            Models.WindowPosition.CenterCenter or
            Models.WindowPosition.CenterRight
                => workingArea.Top + (workingArea.Height - Height) / 2,

            Models.WindowPosition.BottomLeft or
            Models.WindowPosition.BottomCenter or
            Models.WindowPosition.BottomRight
                => workingArea.Bottom - Height - marginY,

            _ => workingArea.Bottom - Height - marginY
        };

        Location = new Point(x, y);
    }

    private void ShowMessage(string message, MessageStatus status)
    {
        MessageService.Show(_settings, message, status, this, title => Text = title);
    }

    private void SaveAs()
    {
        using SaveFileDialog dialog = new()
        {
            DefaultExt = "txt",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            RestoreDirectory = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, textBox.Text);
            ShowMessage("File saved", MessageStatus.Success);
        }
        catch (Exception ex)
        {
            ShowMessage($"Failed to save file: {ex.Message}", MessageStatus.Error);
        }
    }

    private void TextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyData == (Keys.Control | Keys.Shift | Keys.S))
        {
            e.SuppressKeyPress = true;
            SaveAs();
        }
        else if (e.KeyData == (Keys.Control | Keys.S))
        {
            e.SuppressKeyPress = true;
            SaveDefaultText(showSuccess: true);
        }
        else if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;

            try
            {
                Clipboard.SetText(textBox.Text);
                ShowMessage("Copied to clipboard", MessageStatus.Success);
            }
            catch
            {
                ShowMessage("Copy failed", MessageStatus.Error);
            }
        }
        else if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            Close();
        }
    }
}
