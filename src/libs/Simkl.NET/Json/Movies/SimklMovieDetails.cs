using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The full details of a movie. A property is <see langword="null" />, if Simkl has no data for it.</summary>
    public record class SimklMovieDetails
    {
        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>
        /// The type. <see cref="SimklItemType.Movie" /> for movies.
        /// <para>Simkl answers with any title, so it is <see cref="SimklItemType.Show" /> or <see cref="SimklItemType.Anime" />, if the ID is of a TV show or an anime.</para>
        /// </summary>
        public SimklItemType? Type { get; set; }

        /// <summary>The IDs. <see cref="SimklIDs.Simkl" /> is always set.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The Simkl rank.</summary>
        public uint? Rank { get; set; }

        /// <summary>The share of users who dropped the movie, like <c>0.1%</c>.</summary>
        [JsonPropertyName("droprate")]
        public string? DropRate { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>The path of the fanart image on the Simkl image server.</summary>
        public string? Fanart { get; set; }

        /// <summary>The path of the logo image, for <c>https://simkl.in/logos/{logo}_w.avif</c>.</summary>
        public string? Logo { get; set; }

        /// <summary>The release day, at midnight UTC.</summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? Released { get; set; }

        /// <summary>The runtime in minutes.</summary>
        public uint? Runtime { get; set; }

        /// <summary>The director.</summary>
        public string? Director { get; set; }

        /// <summary>The age rating, like <c>PG-13</c>.</summary>
        public string? Certification { get; set; }

        /// <summary>The budget in US dollars.</summary>
        public ulong? Budget { get; set; }

        /// <summary>The box office revenue in US dollars.</summary>
        public ulong? Revenue { get; set; }

        /// <summary>The overview.</summary>
        public string? Overview { get; set; }

        /// <summary>The genres.</summary>
        public IReadOnlyList<string>? Genres { get; set; }

        /// <summary>The two-letter code of the country of origin, like <c>US</c>.</summary>
        public string? Country { get; set; }

        /// <summary>The uppercase two-letter code of the language, like <c>EN</c>.</summary>
        public string? Language { get; set; }

        /// <summary>The lowercase two-letter code of the original language, like <c>en</c>.</summary>
        public string? OriginalLanguage { get; set; }

        /// <summary>The alternative titles, like localized titles and synonyms.</summary>
        public IReadOnlyList<SimklAlternativeTitle>? AltTitles { get; set; }

        /// <summary>The average ratings on Simkl and IMDB.</summary>
        public SimklRatings? Ratings { get; set; }

        /// <summary>The trailers and other videos, English ones and trailers first.</summary>
        public IReadOnlyList<SimklTrailer>? Trailers { get; set; }

        /// <summary>The releases of the movie in each country.</summary>
        public IReadOnlyList<SimklMovieReleases>? ReleaseDates { get; set; }

        /// <summary>
        /// The number of users, who have the movie in each of their lists.
        /// Movies have no <see cref="SimklListStats.Watching" /> and <see cref="SimklListStats.Hold" /> lists.
        /// </summary>
        public SimklListStats? UsersStats { get; set; }

        /// <summary>The titles, which the users recommend to the fans of the movie.</summary>
        public IReadOnlyList<SimklRelatedItem>? UsersRecommendations { get; set; }

        /// <summary>The titles with the same genres. Not set, if there are none.</summary>
        public IReadOnlyList<SimklRelatedItem>? Similar { get; set; }

        /// <summary>The franchises, which the movie belongs to.</summary>
        public IReadOnlyList<SimklFranchise>? Franchises { get; set; }
    }
}
