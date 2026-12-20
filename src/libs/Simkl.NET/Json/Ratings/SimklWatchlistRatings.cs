using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// The community ratings of a title in the user's lists.
    /// <para>Except <see cref="ID" />, the properties are only set if they were requested with <see cref="SimklRatingsFields" />.</para>
    /// </summary>
    public record class SimklWatchlistRatings
    {
        /// <summary>The Simkl ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The type of the title. Only set if the ratings of all types were requested.</summary>
        public SimklMediaType? Type { get; set; }

        /// <summary>The link to the title on simkl.com.</summary>
        public string? Link { get; set; }

        /// <summary>
        /// The release status: <c>released</c> (movies), <c>ended</c>, <c>returning series</c> (TV shows), <c>ongoing</c> (anime),
        /// <c>upcoming</c>, <c>planned</c>, <c>in production</c>, <c>post production</c>, <c>rumored</c> or <c>canceled</c>.
        /// </summary>
        public string? ReleaseStatus { get; set; }

        /// <summary>The release year.</summary>
        public int? ReleaseYear { get; set; }

        /// <summary>The Simkl rank of the title within its type.</summary>
        public uint? Rank { get; set; }

        /// <summary>The Simkl rating, with the votes and the drop rate.</summary>
        public SimklWatchlistRating? Simkl { get; set; }

        /// <summary>The IMDB rating.</summary>
        [JsonPropertyName("imdb")]
        public SimklWatchlistRating? IMDB { get; set; }

        /// <summary>The MyAnimeList rating, with the rank.</summary>
        [JsonPropertyName("mal")]
        public SimklWatchlistRating? MAL { get; set; }
    }
}
