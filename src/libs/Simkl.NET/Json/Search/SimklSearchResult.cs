using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// A movie, TV show or anime found by a text search.
    /// <para>
    /// <see cref="AllTitles" />, <see cref="Url" />, <see cref="EpisodeCount" />, <see cref="Rank" />, <see cref="Status" /> and
    /// <see cref="Ratings" /> are only set with the extended info.
    /// </para>
    /// </summary>
    public record class SimklSearchResult
    {
        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The romanized title. Only set for anime.</summary>
        public string? TitleRomaji { get; set; }

        /// <summary>The English title, if it differs from <see cref="Title" />. Only set for anime.</summary>
        [JsonPropertyName("title_en")]
        public string? TitleEnglish { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>The type of the item, as named by the Simkl endpoints: <c>movies</c>, <c>tv</c> or <c>anime</c>.</summary>
        public string? EndpointType { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        [JsonPropertyName("type")]
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>All known titles, like localized or original titles. Only set with the extended info, and mostly for movies and anime.</summary>
        public IReadOnlyList<string>? AllTitles { get; set; }

        /// <summary>The path of the item on simkl.com, like <c>/movies/472214/inception</c>. Only set with the extended info.</summary>
        public string? Url { get; set; }

        /// <summary>The number of episodes. Only set for TV shows and anime with the extended info.</summary>
        [JsonPropertyName("ep_count")]
        public uint? EpisodeCount { get; set; }

        /// <summary>The Simkl rank. Only set with the extended info, and <see langword="null" />, if the item is not ranked.</summary>
        public uint? Rank { get; set; }

        /// <summary>The status: <c>tba</c>, <c>airing</c> or <c>ended</c>. Only set for TV shows and anime with the extended info.</summary>
        public string? Status { get; set; }

        /// <summary>The average ratings on Simkl and other sites. Only set with the extended info.</summary>
        public SimklRatings? Ratings { get; set; }

        /// <summary>The IDs. <see cref="SimklIDs.SimklID" /> and <see cref="SimklIDs.Slug" /> are always set, <see cref="SimklIDs.TMDB" /> if Simkl knows it.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
