using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;

namespace KeepAwake;

internal sealed class ChipToggle : CheckBox, IThemedControl
{
    private const int Box = 23;
    private const int Gap = 10;
    private ThemePalette _palette = ThemePalette.Light;
    private Color _container = ThemePalette.Light.Background;
    private bool _hover;

    public ChipToggle()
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
        var proposedWidth = proposedSize.Width > Box + Gap + 40 && proposedSize.Width < 10000
            ? proposedSize.Width
            : 0;
        if (proposedWidth > 0)
        {
            var textWidth = Math.Max(40, proposedWidth - Box - Gap - 8);
            var wrapped = TextRenderer.MeasureText(Text, Font, new Size(textWidth, int.MaxValue),
                TextFormatFlags.Left | TextFormatFlags.WordBreak);
            return new Size(proposedWidth, Math.Max(28, wrapped.Height + 8));
        }

        var t = TextRenderer.MeasureText(Text, Font);
        return new Size(Box + Gap + t.Width + 6, Math.Max(28, t.Height + 6));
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

        var boxY = (Height - Box) / 2f;
        var boxRect = new RectangleF(1f, boxY, Box, Box);
        using (var path = TechUi.RoundedRect(boxRect, 7f))
        {
            using var fill = new SolidBrush(Checked ? p.Accent : p.SurfaceAlt);
            g.FillPath(fill, path);
            using var pen = new Pen(Checked ? p.AccentBorder : (_hover ? p.BorderStrong : p.BorderStrong), 2f);
            g.DrawPath(pen, path);
        }

        if (Checked)
        {
            TechUi.DrawCheck(g, boxRect, p.AccentText);
        }

        var textRect = new Rectangle(Box + Gap, 0, Width - Box - Gap, Height);
        TextRenderer.DrawText(g, Text, Font, textRect, Checked ? p.TextPrimary : p.TextSecondary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
    }
}

internal sealed class FlatListBox : ListBox, IThemedControl
{
    private const float CornerRadius = 8f;
    private ThemePalette _palette = ThemePalette.Light;
    private int _rgnW = -1;
    private int _rgnH = -1;

    public FlatListBox()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        BorderStyle = BorderStyle.None;
        ItemHeight = 22;
    }

    public void ApplyTheme(ThemePalette palette, Color containerColor)
    {
        _palette = palette;
        BackColor = palette.SurfaceAlt;
        ForeColor = palette.TextPrimary;
        UpdateRegion();
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateRegion();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateRegion();
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0)
        {
            return;
        }

        var selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        using (var b = new SolidBrush(selected ? _palette.Accent : _palette.SurfaceAlt))
        {
            e.Graphics.FillRectangle(b, e.Bounds);
        }

        var bounds = e.Bounds;
        bounds.X += 8;
        bounds.Width -= 12;
        TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, bounds,
            selected ? _palette.AccentText : _palette.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == 0x000F || m.Msg == 0x0085) // WM_PAINT, WM_NCPAINT
        {
            UpdateRegion();
            using var g = Graphics.FromHwnd(Handle);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using var path = TechUi.RoundedRect(r, CornerRadius);
            using var pen = new Pen(_palette.BorderStrong, 1.5f);
            g.DrawPath(pen, path);
        }
    }

    private void UpdateRegion()
    {
        if (Width <= 0 || Height <= 0 || (_rgnW == Width && _rgnH == Height))
        {
            return;
        }

        _rgnW = Width;
        _rgnH = Height;
        using var path = TechUi.RoundedRect(new RectangleF(0, 0, Width, Height), CornerRadius);
        var old = Region;
        Region = new Region(path);
        old?.Dispose();
    }
}

internal sealed class FlatDateTimePicker : DateTimePicker, IThemedControl
{
    private ThemePalette _palette = ThemePalette.Light;
    private IntPtr _upDown = IntPtr.Zero;
    private UpDownArrows? _arrows;
    private int _rgnW = -1;
    private int _rgnH = -1;

    public void ApplyTheme(ThemePalette palette, Color containerColor)
    {
        _palette = palette;
        CalendarMonthBackground = palette.Surface;
        CalendarForeColor = palette.TextPrimary;
        CalendarTitleBackColor = palette.SurfaceAlt;
        CalendarTitleForeColor = palette.TextPrimary;
        if (_upDown != IntPtr.Zero)
        {
            InvalidateRect(_upDown, IntPtr.Zero, true);
        }

        UpdateRegion();
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateRegion();
        if (_arrows is not null)
        {
            return;
        }

        var found = IntPtr.Zero;
        EnumChildWindows(Handle, (h, l) =>
        {
            var sb = new StringBuilder(64);
            GetClassName(h, sb, sb.Capacity);
            if (sb.ToString().IndexOf("updown", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                found = h;
                return false;
            }

            return true;
        }, IntPtr.Zero);

        if (found != IntPtr.Zero)
        {
            _upDown = found;
            _arrows = new UpDownArrows(this);
            _arrows.AssignHandle(found);
        }
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateRegion();
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == 0x000F || m.Msg == 0x0085) // WM_PAINT, WM_NCPAINT
        {
            UpdateRegion();
            using var g = Graphics.FromHwnd(Handle);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(1f, 1f, Width - 2f, Height - 2f);
            using var path = TechUi.RoundedRect(r, (Height - 2f) / 2f);
            using var pen = new Pen(_palette.BorderStrong, 2f);
            g.DrawPath(pen, path);
        }
    }

    private void UpdateRegion()
    {
        if (Width <= 0 || Height <= 0 || (_rgnW == Width && _rgnH == Height))
        {
            return;
        }

        _rgnW = Width;
        _rgnH = Height;
        using var path = TechUi.RoundedRect(new RectangleF(0, 0, Width, Height), Height / 2f);
        var old = Region;
        Region = new Region(path);
        old?.Dispose();
    }

    private sealed class UpDownArrows : NativeWindow
    {
        private readonly FlatDateTimePicker _owner;

        public UpDownArrows(FlatDateTimePicker owner) => _owner = owner;

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != 0x000F) // WM_PAINT
            {
                return;
            }

            GetClientRect(_owner._upDown, out var rc);
            var w = rc.Right - rc.Left;
            var h = rc.Bottom - rc.Top;
            if (w <= 0 || h <= 0)
            {
                return;
            }

            using var g = Graphics.FromHwnd(_owner._upDown);
            var p = _owner._palette;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var bg = new SolidBrush(p.SurfaceAlt))
            {
                g.FillRectangle(bg, 0, 0, w, h);
            }

            using var pen = new Pen(p.Accent, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            var cx = w / 2f;
            var upY = h * 0.30f;
            var dnY = h * 0.70f;
            g.DrawLines(pen, new[] { new PointF(cx - 3f, upY + 1.5f), new PointF(cx, upY - 1.5f), new PointF(cx + 3f, upY + 1.5f) });
            g.DrawLines(pen, new[] { new PointF(cx - 3f, dnY - 1.5f), new PointF(cx, dnY + 1.5f), new PointF(cx + 3f, dnY - 1.5f) });
        }
    }

    [DllImport("user32.dll")]
    private static extern bool EnumChildWindows(IntPtr hWnd, EnumChildProc lpEnumFunc, IntPtr lParam);

    private delegate bool EnumChildProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll")]
    private static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}

