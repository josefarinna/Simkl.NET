namespace SimklNET
{
    internal static class StringExtensions
    {
        private static readonly char[] s_delimiterChars = { ' ', ',', '.', ':', ';', '\n', '\t' };

        internal static int WordCount(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return 0;

            string[] words = value.Split(s_delimiterChars);
            IEnumerable<string> filteredWords = words.Where(s => !string.IsNullOrEmpty(s));
            return filteredWords.Count();
        }

        /// <summary>Whether the value contains any whitespace, not only spaces (e.g. tabs or line breaks).</summary>
        internal static bool ContainsWhiteSpace(this string value)
        {
            foreach (char character in value)
            {
                if (char.IsWhiteSpace(character))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Whether the value is a dot segment ("." or ".."), which would remove segments of a URI path, even escaped.
        /// </summary>
        internal static bool IsDotSegment(this string? value) => value is "." or "..";

        /// <summary>
        /// Escapes a value for a segment of a URI path, so it can't add segments, a query or a fragment.
        /// <para>
        /// Commas are not escaped: Simkl reads comma-separated lists (e.g. the ratings filter) only with literal commas, and they
        /// have no meaning in a path. Dot segments must be rejected before (<see cref="IsDotSegment(string?)" />).
        /// </para>
        /// </summary>
        internal static string ToPathSegment(this string value) => Uri.EscapeDataString(value).Replace("%2C", ",");
    }
}
