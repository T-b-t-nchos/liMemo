using liMemo.Models;
using liMemo.Native;

namespace liMemo.Forms;

public partial class MainForm : Form
{
    const string DefaultTitle = "liMemo";

    private readonly AppSettings _settings;

    private float DpiScale => DeviceDpi / 96f;

    internal MainForm(AppSettings settings)
    {
        InitializeComponent();

        _settings = settings;

        AutoScaleMode = AutoScaleMode.Dpi;

        if (_settings.HideTitleBar)
        {
            ControlBox = !_settings.HideTitleBar;
            Text = string.Empty;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        ForeColor = ColorTranslator.FromHtml(_settings.ForegroundColor);
        BackColor = ColorTranslator.FromHtml(_settings.BackgroundColor);

        textBox.ForeColor = ForeColor;
        textBox.BackColor = BackColor;
        textBox.Font = new Font(
            _settings.FontFamily,
            _settings.FontSize
        );

        UpdateTitleBarColor();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        UpdateWindowSize();
        UpdateWindowPosition();
    }

    // Update the window size based on the text box font size
    private void UpdateWindowSize()
    {
        const float VerticalPaddingRatio = 0.4f;

        float fontSize = textBox.Font.Size;
        float dpiScale = DpiScale;

        int horizontalPadding = (int)Math.Ceiling(11 * dpiScale);

        int verticalPadding = (int)Math.Ceiling(
            fontSize * VerticalPaddingRatio * dpiScale
        );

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

        // Lock the window height while allowing horizontal resizing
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

        NativeMethods.DwmSetWindowAttribute(
            Handle,
            NativeMethods.DWMWA_CAPTION_COLOR,
            ref color,
            sizeof(uint)
        );
    }

    // Position the form at the bottom-left corner of the screen
    private void UpdateWindowPosition()
    {
        int MarginX = _settings.MarginX;
        int MarginY = _settings.MarginY;

        float dpiScale = DpiScale;

        int marginLeft = (int)Math.Ceiling(MarginX * dpiScale);
        int marginBottom = (int)Math.Ceiling(MarginY * dpiScale);

        Rectangle workingArea = Screen.FromControl(this).WorkingArea;

        Location = new Point(
            workingArea.Left + marginLeft,
            workingArea.Bottom - Height - marginBottom
        );
    }

    private void ShowMessage(string message, StatusText status)
    {
        if (!_settings.HideTitleBar)
        {
            string nowTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Text = DefaultTitle + $" - {status}: {message} ({nowTime})";
        }
    }

    private void textBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;

            try
            {
                Clipboard.SetText(textBox.Text);
                ShowMessage("Copied to clipboard", StatusText.Success);
            }
            catch
            {
                ShowMessage("Copy failed", StatusText.Error);
            }
        }
        else if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            Close();
        }
    }

    enum StatusText
    {
        Success, Error, Warn, Info
    }
}