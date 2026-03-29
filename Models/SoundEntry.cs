namespace GagSoundManager.Models;

/// <summary>
/// Immutable model representing a single sound entry in gag_data.lua.
/// </summary>
internal sealed record SoundEntry
{
    /// <summary>Unique key used as the in-game slash command (e.g. "myjoke" → /myjoke).</summary>
    public required string Key { get; init; }

    /// <summary>Text shown in the dropdown menu and via /say (if enabled).</summary>
    public required string Text { get; init; }

    /// <summary>Physical audio file name inside the Sounds\ folder (e.g. "myjoke.mp3").</summary>
    public required string FileName { get; init; }

    /// <summary>Text appended to the player's /emote. Optional.</summary>
    public string? Msg { get; init; }

    /// <summary>WoW emote to execute without a slash (e.g. "dance", "roar"). Optional.</summary>
    public string? Emote { get; init; }

    /// <summary>Category shown in the addon dropdown menu. Defaults to "Custom".</summary>
    public string Category { get; init; } = "Custom";
}
