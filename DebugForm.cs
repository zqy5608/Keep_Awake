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

        var refreshButton = new Button
        {
            Text = LanguageService.Text("刷新", "Refresh"),
            Dock = DockStyle.Top,
            Height = 34
        };
        refreshButton.Click += (_, _) => RefreshSnapshot();

        _textBox.Multiline = true;
        _textBox.ReadOnly = true;
        _textBox.ScrollBars = ScrollBars.Vertical;
        _textBox.Dock = DockStyle.Fill;
        _textBox.Font = new Font("Consolas", 9F);

        Controls.Add(_textBox);
        Controls.Add(refreshButton);
        RefreshSnapshot();
    }

    private void RefreshSnapshot()
    {
        _textBox.Text = _snapshotProvider();
    }
}
