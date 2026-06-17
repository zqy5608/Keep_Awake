using System.Text.Json;
using System.Text.Json.Serialization;

namespace KeepAwake;

internal sealed class AppSettingsStore(string filePath)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    static AppSettingsStore()
    {
        JsonOptions.Converters.Add(new JsonStringEnumConverter());
    }

    public static AppSettingsStore CreateDefault()
    {
        return new AppSettingsStore(Path.Combine(AppDataPath.GetAppDirectory(), "settings.json"));
    }

    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return new AppSettings();
            }

            var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(filePath), JsonOptions)
                ?? new AppSettings();
            settings.Normalize();
            return settings;
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        settings.Normalize();
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(filePath, JsonSerializer.Serialize(settings, JsonOptions));
    }

    public void ExportTo(string destinationPath, AppSettings settings)
    {
        settings.Normalize();
        File.WriteAllText(destinationPath, JsonSerializer.Serialize(settings, JsonOptions));
    }

    public AppSettings ImportFrom(string sourcePath)
    {
        var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(sourcePath), JsonOptions)
            ?? new AppSettings();
        settings.Normalize();
        Save(settings);
        return settings;
    }
}
