using System.Text.RegularExpressions;

namespace SimklNET.SourceGeneration.Common
{
    internal static class StringExtensions
    {
        internal static string ToLowercaseNamingConvention(this string value, string separator = "_") => CapitalLetter.Replace(value, separator).ToLowerInvariant();

        internal static string ToDisplayName(this string value) => CapitalLetter.Replace(value, " ");

        private static readonly Regex CapitalLetter = new(@"(?<=[A-Z])(?=[A-Z][a-z]) | (?<=[^A-Z])(?=[A-Z]) | (?<=[A-Za-z])(?=[^A-Za-z])",
                                                          RegexOptions.IgnorePatternWhitespace, TimeSpan.FromMilliseconds(500));
    }
}
