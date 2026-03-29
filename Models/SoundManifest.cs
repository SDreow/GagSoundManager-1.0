namespace GagSoundManager.Models;

using System.Text.Json.Serialization;

/// <summary>
/// JSON manifest embedded in every .gagsound package file.
/// Mirrors <see cref="SoundEntry"/> but is serialization-friendly.
/// </summary>
internal sealed record SoundManifest
{
    [JsonPropertyName("version")]
    public int Version { get; init; } = 1;

    [JsonPropertyName("key")]
    public required string Key { get; init; }

    [JsonPropertyName("text")]
    public required string Text { get; init; }

    [JsonPropertyName("fileName")]
    public required string FileName { get; init; }

    [JsonPropertyName("msg")]
    public string? Msg { get; init; }

    [JsonPropertyName("emote")]
    public string? Emote { get; init; }

    [JsonPropertyName("category")]
    public string Category { get; init; } = "Custom";

    /// <summary>Converts this manifest to a <see cref="SoundEntry"/>.</summary>
    public SoundEntry ToSoundEntry() => new()
    {
        Key      = Key,
        Text     = Text,
        FileName = FileName,
        Msg      = Msg,
        Emote    = Emote,
        Category = Category,
    };
}

/// <summary>Source-generation context for AOT-safe JSON serialization.</summary>
[JsonSerializable(typeof(SoundManifest))]
[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
internal sealed partial class SoundPackageContext : JsonSerializerContext { }
