using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;

namespace KeepAwake;

internal sealed class Card : Panel, IThemedControl
{
    private ThemePalette _palette = ThemePalette.Light;
    private Color _container = ThemePalette.Light.Background;

    public Card()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 20;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Title { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color FillColor => _palette.Surface;

    public void ApplyTheme(ThemePalette palette, Color containerColor)
    {
        _palette = palette;
        _container = containerColor;
        ForeColor = palette.TextPrimary;
        Invalidate();
    }

    protected override void OnClientSizeChanged(EventArgs e)
    {
        base.OnClientSizeChanged(e);
        var avail = ClientSize.Width - Padding.Horizontal;
        if (avail <= 0)
        {
            return;
        }

        foreach (Control child in Controls)
        {
            if (child.MaximumSize.Width != avail)
            {
                child.MaximumSize = new Size(avail, 0);
            }
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(_container);

        var rect = new RectangleF(1f, 1f, Width - 2f, Height - 2f);
        using (var path = TechUi.RoundedRect(rect, CornerRadius))
        {
            using var fill = new SolidBrush(_palette.Surface);
            g.FillPath(fill, path);
            using var pen = new Pen(_palette.Border, 2f);
            g.DrawPath(pen, path);
        }

        if (!string.IsNullOrEmpty(Title))
        {
            using var font = new Font(Font.FontFamily, 11.5f);
            var textSize = TextRenderer.MeasureText(Title, font);
            const int notch = 9;
            var banner = new RectangleF(16f, 13f, textSize.Width + 26f + notch, 30f);
            using (var ribbon = TechUi.RibbonPath(banner, notch))
            {
                using var rf = new SolidBrush(_palette.Accent);
                g.FillPath(rf, ribbon);
            }

            var textRect = new Rectangle((int)banner.X + notch, (int)banner.Y, (int)(banner.Width - notch), (int)banner.Height);
            TextRenderer.DrawText(g, Title, font, textRect, _palette.AccentText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}

internal sealed class StatusDot : Control, IThemedControl
{
    private ThemePalette _palette = ThemePalette.Light;
    private Color _status = ThemePalette.Light.StatusIdle;
    private Color _container = ThemePalette.Light.Surface;

    public StatusDot()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.UserPaint, true);
        Size = new Size(18, 18);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color StatusColor
    {
        get => _status;
        set
        {
            if (_status == value)
            {
                return;
            }

            _status = value;
            Invalidate();
        }
    }

    public void ApplyTheme(ThemePalette palette, Color containerColor)
    {
        _palette = palette;
        _container = containerColor;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(_container);

        var r = new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f);
        using (var core = new SolidBrush(_status))
        {
            g.FillEllipse(core, r);
        }

        using var ring = new Pen(TechUi.Mix(_status, -0.28f), 2f);
        g.DrawEllipse(ring, r);
    }
}

