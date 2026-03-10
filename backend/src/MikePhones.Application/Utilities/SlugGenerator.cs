using System.Text;
using System.Text.RegularExpressions;

namespace MikePhones.Application.Utilities;

public static class SlugGenerator
{
    private static readonly Regex InvalidCharsRegex = new("[^a-z0-9\\-]", RegexOptions.Compiled);
    private static readonly Regex MultiHyphenRegex = new("\\-+", RegexOptions.Compiled);

    public static string Generate(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var normalized = input.Trim().ToLowerInvariant();
        var sb = new StringBuilder(normalized.Length);

        foreach (var c in normalized)
        {
            sb.Append(char.IsLetterOrDigit(c) ? c : '-');
        }

        var sanitized = InvalidCharsRegex.Replace(sb.ToString(), string.Empty);
        return MultiHyphenRegex.Replace(sanitized, "-").Trim('-');
    }
}
