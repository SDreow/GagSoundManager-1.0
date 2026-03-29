namespace GagSoundManager.Services;

using System.Text;
using System.Text.RegularExpressions;
using GagSoundManager.Models;

/// <inheritdoc cref="ISoundService"/>
internal sealed partial class SoundService(string baseDirectory) : ISoundService
{
    private readonly string _addonDir        = Path.Combine(baseDirectory, "GagCustomSoundpack");
    private readonly string _soundsDir       = Path.Combine(baseDirectory, "GagCustomSoundpack", "Sounds");
    private readonly string _luaFile         = Path.Combine(baseDirectory, "GagCustomSoundpack", "gag_data.lua");
    private readonly string _categoriesFile  = Path.Combine(baseDirectory, "GagCustomSoundpack", "categories.txt");
    private readonly string _defaultLuaFile  = Path.Combine(baseDirectory, "GagDefaultSoundpack", "gag_data.lua");

    /// <inheritdoc/>
    public string DefaultCategory => "Custom";

    // Only "Custom" is offered by default — the user defines their own categories
    private static readonly string[] DefaultCategories = ["Custom"];

    // ── Source-generated regexes ──────────────────────────────────────────────

    // Strips Lua block comments  --[[ ... ]]
    [GeneratedRegex(@"--\[\[.*?\]\]", RegexOptions.Singleline)]
    private static partial Regex LuaBlockCommentRegex();

    // Strips Lua line comments  -- ...
    [GeneratedRegex(@"--[^\r\n]*")]
    private static partial Regex LuaLineCommentRegex();

    // Matches a full gag_data["key"] = { ... }; block (single-line mode)
    [GeneratedRegex(@"gag_data\[""([^""]+)""\]\s*=\s*\{([^}]+)\};", RegexOptions.Singleline)]
    private static partial Regex EntryBlockRegex();

    // Matches a single ["field"] = "value" or ["field"] = dir.."value" line
    [GeneratedRegex(@"\[""(\w+)""\]\s*=\s*(?:dir\.\.)?""([^""]*)""")]
    private static partial Regex FieldRegex();

    // Matches the value inside any ["category"] field
    [GeneratedRegex(@"\[""category""\]\s*=\s*""([^""]*)""")]
    private static partial Regex CategoryValueRegex();

    // ── ISoundService ─────────────────────────────────────────────────────────

    public string AddonDirectory   => _addonDir;
    public bool   IsAddonAvailable => Directory.Exists(_addonDir);

    public bool KeyExists(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var needle = $"gag_data[\"{key}\"]";

        // Check custom soundpack first, then default soundpack
        return (File.Exists(_luaFile)        && File.ReadAllText(_luaFile,        Encoding.UTF8).Contains(needle, StringComparison.Ordinal))
            || (File.Exists(_defaultLuaFile) && File.ReadAllText(_defaultLuaFile, Encoding.UTF8).Contains(needle, StringComparison.Ordinal));
    }

    public void AddSound(SoundEntry entry, string sourceFilePath, bool overwriteFile = false)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceFilePath);

        if (!File.Exists(sourceFilePath))
            throw new FileNotFoundException("Source audio file not found.", sourceFilePath);

        Directory.CreateDirectory(_soundsDir);

        var destPath = Path.Combine(_soundsDir, entry.FileName);
        if (!File.Exists(destPath) || overwriteFile)
            File.Copy(sourceFilePath, destPath, overwrite: overwriteFile);

        AppendLuaEntry(entry);
    }

    public IReadOnlyList<SoundEntry> GetCustomSounds()
    {
        if (!File.Exists(_luaFile))
            return [];

        // Strip all Lua comments before parsing so nothing inside comments is matched
        var raw     = File.ReadAllText(_luaFile, Encoding.UTF8);
        var content = LuaLineCommentRegex().Replace(
                          LuaBlockCommentRegex().Replace(raw, string.Empty),
                          string.Empty);
        var entries = new List<SoundEntry>();

        foreach (Match block in EntryBlockRegex().Matches(content))
        {
            var key  = block.Groups[1].Value;
            var body = block.Groups[2].Value;

            // Parse all key=value pairs in this block
            var fields = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (Match field in FieldRegex().Matches(body))
                fields[field.Groups[1].Value] = field.Groups[2].Value;

            // Skip malformed entries
            if (!fields.ContainsKey("text") || !fields.ContainsKey("file"))
                continue;

            entries.Add(new SoundEntry
            {
                Key      = key,
                Text     = fields.GetValueOrDefault("text", string.Empty),
                FileName = Path.GetFileName(fields["file"]),
                Msg      = fields.GetValueOrDefault("msg"),
                Emote    = fields.GetValueOrDefault("emote"),
                Category = fields.GetValueOrDefault("category", "Custom"),
            });
        }

        return entries;
    }

    public IReadOnlyList<string> GetCategories()
    {
        var categories = new HashSet<string>(DefaultCategories, StringComparer.OrdinalIgnoreCase);

        // Load persisted user-defined categories (may exist before any sound uses them)
        if (File.Exists(_categoriesFile))
        {
            foreach (var line in File.ReadAllLines(_categoriesFile, Encoding.UTF8))
            {
                var trimmed = line.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                    categories.Add(trimmed);
            }
        }

        // Also pick up categories referenced by existing sounds
        if (File.Exists(_luaFile))
        {
            var raw     = File.ReadAllText(_luaFile, Encoding.UTF8);
            var content = LuaLineCommentRegex().Replace(
                              LuaBlockCommentRegex().Replace(raw, string.Empty),
                              string.Empty);
            foreach (Match m in CategoryValueRegex().Matches(content))
                categories.Add(m.Groups[1].Value);
        }

        return [.. categories.OrderBy(c => c, StringComparer.OrdinalIgnoreCase)];
    }

    public void AddCategory(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();

        // Skip duplicates (case-insensitive) and the always-present default
        var existing = GetCategories();
        if (existing.Any(c => string.Equals(c, name, StringComparison.OrdinalIgnoreCase)))
            return;

        Directory.CreateDirectory(_addonDir);
        File.AppendAllText(_categoriesFile, name + "\n", Encoding.UTF8);
    }

    public void UpdateSound(string originalKey, SoundEntry updatedEntry)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(originalKey);
        ArgumentNullException.ThrowIfNull(updatedEntry);

        // Remove old entry keeping the audio file on disk
        RemoveSound(originalKey, deleteAudioFile: false);

        // Append the updated entry at the end of the file
        AppendLuaEntry(updatedEntry);
    }

    public void RemoveSound(string key, bool deleteAudioFile = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        if (!File.Exists(_luaFile)) return;

        // Optionally delete the physical audio file first
        if (deleteAudioFile)
        {
            var entry = GetCustomSounds().FirstOrDefault(s => s.Key == key);
            if (entry is not null)
            {
                var audioPath = Path.Combine(_soundsDir, entry.FileName);
                if (File.Exists(audioPath))
                    File.Delete(audioPath);
            }
        }

        var content = File.ReadAllText(_luaFile, Encoding.UTF8);

        // Remove the entire entry block (including its leading blank line)
        var escapedKey = Regex.Escape(key);
        var pattern    = @"[\r\n]*gag_data\[""" + escapedKey + @"""\]\s*=\s*\{[^}]+\};";
        var cleaned    = Regex.Replace(content, pattern, string.Empty, RegexOptions.Singleline);

        // Collapse 3+ consecutive blank lines into at most 2
        cleaned = Regex.Replace(cleaned, @"(\r?\n){3,}", "\n\n");

        File.WriteAllText(_luaFile, cleaned.TrimEnd() + "\n", Encoding.UTF8);
    }

    public void RenameCategory(string oldCategory, string newCategory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(oldCategory);
        ArgumentException.ThrowIfNullOrWhiteSpace(newCategory);

        if (!File.Exists(_luaFile)) return;

        var content = File.ReadAllText(_luaFile, Encoding.UTF8);

        // Replace ["category"] = "OldCat" → ["category"] = "NewCat"
        var escaped     = Regex.Escape(oldCategory);
        var pattern     = $@"(\[""category""\]\s*=\s*)""{ escaped }""";
        var replacement = $@"$1""{EscapeLua(newCategory)}""";
        var updated     = Regex.Replace(content, pattern, replacement);

        if (!string.Equals(content, updated, StringComparison.Ordinal))
            File.WriteAllText(_luaFile, updated, Encoding.UTF8);

        // Keep categories.txt in sync:
        // If renaming TO the default, remove the old name (it becomes orphaned).
        // Otherwise update the entry to the new name.
        var newNameInFile = string.Equals(newCategory, DefaultCategory, StringComparison.OrdinalIgnoreCase)
            ? null
            : newCategory;
        UpdateCategoriesFile(oldCategory, newNameInFile);
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    /// <summary>
    /// Updates categories.txt: renames an entry to <paramref name="newName"/>,
    /// or removes it entirely when <paramref name="newName"/> is null.
    /// </summary>
    private void UpdateCategoriesFile(string oldName, string? newName)
    {
        if (!File.Exists(_categoriesFile)) return;

        var lines   = File.ReadAllLines(_categoriesFile, Encoding.UTF8);
        var updated = new List<string>();
        foreach (var line in lines)
        {
            if (string.Equals(line.Trim(), oldName, StringComparison.OrdinalIgnoreCase))
            {
                if (newName is not null)
                    updated.Add(newName); // rename
                // else: drop the line (delete)
            }
            else
            {
                updated.Add(line);
            }
        }
        File.WriteAllLines(_categoriesFile, updated, Encoding.UTF8);
    }

    private void AppendLuaEntry(SoundEntry entry)
    {
        var sb = new StringBuilder();
        sb.AppendLine();
        sb.AppendLine($"gag_data[\"{entry.Key}\"] = {{");
        sb.AppendLine($"\t[\"text\"]     = \"{EscapeLua(entry.Text)}\",");

        if (!string.IsNullOrWhiteSpace(entry.Msg))
            sb.AppendLine($"\t[\"msg\"]      = \"{EscapeLua(entry.Msg)}\",");

        if (!string.IsNullOrWhiteSpace(entry.Emote))
            sb.AppendLine($"\t[\"emote\"]   = \"{EscapeLua(entry.Emote)}\",");

        sb.AppendLine($"\t[\"category\"] = \"{EscapeLua(entry.Category)}\",");
        sb.AppendLine($"\t[\"file\"]     = dir..\"{entry.FileName}\",");
        sb.AppendLine("};");

        File.AppendAllText(_luaFile, sb.ToString(), Encoding.UTF8);
    }

    private static string EscapeLua(string s) =>
        s.Replace("\\", "\\\\").Replace("\"", "\\\"");
}
