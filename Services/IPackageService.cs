namespace GagSoundManager.Services;

using GagSoundManager.Models;

/// <summary>
/// Handles export and import of .gagsound package files.
/// A .gagsound file is a ZIP archive containing the audio file
/// and a manifest.json with all metadata.
/// </summary>
internal interface IPackageService
{
    /// <summary>File extension used for sound packages.</summary>
    const string PackageExtension = ".gagsound";

    /// <summary>
    /// Exports a single sound entry into a self-contained .gagsound package.
    /// </summary>
    /// <param name="entry">The sound entry to export.</param>
    /// <param name="audioSourcePath">Full path to the source audio file.</param>
    /// <param name="outputPath">Destination path for the .gagsound file.</param>
    void Export(SoundEntry entry, string audioSourcePath, string outputPath);

    /// <summary>
    /// Reads a .gagsound package, installs the audio file and registers
    /// the sound in GagCustomSoundpack's gag_data.lua.
    /// </summary>
    /// <param name="packagePath">Full path to the .gagsound file.</param>
    /// <param name="overwriteFile">Whether to overwrite an existing audio file.</param>
    /// <returns>The imported <see cref="SoundManifest"/>.</returns>
    SoundManifest Import(string packagePath, bool overwriteFile = false);
}
