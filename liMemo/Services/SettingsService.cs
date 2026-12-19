using liMemo.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace liMemo.Services;

internal sealed class SettingsService
{
    private readonly string _settingsPath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };

    public SettingsService()
    {
        string directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "liMemo"
        );

        _settingsPath = Path.Combine(directory, "settings.json");
    }

    public AppSettings Load()
    {
        if (!File.Exists(_settingsPath))
        {
            return new AppSettings();
        }

        string json = File.ReadAllText(_settingsPath);

        AppSettings settings =
            JsonSerializer.Deserialize<AppSettings>(json, JsonOptions)
            ?? throw new InvalidDataException("The settings file contains invalid data.");

        settings.Validate();

        return settings;
    }

    public void Save(AppSettings settings)
    {
        settings.Validate();

        string directory = Path.GetDirectoryName(_settingsPath)!;

        Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(settings, JsonOptions);

        string temporaryPath = _settingsPath + ".tmp";

        File.WriteAllText(temporaryPath, json);

        File.Move(temporaryPath, _settingsPath, true);
    }

    public static void Export(AppSettings settings, string path)
    {
        settings.Validate();

        string json = JsonSerializer.Serialize(settings, JsonOptions);

        File.WriteAllText(path, json);
    }

    public static AppSettings Import(string path)
    {
        string json = File.ReadAllText(path);

        AppSettings settings =
            JsonSerializer.Deserialize<AppSettings>(json, JsonOptions)
            ?? throw new InvalidDataException("The settings file contains invalid data.");

        settings.Validate();

        return settings;
    }
}
