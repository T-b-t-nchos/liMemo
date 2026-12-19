using liMemo.Models;

namespace liMemo.Forms;

public partial class SettingsForm : Form
{
    private readonly AppSettings _settings;

    internal SettingsForm(AppSettings settings)
    {
        InitializeComponent();

        _settings = settings;
    }
}