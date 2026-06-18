using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;

namespace KeepAwake;

internal sealed class FlatNumericUpDown : NumericUpDown, IThemedControl
{
    private const int ControlHeight = 36;
    private const int MinimumControlWidth = 66;
    private const float NumericFontSize = 12F;
    private ThemePalette _palette = ThemePalette.Light;
    private Control? _buttons;
    private TextBox? _edit;
    private ArrowsWindow? _arrows;
    private bool _centeringEdit;

    public FlatNumericUpDown()
    {
        BorderStyle = BorderStyle.None;
        Font = AppFonts.Create(AppFonts.Nunito, NumericFontSize);
        AutoSize = false;
        MinimumSize = new Size(MinimumControlWidth, ControlHeight);
        Height = ControlHeight;
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        if (Width > 0 && Height > 0)
        {
            UpdateRegion();
        }

        CenterEditVertically();
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        CenterEditVertically();
    }

    // The internal UpDownEdit is single-line, so it auto-sizes to font height and UpDownBase
    // pins it to the top of the (taller) control, leaving the value top-aligned. Re-center the
    // whole edit vertically after every layout so the value sits in the middle of the box.
    private void CenterEditVertically()
    {
        if (_edit is null || _centeringEdit)
        {
            return;
        }

        var desired = _edit.PreferredHeight;
        var top = Math.Max(0, (ClientSize.Height - desired) / 2);
        if (_edit.Height == desired && _edit.Top == top)
        {
            return;
        }

        _centeringEdit = true;
        try
        {
            _edit.SetBounds(_edit.Left, top, _edit.Width, desired, BoundsSpecified.Y | BoundsSpecified.Height);
        }
        finally
        {
            _centeringEdit = false;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Font = AppFonts.Create(AppFonts.Nunito, NumericFontSize);
        Width = Math.Max(Width, MinimumControlWidth);
        Height = ControlHeight;
        foreach (Control child in Controls)
        {
            if (child is TextBox edit)
            {
                _edit = edit;
                edit.Font = AppFonts.Create(AppFonts.Nunito, NumericFontSize);
            }
            else if (_buttons is null)
            {
                _buttons = child;
            }
        }

        if (_buttons is not null && _arrows is null)
        {
            _arrows = new ArrowsWindow(this);
            _arrows.AssignHandle(_buttons.Handle);
        }

        CenterEditVertically();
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
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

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
        foreach (Control child in Controls)
        {
            child.BackColor = palette.SurfaceAlt;
            child.ForeColor = palette.TextPrimary;
        }

        _buttons?.Invalidate();
        Invalidate();
    }

    private sealed class ArrowsWindow : NativeWindow
    {
        private readonly FlatNumericUpDown _owner;

        public ArrowsWindow(FlatNumericUpDown owner) => _owner = owner;

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != 0x000F || _owner._buttons is null) // WM_PAINT
            {
                return;
            }

            using var g = Graphics.FromHwnd(_owner._buttons.Handle);
            var p = _owner._palette;
            var size = _owner._buttons.ClientSize;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var bg = new SolidBrush(p.SurfaceAlt))
            {
                g.FillRectangle(bg, 0, 0, size.Width, size.Height);
            }

            using (var sep = new Pen(p.Border, 1f))
            {
                g.DrawLine(sep, 0, 1, 0, size.Height - 2);
            }

            using var pen = new Pen(p.Accent, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            var cx = size.Width / 2f;
            var upY = size.Height * 0.34f;
            var dnY = size.Height * 0.66f;
            g.DrawLines(pen, new[] { new PointF(cx - 3f, upY + 1.5f), new PointF(cx, upY - 1.5f), new PointF(cx + 3f, upY + 1.5f) });
            g.DrawLines(pen, new[] { new PointF(cx - 3f, dnY - 1.5f), new PointF(cx, dnY + 1.5f), new PointF(cx + 3f, dnY - 1.5f) });
        }
    }
}
