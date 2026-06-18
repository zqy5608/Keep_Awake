using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;

namespace KeepAwake;

internal enum FlatButtonVariant
{
    Primary,
    Secondary,
    Ghost,
}

internal sealed class FlatButton : Button, IThemedControl
{
    private ThemePalette _palette = ThemePalette.Light;
    private Color _container = ThemePalette.Light.Background;
    private bool _hover;
    private bool _pressed;

    public FlatButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
        UseVisualStyleBackColor = false;
        Cursor = Cursors.Hand;
        Padding = new Padding(18, 5, 18, 5);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public FlatButtonVariant Variant { get; set; } = FlatButtonVariant.Secondary;

    private int Depth => Variant == FlatButtonVariant.Ghost ? 0 : Variant == FlatButtonVariant.Primary ? 5 : 4;

    public void ApplyTheme(ThemePalette palette, Color containerColor)
    {
        _palette = palette;
        _container = containerColor;
        Invalidate();
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var t = TextRenderer.MeasureText(string.IsNullOrEmpty(Text) ? " " : Text, Font);
        return new Size(t.Width + Padding.Horizontal + 14, t.Height + Padding.Vertical + Depth + 8);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        _pressed = true;
        Invalidate();
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        var p = _palette;
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(_container);

        var depth = Depth;
        var pressed = _pressed && Enabled && depth > 0;
        var bodyH = Height - depth;
        var radius = bodyH / 2f;

        Color fill, shadow, text;
        Color? border = null;
        switch (Variant)
        {
            case FlatButtonVariant.Primary:
                fill = _hover && Enabled ? TechUi.Mix(p.Accent, 0.08f) : p.Accent;
                shadow = p.AccentBorder;
                text = p.AccentText;
                break;
            case FlatButtonVariant.Ghost:
                fill = _hover && Enabled ? p.Surface : _container;
                shadow = _container;
                text = p.TextSecondary;
                break;
            default:
                fill = _hover && Enabled ? TechUi.Mix(p.SurfaceAlt, p.IsDark ? 0.05f : -0.02f) : p.SurfaceAlt;
                shadow = p.Shadow3D;
                text = p.TextSecondary;
                border = p.BorderStrong;
                break;
        }

        if (!Enabled)
        {
            fill = p.Surface;
            shadow = p.Border;
            text = p.TextTertiary;
            border = p.Border;
        }

        if (depth > 0)
        {
            var shadowRect = new RectangleF(0.5f, depth + 0.5f, Width - 1f, bodyH - 1f);
            using var sp = TechUi.RoundedRect(shadowRect, radius);
            using var sb = new SolidBrush(shadow);
            g.FillPath(sb, sp);
        }

        var bodyTop = pressed ? depth : 0;
        var bodyRect = new RectangleF(0.5f, bodyTop + 0.5f, Width - 1f, bodyH - 1f);
        using (var bp = TechUi.RoundedRect(bodyRect, radius))
        {
            using var bb = new SolidBrush(fill);
            g.FillPath(bb, bp);
            if (border is { } bc)
            {
                using var pen = new Pen(bc, 2f);
                g.DrawPath(pen, bp);
            }
        }

        var textRect = Rectangle.Round(bodyRect);
        TextRenderer.DrawText(g, Text, Font, textRect, text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

internal sealed class ChipRadio : RadioButton, IThemedControl
{
    private ThemePalette _palette = ThemePalette.Light;
    private Color _container = ThemePalette.Light.Background;
    private bool _hover;

    public ChipRadio()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        AutoSize = true;
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
    }

    public void ApplyTheme(ThemePalette palette, Color containerColor)
    {
        _palette = palette;
        _container = containerColor;
        Invalidate();
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var t = TextRenderer.MeasureText(Text, Font);
        return new Size(t.Width + 40, Math.Max(34, t.Height + 12));
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnCheckedChanged(EventArgs e)
    {
        base.OnCheckedChanged(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        var p = _palette;
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(_container);

        var rect = new RectangleF(1f, 1f, Width - 2f, Height - 2f);
        using var path = TechUi.RoundedRect(rect, (Height - 2f) / 2f);

        Color fill, textColor, border;
        if (Checked)
        {
            fill = p.Accent;
            border = p.AccentBorder;
            textColor = p.AccentText;
        }
        else
        {
            fill = _hover ? TechUi.Mix(p.SurfaceAlt, p.IsDark ? 0.05f : -0.02f) : p.SurfaceAlt;
            border = p.BorderStrong;
            textColor = p.TextSecondary;
        }

        using (var b = new SolidBrush(fill))
        {
            g.FillPath(b, path);
        }

        using (var pen = new Pen(border, 2f))
        {
            g.DrawPath(pen, path);
        }

        TextRenderer.DrawText(g, Text, Font, Rectangle.Round(rect), textColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

