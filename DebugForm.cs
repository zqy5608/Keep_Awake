namespace KeepAwake;

internal sealed class DebugForm : Form
{
    private readonly Func<string> _snapshotProvider;
    private readonly TextBox _textBox = new();

    public DebugForm(Func<string> snapshotProvider)
    {
        _snapshotProvider = snapshotProvider;
        Text = "Keep Awake Debug";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(720, 520);
        Font = new Font("Segoe UI", 9.25F);
        Icon = AppIcon.Create();
        Padding = new Padding(14);

        var refreshButton = new FlatButton
        {
            Text = LanguageService.Text("刷新", "Refresh"),
            Dock = DockStyle.Top,
            Height = 36,
            Margin = new Padding(0, 0, 0, 12)
        };
        refreshButton.Click += (_, _) => RefreshSnapshot();

        var spacer = new Panel { Dock = DockStyle.Top, Height = 12 };

        _textBox.Multiline = true;
        _textBox.ReadOnly = true;
        _textBox.BorderStyle = BorderStyle.FixedSingle;
        _textBox.ScrollBars = ScrollBars.Vertical;
        _textBox.Dock = DockStyle.Fill;
        _textBox.Font = new Font("Consolas", 9.5F);

        Controls.Add(_textBox);
        Controls.Add(spacer);
        Controls.Add(refreshButton);
        RefreshSnapshot();

        ThemeService.ApplyCurrent(this);
    }

    private void RefreshSnapshot()
    {
        _textBox.Text = _snapshotProvider();
    }
}
