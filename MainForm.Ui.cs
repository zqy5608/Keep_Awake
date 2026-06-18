namespace KeepAwake;

internal sealed partial class MainForm
{
    private static Card SectionCard(string title, Control content)
    {
        content.Dock = DockStyle.Top;
        content.Margin = Padding.Empty;

        var card = new Card
        {
            Title = title,
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(20, 56, 20, 20),
            Margin = new Padding(0, 0, 0, 12),
        };
        card.Controls.Add(content);
        return card;
    }

    private static FlatButton MakeButton(string text, FlatButtonVariant variant, EventHandler onClick)
    {
        var button = new FlatButton { Text = text, Variant = variant, AutoSize = true };
        button.Click += onClick;
        return button;
    }
}
