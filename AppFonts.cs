using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace KeepAwake;

internal static class AppFonts
{
    public const string Nunito = "Nunito";
    public const string NunitoSemiBold = "Nunito SemiBold";
    public const string NunitoExtraBold = "Nunito ExtraBold";
    public const string NunitoBlack = "Nunito Black";

    // Rounded, friendly Chinese face (ZCOOL KuaiLe) — falls back to YaHei if missing.
    public const string Chinese = "ZCOOL KuaiLe";
    public const string ChineseFallback = "Microsoft YaHei UI";

    private static PrivateFontCollection? _collection;

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern int AddFontResourceEx(string lpszFilename, uint fl, IntPtr pdv);

    private const uint FR_PRIVATE = 0x10;

    public static void Initialize()
    {
        if (_collection is not null)
        {
            return;
        }

        _collection = new PrivateFontCollection();
        RegisterFont("Nunito.ttf");
        RegisterFont("ZCOOLKuaiLe.ttf");
    }

    private static void RegisterFont(string endsWith)
    {
        var data = LoadResource(endsWith);
        if (data is null)
        {
            return;
        }

        // Write to a private temp file and register via AddFontResourceEx (FR_PRIVATE).
        // On-screen GDI/TextRenderer resolves embedded families by name only this way;
        // AddFontMemResourceEx renders in print/memory DCs but NOT live on-screen controls.
        try
        {
            var path = Path.Combine(Path.GetTempPath(), "KeepAwake_" + endsWith);
            File.WriteAllBytes(path, data);
            AddFontResourceEx(path, FR_PRIVATE, IntPtr.Zero);
        }
        catch
        {
            // ignore — falls back to system fonts
        }

        // Register with GDI+ for Graphics.DrawString paths.
        var buffer = Marshal.AllocCoTaskMem(data.Length);
        try
        {
            Marshal.Copy(data, 0, buffer, data.Length);
            _collection!.AddMemoryFont(buffer, data.Length);
        }
        finally
        {
            Marshal.FreeCoTaskMem(buffer);
        }
    }

    public static Font Create(string family, float size, FontStyle style = FontStyle.Regular)
    {
        var fam = FindFamily(family);
        if (fam is not null)
        {
            try
            {
                return new Font(fam, size, fam.IsStyleAvailable(style) ? style : FontStyle.Regular);
            }
            catch
            {
                // fall through to system fallback
            }
        }

        try
        {
            return new Font(ChineseFallback, size, style);
        }
        catch
        {
            return new Font(FontFamily.GenericSansSerif, size, style);
        }
    }

    private static FontFamily? FindFamily(string name)
    {
        if (_collection is null)
        {
            return null;
        }

        foreach (var family in _collection.Families)
        {
            if (string.Equals(family.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return family;
            }
        }

        return null;
    }

    private static byte[]? LoadResource(string endsWith)
    {
        var assembly = typeof(AppFonts).Assembly;
        var name = Array.Find(
            assembly.GetManifestResourceNames(),
            n => n.EndsWith(endsWith, StringComparison.OrdinalIgnoreCase));
        if (name is null)
        {
            return null;
        }

        using var stream = assembly.GetManifestResourceStream(name);
        if (stream is null)
        {
            return null;
        }

        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
