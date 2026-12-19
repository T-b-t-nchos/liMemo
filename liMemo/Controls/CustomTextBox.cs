using liMemo.Models;
using System.ComponentModel;

namespace liMemo.Controls;

public class CustomTextBox : TextBox
{
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal MultilinePasteMode PasteMode { get; set; } = MultilinePasteMode.ReplaceLineBreaksWithSpaces;


    private const int WM_PASTE = 0x0302;

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_PASTE)
        {
            if (Clipboard.ContainsText())
            {
                string text = Clipboard.GetText();

                text = PasteMode switch
                {
                    MultilinePasteMode.ReplaceLineBreaksWithSpaces
                        => text
                            .Replace("\r\n", " ")
                            .Replace("\r", " ")
                            .Replace("\n", " "),

                    MultilinePasteMode.FirstLineOnly
                        => text.Split(
                            new[] { "\r\n", "\r", "\n" },
                            StringSplitOptions.None
                        )[0],

                    MultilinePasteMode.RemoveLineBreaks
                        => text
                            .Replace("\r\n", "")
                            .Replace("\r", "")
                            .Replace("\n", ""),

                    _ => text
                };

                SelectedText = text;
            }

            return;
        }

        base.WndProc(ref m);
    }
}
