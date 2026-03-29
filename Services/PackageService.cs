namespace GagSoundManager.Services;

using System.IO.Compression;
using System.Text.Json;
using GagSoundManager.Models;

/// <inheritdoc cref="IPackageService"/>
internal sealed class PackageService(ISoundService soundService) : IPackageService
{
    private const string ManifestFileName = "manifest.json";

    // ── Export ────────────────────────────────────────────────────────────────

    public void Export(SoundEntry entry, string audioSourcePath, string outputPath)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentException.ThrowIfNullOrWhiteSpace(audioSourcePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        if (!File.Exists(audioSourcePath))
            throw new FileNotFoundException("Audio source file not found.", audioSourcePath);

        var manifest = new SoundManifest
        {
            Key      = entry.Key,
            Text     = entry.Text,
            FileName = entry.FileName,
            Msg      = entry.Msg,
            Emote    = entry.Emote,
            Category = entry.Category,
        };

        // Overwrite any existing file at the output path
        if (File.Exists(outputPath))
            File.Delete(outputPath);

        using var zip = ZipFile.Open(outputPath, ZipArchiveMode.Create);

        // Write manifest
        var manifestEntry = zip.CreateEntry(ManifestFileName, CompressionLevel.SmallestSize);
        using (var stream = manifestEntry.Open())
        {
            JsonSerializer.Serialize(stream, manifest, SoundPackageContext.Default.SoundManifest);
        }

        // Write audio file
        zip.CreateEntryFromFile(audioSourcePath, entry.FileName, CompressionLevel.NoCompression);
    }

    // ── Import ────────────────────────────────────────────────────────────────

    public SoundManifest Import(string packagePath, bool overwriteFile = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packagePath);

        if (!File.Exists(packagePath))
            throw new FileNotFoundException("Package file not found.", packagePath);

        using var zip = ZipFile.OpenRead(packagePath);

        // Read manifest
        var manifestEntry = zip.GetEntry(ManifestFileName)
            ?? throw new InvalidDataException(
                   $"Invalid .gagsound package: '{ManifestFileName}' not found.");

        SoundManifest manifest;
        using (var stream = manifestEntry.Open())
        {
            manifest = JsonSerializer.Deserialize(stream, SoundPackageContext.Default.SoundManifest)
                       ?? throw new InvalidDataException("Failed to deserialize manifest.json.");
        }

        // Locate the audio entry
        var audioEntry = zip.GetEntry(manifest.FileName)
            ?? throw new InvalidDataException(
                   $"Audio file '{manifest.FileName}' not found in package.");

        // Extract audio to a temp file, then hand off to SoundService
        var tempPath = Path.Combine(Path.GetTempPath(), $"gagsound_{Guid.NewGuid():N}_{manifest.FileName}");
        try
        {
            audioEntry.ExtractToFile(tempPath, overwrite: true);
            soundService.AddSound(manifest.ToSoundEntry(), tempPath, overwriteFile);
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }

        return manifest;
    }
}
