using liMemo.Native;

namespace liMemo.Forms;

public partial class MainForm : Form
{
    const string DefaultTitle = "liMemo";
    private float DpiScale => DeviceDpi / 96f;

    public MainForm()
    {
        InitializeComponent();

        AutoScaleMode = AutoScaleMode.Dpi;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        ForeColor = AppColors.mainFgColor;
        BackColor = AppColors.mainBgColor;

        textBox.Font = new Font("Yu Gothic UI", 11F);

        UpdateWindowSize();
        UpdateTitleBarColor();
        UpdateWindowPosition();
    }

    // Update the size of the window based on the font size of the text box and the user-defined window size settings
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
            "Ag",
            textBox.Font,
            Size.Empty,
            TextFormatFlags.NoPadding
        ).Height;

        textBox.Location = new Point(
            horizontalPadding,
            verticalPadding
        );

        textBox.Size = new Size(
            ClientSize.Width - horizontalPadding * 2,
            textHeight
        );

        int windowHeight = textHeight + verticalPadding * 2;
        int formHeight = windowHeight + (Height - ClientSize.Height);

        // 縦幅のみ固定
        MinimumSize = new Size(400, formHeight);
        MaximumSize = new Size(8000, formHeight);

        Height = formHeight;
    }

    // Update TitleBar Color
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

    // Set the position of the form to the bottom left corner of the screen
    private void UpdateWindowPosition()
    {
        const int MarginL = 16;
        const int MarginB = 16;

        float dpiScale = DpiScale;

        int marginLeft = (int)Math.Ceiling(MarginL * dpiScale);
        int marginBottom = (int)Math.Ceiling(MarginB * dpiScale);

        Rectangle workingArea = Screen.FromControl(this).WorkingArea;

        Location = new Point(
            workingArea.Left + marginLeft,
            workingArea.Bottom - Height - marginBottom
        );
    }

    private void SetTitle(string message, StatusText status)
    {
        string nowTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        Text = DefaultTitle + $" - {status}: {message} ({nowTime})";
    }

    private void textBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;

            try
            {
                Clipboard.SetText(textBox.Text);
                SetTitle("Copied to clipboard", StatusText.Success);
            }
            catch
            {
                SetTitle("Copy failed", StatusText.Error);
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