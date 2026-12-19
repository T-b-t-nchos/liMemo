namespace liMemo.Models;

[Flags]
internal enum MessageDisplayMode
{
    None = 0,
    Dialog = 1,
    WindowsNotification = 2,
    TitleBar = 4
}
