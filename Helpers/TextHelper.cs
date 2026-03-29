namespace GagSoundManager.Helpers;

using System.Text.RegularExpressions;

internal static partial class TextHelper
{
    // Source-generated: faster than interpreted regex, zero runtime compilation
    [GeneratedRegex("[^a-zA-Z0-9]", RegexOptions.Compiled)]
    private static partial Regex NonAlphanumericRegex();

    /// <summary>
    /// Strips all non-alphanumeric characters, lowercases the result,
    /// and truncates to 32 characters — producing a valid Gag addon key.
    /// </summary>
    internal static string SanitizeKey(string input)
    {
        var cleaned = NonAlphanumericRegex()
            .Replace(input, string.Empty)
            .ToLowerInvariant();

        return cleaned.Length > 32 ? cleaned[..32] : cleaned;
    }
}
