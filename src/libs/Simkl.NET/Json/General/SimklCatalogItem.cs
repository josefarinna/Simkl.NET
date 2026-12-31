using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// A movie, TV show or anime of the Simkl catalog, with its metadata and statistics, as listed by the trending and calendar files.
    /// <para>
    /// Newly added titles may only have <see cref="Title" />, <see cref="Url" />, <see cref="Poster" />, <see cref="IDs" />,
    /// <see cref="ReleaseDate" />, <see cref="Rank" /> and <see cref="Ratings" />, so expect any other property to be <see langword="null" />.
    /// </para>
    /// </summary>
    public record class SimklCatalogItem
    {
        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The romanized title. Only set for anime.</summary>
        public string? TitleRomaji { get; set; }

        /// <summary>The alternative titles, like localized or original titles.</summary>
        public IReadOnlyList<SimklAlternativeTitle>? AltTitles { get; set; }

        /// <summary>The path of the item on simkl.com, like <c>/tv/2693509/dexter-resurrection</c>. A few items have the full URL.</summary>
        public string? Url { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>The path of the fanart image on the Simkl image server.</summary>
        public string? Fanart { get; set; }

        /// <summary>The path of the logo image, for <c>https://simkl.in/logos/{logo}_w.avif</c>.</summary>
        public string? Logo { get; set; }

        /// <summary>The IDs. <see cref="SimklIDs.SimklID" /> and <see cref="SimklIDs.Slug" /> are always set.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The release date, in UTC.</summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? ReleaseDate { get; set; }

        /// <summary>The Simkl rank. <see langword="null" /> or 0, if the item is not ranked.</summary>
        public uint? Rank { get; set; }

        /// <summary>The share of users who dropped the item, like <c>8.5%</c>, or <c>-</c> without enough data.</summary>
        public string? DropRate { get; set; }

        /// <summary>The number of users who watched the item (watching and completed).</summary>
        public uint? Watched { get; set; }

        /// <summary>The number of users who plan to watch the item.</summary>
        public uint? PlanToWatch { get; set; }

        /// <summary>The number of users who are watching the item.</summary>
        public uint? Watching { get; set; }

        /// <summary>The number of users who completed the item.</summary>
        public uint? Completed { get; set; }

        /// <summary>The average ratings on Simkl and other sites.</summary>
        public SimklRatings? Ratings { get; set; }

        /// <summary>The lowercase two-letter code of the country of origin, like <c>us</c>.</summary>
        public string? Country { get; set; }

        /// <summary>The lowercase two-letter code of the original language, like <c>en</c>.</summary>
        public string? OriginalLanguage { get; set; }

        /// <summary>The runtime as display text, like <c>22m</c> or <c>1h 57m</c>.</summary>
        public string? Runtime { get; set; }

        /// <summary>The status, like <c>ongoing</c>, <c>ended</c>, <c>premiere</c> or <c>soon</c>. The list of values is open.</summary>
        public string? Status { get; set; }

        /// <summary>The genres.</summary>
        public IReadOnlyList<string>? Genres { get; set; }

        /// <summary>The YouTube video ID of the trailer. It is not a URL.</summary>
        public string? Trailer { get; set; }

        /// <summary>The age rating, like <c>PG-13</c> or <c>TV-MA</c>. Only set by the trending files.</summary>
        public string? Certification { get; set; }

        /// <summary>The overview. Only set by the trending files.</summary>
        public string? Overview { get; set; }

        /// <summary>
        /// A summary line as display text, like the airing years, the network and the episode count, or the box office of a movie.
        /// Only set by the trending files.
        /// </summary>
        public string? Metadata { get; set; }

        /// <summary>The number of episodes. Only set for TV shows and anime.</summary>
        public uint? TotalEpisodes { get; set; }

        /// <summary>The number of specials. Only set by the trending files, for TV shows and anime.</summary>
        public uint? TotalSpecials { get; set; }

        /// <summary>The network. Only set for TV shows and anime.</summary>
        public string? Network { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The airing season, like <c>Summer 2026</c>. Only set for anime by the trending files.</summary>
        public string? SeasonNameYear { get; set; }

        /// <summary>The animation studios. Only set for anime by the trending files.</summary>
        public IReadOnlyList<SimklStudio>? Studios { get; set; }

        /// <summary>The digital or DVD release date, in UTC. Only set for movies.</summary>
        [JsonPropertyName("dvd_date")]
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? DVDDate { get; set; }

        /// <summary>The theatrical release date, in UTC. Only set for movies by the trending files.</summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? Theater { get; set; }

        /// <summary>The director. Only set for movies by the trending files.</summary>
        public string? Director { get; set; }
    }
}
