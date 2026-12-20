using System.Globalization;

namespace SimklNET
{
    /// <summary>Reads the item of a Simkl redirect from its target URL.</summary>
    internal static class RedirectLocationParser
    {
        private const string SimklHost = "simkl.com";
        private const string SeasonSegmentPrefix = "season-";
        private const string EpisodeSegmentPrefix = "episode-";
        private const int SlugSegmentIndex = 2;

        /// <summary>
        /// Creates the redirect of <paramref name="location" />. A page of an item on simkl.com has the path
        /// <c>/{movies|tv|anime}/{simkl id}/{slug}</c>, followed by <c>/season-{n}/episode-{n}/</c> for an episode of a show
        /// (<c>/episode-{n}/</c> for an anime). The slug is the title, which can look like an episode (the movie <c>/movies/1441972/episode-1</c>),
        /// so only the segments after it are read, and only for shows and anime.
        /// </summary>
        internal static SimklRedirect Parse(Uri location)
        {
            var redirect = new SimklRedirect { Url = location.IsAbsoluteUri ? location.AbsoluteUri : location.OriginalString };

            if (!location.IsAbsoluteUri || !IsSimklHost(location.Host))
                return redirect;

            string[] segments = location.AbsolutePath.Split(['/'], StringSplitOptions.RemoveEmptyEntries);

            if (segments.Length < 2 || GetMediaType(segments[0]) is not SimklMediaType type || !TryParseNumber(segments[1], out uint simklID))
                return redirect;

            redirect.SimklID = simklID;
            redirect.Type = type;

            if (type == SimklMediaType.Movie)
                return redirect;

            for (int i = SlugSegmentIndex + 1; i < segments.Length; i++)
            {
                if (TryParsePrefixedNumber(segments[i], SeasonSegmentPrefix, out uint season))
                    redirect.Season = season;
                else if (TryParsePrefixedNumber(segments[i], EpisodeSegmentPrefix, out uint episode))
                    redirect.Episode = episode;
            }

            return redirect;
        }

        private static bool IsSimklHost(string host)
            => host.Equals(SimklHost, StringComparison.OrdinalIgnoreCase)
            || host.EndsWith("." + SimklHost, StringComparison.OrdinalIgnoreCase);

        private static SimklMediaType? GetMediaType(string segment)
            => segment.ToLowerInvariant() switch
            {
                "movies" => SimklMediaType.Movie,
                "tv" => SimklMediaType.TV,
                "anime" => SimklMediaType.Anime,
                _ => null
            };

        private static bool TryParsePrefixedNumber(string segment, string prefix, out uint number)
        {
            number = 0;
            return segment.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && TryParseNumber(segment.Substring(prefix.Length), out number);
        }

        private static bool TryParseNumber(string value, out uint number)
            => uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out number);
    }
}
