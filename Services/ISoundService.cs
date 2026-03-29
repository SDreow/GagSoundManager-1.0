namespace GagSoundManager.Services;

using GagSoundManager.Models;

internal interface ISoundService
{
    /// <summary>
    /// The protected default category. Sounds reassigned here when their
    /// original category is deleted. Cannot itself be deleted.
    /// </summary>
    string DefaultCategory { get; }

    /// <summary>Absolute path to the GagCustomSoundpack folder.</summary>
    string AddonDirectory { get; }

    /// <summary>True if the GagCustomSoundpack folder exists on disk.</summary>
    bool IsAddonAvailable { get; }

    /// <summary>Returns true if the given key already exists in gag_data.lua.</summary>
    bool KeyExists(string key);

    /// <summary>
    /// Copies the audio file to the Sounds\ folder and appends a
    /// new entry to gag_data.lua.
    /// </summary>
    /// <param name="entry">Sound metadata.</param>
    /// <param name="sourceFilePath">Full path to the source audio file.</param>
    /// <param name="overwriteFile">Whether to overwrite an existing audio file.</param>
    void AddSound(SoundEntry entry, string sourceFilePath, bool overwriteFile = false);

    /// <summary>
    /// Parses gag_data.lua and returns all registered custom sounds.
    /// </summary>
    IReadOnlyList<SoundEntry> GetCustomSounds();

    /// <summary>
    /// Returns a sorted, deduplicated list of all known categories
    /// (built-in defaults + any categories found in gag_data.lua).
    /// </summary>
    IReadOnlyList<string> GetCategories();

    /// <summary>
    /// Removes the entry with the given key from gag_data.lua.
    /// Optionally also deletes the audio file from the Sounds\ folder.
    /// </summary>
    void RemoveSound(string key, bool deleteAudioFile = false);

    /// <summary>
    /// Renames every occurrence of <paramref name="oldCategory"/> to
    /// <paramref name="newCategory"/> in gag_data.lua.
    /// Used to reassign sounds when their category is deleted.
    /// </summary>
    void RenameCategory(string oldCategory, string newCategory);

    /// <summary>
    /// Persists a new category name so it appears in dropdowns even before
    /// any sound uses it. No-op if the category already exists.
    /// </summary>
    void AddCategory(string name);

    /// <summary>
    /// Replaces the sound entry identified by <paramref name="originalKey"/>
    /// with <paramref name="updatedEntry"/>. The audio file is not touched.
    /// </summary>
    void UpdateSound(string originalKey, SoundEntry updatedEntry);
}
