using System.Text.Json;

namespace RemontarPT;

public sealed record HotkeyChord(uint Key, uint Modifiers)
{
    public override string ToString() => string.Join(" + ", new[]
    {
        (Modifiers & 2) != 0 ? "Ctrl" : null,
        (Modifiers & 1) != 0 ? "Alt" : null,
        (Modifiers & 4) != 0 ? "Shift" : null,
        ((Keys)Key).ToString()
    }.Where(s => s is not null));
    public bool IsValid => Key is >= 8 and <= 254 && (Modifiers & ~7u) == 0
        && (Keys)Key is not (Keys.ControlKey or Keys.ShiftKey or Keys.Menu or Keys.LWin or Keys.RWin or Keys.Escape);
}
public sealed class Preferences
{
    public HotkeyChord? Hotkey { get; set; }
    public uint? CharacterId { get; set; }
}
internal static class LocalFiles
{
    public static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RemontarPT");
    public static string Logs => Path.Combine(Root, "logs");
    private static string SettingsPath => Path.Combine(Root, "config.json");
    public static Preferences Load()
    {
        if (!File.Exists(SettingsPath)) return new();
        return JsonSerializer.Deserialize<Preferences>(File.ReadAllText(SettingsPath)) ?? new();
    }
    public static void Save(Preferences settings)
    {
        Directory.CreateDirectory(Root);
        var temporary = SettingsPath + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporary, SettingsPath, true);
    }
}

internal interface IPreferencesStore
{
    Preferences Load();
    void Save(Preferences settings);
}
internal sealed class PreferencesStore : IPreferencesStore
{
    public Preferences Load() => LocalFiles.Load();
    public void Save(Preferences settings) => LocalFiles.Save(settings);
}
