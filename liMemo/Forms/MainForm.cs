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

        UpdateWindowPosition();
        UpdateTitleBarColor();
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

    // Position the form based on the configured start position
    private void UpdateWindowPosition()
    {
        float dpiScale = DpiScale;

        int marginX = (int)Math.Ceiling(_settings.MarginX * dpiScale);
        int marginY = (int)Math.Ceiling(_settings.MarginY * dpiScale);

        Rectangle workingArea = Screen.FromControl(this).WorkingArea;

        int x = _settings.StartPosition switch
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

        int y = _settings.StartPosition switch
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