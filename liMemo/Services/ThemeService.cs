using liMemo.Models;
using liMemo.Native;

namespace liMemo.Services;

internal static class ThemeService
{
    private static readonly Color LightBackColor = Color.FromArgb(255, 255, 255);
    private static readonly Color LightForeColor = Color.FromArgb(32, 32, 32);
    private static readonly Color LightControlColor = Color.FromArgb(245, 245, 245);
    private static readonly Color LightBorderColor = Color.FromArgb(210, 210, 210);

    private static readonly Color DarkBackColor = Color.FromArgb(32, 32, 32);
    private static readonly Color DarkForeColor = Color.FromArgb(240, 240, 240);
    private static readonly Color DarkControlColor = Color.FromArgb(48, 48, 48);
    private static readonly Color DarkBorderColor = Color.FromArgb(80, 80, 80);

    public static void SetApplicationTheme(UiTheme theme)
    {
        NativeMethods.SetPreferredAppMode(theme == UiTheme.Dark);
    }

    public static void Apply(Form form, UiTheme theme)
    {
        ArgumentNullException.ThrowIfNull(form);

        SetApplicationTheme(theme);

        Color backColor = theme == UiTheme.Dark ? DarkBackColor : LightBackColor;

        Color foreColor = theme == UiTheme.Dark ? DarkForeColor : LightForeColor;

        Color controlColor = theme == UiTheme.Dark ? DarkControlColor : LightControlColor;

        Color borderColor = theme == UiTheme.Dark ? DarkBorderColor : LightBorderColor;

        form.BackColor = backColor;
        form.ForeColor = foreColor;

        ApplyWindowTheme(form, theme);

        ApplyControls(form.Controls, theme, backColor, foreColor, controlColor, borderColor);
    }

    private static void ApplyWindowTheme(Form form, UiTheme theme)
    {
        IntPtr hwnd = form.Handle;

        uint darkMode = theme == UiTheme.Dark ? 1u : 0u;

        NativeMethods.DwmSetWindowAttribute(
            hwnd,
            NativeMethods.DWMWA_USE_IMMERSIVE_DARK_MODE,
            ref darkMode,
            sizeof(uint)
        );

        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22621))
        {
            uint backdropType = NativeMethods.DWMSBT_MAINWINDOW;

            NativeMethods.DwmSetWindowAttribute(
                hwnd,
                NativeMethods.DWMWA_SYSTEMBACKDROP_TYPE,
                ref backdropType,
                sizeof(uint)
            );
        }
    }

    private static void ApplyControls(Control.ControlCollection controls, UiTheme theme, Color backColor, Color foreColor, Color controlColor, Color borderColor)
    {
        foreach (Control control in controls)
        {
            control.ForeColor = foreColor;

            if (control is ScrollableControl { AutoScroll: true })
            {
                NativeMethods.SetWindowTheme(control.Handle, theme == UiTheme.Dark ? "DarkMode_Explorer" : "Explorer", null);
            }

            switch (control)
            {
                case TableLayoutPanel:
                case FlowLayoutPanel:
                case Panel:
                case GroupBox:
                    control.BackColor = backColor;
                    break;

                case ComboBox comboBox:
                    ApplyComboBoxTheme(comboBox, controlColor, foreColor);
                    break;

                case TextBox:
                case RichTextBox:
                case NumericUpDown:
                    control.BackColor = controlColor;
                    break;

                case Button button:
                    if (button.Name != "backgroundColorButton"
                        && button.Name != "foregroundColorButton")
                    {
                        button.BackColor = controlColor;
                    }

                    button.ForeColor = foreColor;
                    break;

                default:
                    control.BackColor = backColor;
                    break;
            }

            if (control.HasChildren)
            {
                ApplyControls(
                    control.Controls,
                    theme,
                    backColor,
                    foreColor,
                    controlColor,
                    borderColor
                );
            }
        }
    }

    private static void ApplyComboBoxTheme(ComboBox comboBox, Color backColor, Color foreColor)
    {
        comboBox.BackColor = backColor;
        comboBox.ForeColor = foreColor;

        comboBox.DrawMode = DrawMode.OwnerDrawFixed;

        comboBox.DrawItem -= OnComboBoxDrawItem;
        comboBox.DrawItem += OnComboBoxDrawItem;
    }

    private static void OnComboBoxDrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox comboBox || e.Index < 0)
        {
            return;
        }

        bool selected = (e.State & DrawItemState.Selected) != 0;

        Color backColor = selected
            ? SystemColors.Highlight
            : comboBox.BackColor;

        Color foreColor = selected
            ? SystemColors.HighlightText
            : comboBox.ForeColor;

        using SolidBrush backgroundBrush = new(backColor);

        e.Graphics.FillRectangle(backgroundBrush, e.Bounds);

        string? text = comboBox.GetItemText(comboBox.Items[e.Index]);

        TextRenderer.DrawText(
            e.Graphics,
            text,
            comboBox.Font,
            e.Bounds,
            foreColor,
            TextFormatFlags.Left
                | TextFormatFlags.VerticalCenter
                | TextFormatFlags.EndEllipsis
                | TextFormatFlags.NoPadding
        );
    }
}
