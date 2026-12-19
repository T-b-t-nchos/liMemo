namespace liMemo.Controls;

public class CustomTextBox : TextBox
{
    private const int WM_PASTE = 0x0302;

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_PASTE)
        {
            if (Clipboard.ContainsText())
            {
                string text = Clipboard.GetText();

                text = text
                    .Replace("\r\n", " ")
                    .Replace("\r", " ")
                    .Replace("\n", " ");

                SelectedText = text;
            }

            return;
        }

        base.WndProc(ref m);
    }
}