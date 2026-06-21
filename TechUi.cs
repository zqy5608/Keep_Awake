using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;

namespace KeepAwake;

internal static class TechUi
{
    public static GraphicsPath RoundedRect(RectangleF r, float radius)
    {
        var path = new GraphicsPath();
        if (r.Width <= 0f || r.Height <= 0f)
        {
            return path;
        }

        if (radius <= 0f)
        {
            path.AddRectangle(r);
            return path;
        }

        var d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
        if (d <= 0f)
        {
            path.AddRectangle(r);
            return path;
        }

        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // Swallowtail ribbon banner (V-notched ends), Animal-Crossing style.
    public static GraphicsPath RibbonPath(RectangleF r, float notch)
    {
        var path = new GraphicsPath();
        var midY = (r.Top + r.Bottom) / 2f;
        path.AddLines(new[]
        {
            new PointF(r.Left, r.Top),
            new PointF(r.Right, r.Top),
            new PointF(r.Right - notch, midY),
            new PointF(r.Right, r.Bottom),
            new PointF(r.Left, r.Bottom),
            new PointF(r.Left + notch, midY),
        });
        path.CloseFigure();
        return path;
    }

    public static Color Mix(Color c, float amount)
    {
        if (amount >= 0f)
        {
            return Color.FromArgb(c.A,
                (int)(c.R + (255 - c.R) * amount),
                (int)(c.G + (255 - c.G) * amount),
                (int)(c.B + (255 - c.B) * amount));
        }

        var k = 1f + amount;
        return Color.FromArgb(c.A, (int)(c.R * k), (int)(c.G * k), (int)(c.B * k));
    }

    public static void DrawCheck(Graphics g, RectangleF box, Color color)
    {
        using var pen = new Pen(color, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        var x = box.X;
        var y = box.Y;
        var w = box.Width;
        var h = box.Height;
        g.DrawLines(pen, new[]
        {
            new PointF(x + w * 0.22f, y + h * 0.52f),
            new PointF(x + w * 0.42f, y + h * 0.72f),
            new PointF(x + w * 0.78f, y + h * 0.30f),
        });
    }
}

