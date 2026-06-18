using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;

namespace KeepAwake;

internal sealed class FlatTextBox : TextBox, IThemedControl
{
    private const int ControlHeight = 32;
    private const int TextTopPadding = 7;
    private string _placeholderText = string.Empty;
    private ThemePalette _palette = ThemePalette.Light;
    private bool _centerTextPending;

    [DefaultValue("")]
    public new string PlaceholderText
    {
        get => _placeholderText;
        set
        {
            _placeholderText = value ?? string.Empty;
            base.PlaceholderText = string.Empty;
            Invalidate();
        }
    }

    public FlatTextBox()
    {
        BorderStyle = BorderStyle.None;
        AutoSize = false;
        Multiline = true;
        WordWrap = false;
        AcceptsReturn = false;
        ScrollBars = ScrollBars.None;
        Height = ControlHeight;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Height = ControlHeight;
        CenterText();
        QueueCenterText();
        UpdateRegion();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateRegion();
        CenterText();
        QueueCenterText();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        CenterText();
        QueueCenterText();
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        CenterText();
        QueueCenterText();
        Invalidate();
    }

    private void QueueCenterText()
    {
        if (!IsHandleCreated || _centerTextPending)
        {
            return;
        }

        _centerTextPending = true;
        BeginInvoke((MethodInvoker)(() =>
        {
            _centerTextPending = false;
            CenterText();
        }));
    }

    private void CenterText()
    {
        if (!IsHandleCreated)
        {
            return;
        }

        var rc = new RECT
        {
            Left = 12,
            Top = TextTopPadding,
            Right = Math.Max(13, ClientSize.Width - 10),
            Bottom = ClientSize.Height,
        };
        SendMessageRect(Handle, 0xB3, IntPtr.Zero, ref rc); // EM_SETRECT
    }

    private int _rgnW = -1;
    private int _rgnH = -1;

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

    public void ApplyTheme(ThemePalette palette, Color containerColor)
    {
        _palette = palette;
        BackColor = palette.SurfaceAlt;
        ForeColor = palette.TextPrimary;
        CenterText();
        QueueCenterText();
        Invalidate();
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
            DrawPlaceholder(g);
        }
    }

    private void DrawPlaceholder(Graphics g)
    {
        if (Focused || TextLength > 0 || string.IsNullOrEmpty(_placeholderText))
        {
            return;
        }

        var rect = new Rectangle(12, TextTopPadding - 1, Math.Max(1, Width - 22), Math.Max(1, Height - TextTopPadding));
        TextRenderer.DrawText(g, _placeholderText, Font, rect, _palette.TextSecondary,
            TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
    }

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern IntPtr SendMessageRect(IntPtr hWnd, int msg, IntPtr wParam, ref RECT lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}

internal sealed class FlatComboBox : ComboBox, IThemedControl
{
    private ThemePalette _palette = ThemePalette.Light;
    private int _rgnW = -1;
    private int _rgnH = -1;

    public FlatComboBox()
    {
        FlatStyle = FlatStyle.Flat;
        DrawMode = DrawMode.OwnerDrawFixed;
        ItemHeight = 26;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateRegion();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        Invalidate();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateRegion();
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

    public void ApplyTheme(ThemePalette palette, Color containerColor)
    {
        _palette = palette;
        BackColor = palette.SurfaceAlt;
        ForeColor = palette.TextPrimary;
        Invalidate();
    }

    protected override void OnSelectedIndexChanged(EventArgs e)
    {
        base.OnSelectedIndexChanged(e);
        Invalidate();
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0)
        {
            using var empty = new SolidBrush(_palette.SurfaceAlt);
            e.Graphics.FillRectangle(empty, e.Bounds);
            return;
        }

        var selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        using (var b = new SolidBrush(selected ? _palette.Accent : _palette.SurfaceAlt))
        {
            e.Graphics.FillRectangle(b, e.Bounds);
        }

        var bounds = e.Bounds;
        bounds.X += 10;
        bounds.Width -= 14;
        TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, bounds,
            selected ? _palette.AccentText : _palette.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x000F) // WM_PAINT
        {
            var ps = new PAINTSTRUCT();
            var hdc = BeginPaint(Handle, ref ps);
            try
            {
                using var g = Graphics.FromHdc(hdc);
                UpdateRegion();
                PaintClosed(g);
            }
            finally
            {
                EndPaint(Handle, ref ps);
            }

            return;
        }

        if (m.Msg == 0x0318) // WM_PRINTCLIENT
        {
            using (var g = Graphics.FromHdc(m.WParam))
            {
                UpdateRegion();
                PaintClosed(g);
            }

            return;
        }

        base.WndProc(ref m);
    }

    private void PaintClosed(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var w = ClientSize.Width;
        var h = ClientSize.Height;
        const int zone = 24;

        g.Clear(_palette.SurfaceAlt);
        var rect = new RectangleF(1f, 1f, w - 2f, h - 2f);
        using (var path = TechUi.RoundedRect(rect, (h - 2f) / 2f))
        {
            using var bg = new SolidBrush(_palette.SurfaceAlt);
            g.FillPath(bg, path);
            using var pen = new Pen(_palette.BorderStrong, 2f);
            g.DrawPath(pen, path);
        }

        var text = SelectedIndex >= 0 ? GetItemText(SelectedItem) : Text;
        var textRect = new Rectangle(12, 2, w - zone - 12, Math.Max(1, h - 4));
        TextRenderer.DrawText(g, text, Font, textRect, _palette.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        using var chev = new Pen(_palette.Accent, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        var cx = w - zone / 2f - 2f;
        var cy = h / 2f;
        g.DrawLines(chev, new[] { new PointF(cx - 4f, cy - 2.5f), new PointF(cx, cy + 2.5f), new PointF(cx + 4f, cy - 2.5f) });
    }

    [DllImport("user32.dll")]
    private static extern IntPtr BeginPaint(IntPtr hWnd, ref PAINTSTRUCT lpPaint);

    [DllImport("user32.dll")]
    private static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT lpPaint);

    [StructLayout(LayoutKind.Sequential)]
    private struct PAINTSTRUCT
    {
        public IntPtr Hdc;
        public bool FErase;
        public Rectangle RcPaint;
        public bool FRestore;
        public bool FIncUpdate;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] RgbReserved;
    }
}

