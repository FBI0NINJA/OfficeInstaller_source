using System.IO;
using System.Text.Json;

namespace OfficeInstaller;

public class VersionItem { public string name { get; set; } = ""; public string url { get; set; } = ""; }

/// <summary>All editable content lives in Config/appsettings.json (read at start-up).</summary>
public class AppConfig
{
    public string photoPath { get; set; } = "Assets/profile.png";
    public string defaultLanguage { get; set; } = "en";
    public Dictionary<string, string> colors { get; set; } = new();
    public Dictionary<string, string> urls { get; set; } = new();
    public List<VersionItem> versions { get; set; } = new();
    public List<string> languages { get; set; } = new();
    public Dictionary<string, Dictionary<string, string>> strings { get; set; } = new();

    public static AppConfig Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Config", "appsettings.json");
        var opt = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
        return JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(path), opt) ?? new AppConfig();
    }

    public string T(string lang, string key)
    {
        if (strings.TryGetValue(lang, out var d) && d.TryGetValue(key, out var v)) return v;
        if (strings.TryGetValue("en", out var e) && e.TryGetValue(key, out var v2)) return v2;
        return key;
    }
}
