using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The full details of a TV show. A property is <see langword="null" />, if Simkl has no data for it.</summary>
    /// <seealso cref="SimklAnimeDetails" />
    public record class SimklShowDetails
    {
        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The year, in which the show first aired.</summary>
        public int? Year { get; set; }

        /// <summary>The type. <see cref="SimklItemType.Show" /> for TV shows and <see cref="SimklItemType.Anime" /> for anime.</summary>
        public SimklItemType? Type { get; set; }

        /// <summary>The IDs. <see cref="SimklIDs.Simkl" /> is always set.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>
        /// The entries of other sites, which each hold a part of the show, like a revival that TMDB lists as its own show.
        /// <see langword="null" /> for most shows. <see cref="IDs" /> always has the main IDs.
        /// </summary>
        [JsonPropertyName("ext_ids")]
        public SimklExternalIDs? ExternalIDs { get; set; }

        /// <summary>The Simkl rank.</summary>
        public uint? Rank { get; set; }

        /// <summary>The share of users who dropped the show, like <c>1.2%</c>.</summary>
        [JsonPropertyName("droprate")]
        public string? DropRate { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>The path of the fanart image on the Simkl image server.</summary>
        public string? Fanart { get; set; }

        /// <summary>The path of the logo image, for <c>https://simkl.in/logos/{logo}_w.avif</c>.</summary>
        public string? Logo { get; set; }

        /// <summary>The most common episode runtime in minutes.</summary>
        public uint? Runtime { get; set; }

        /// <summary>The age rating, like <c>TV-MA</c>.</summary>
        public string? Certification { get; set; }

        /// <summary>The two-letter code of the country of origin, like <c>US</c>.</summary>
        public string? Country { get; set; }

        /// <summary>The lowercase two-letter code of the original language, like <c>en</c>.</summary>
        public string? OriginalLanguage { get; set; }

        /// <summary>The overview.</summary>
        public string? Overview { get; set; }

        /// <summary>The genres.</summary>
        public IReadOnlyList<string>? Genres { get; set; }

        /// <summary>The network or streaming service, like <c>HBO</c>.</summary>
        public string? Network { get; set; }

        /// <summary>The status: <c>tba</c>, <c>airing</c> or <c>ended</c>.</summary>
        public string? Status { get; set; }

        /// <summary>
        /// A finer label for <see cref="Status" />: <c>rumored</c>, <c>planned</c>, <c>pilot</c>, <c>in production</c>, <c>post production</c>
        /// or <c>canceled</c> before the premiere, and <c>canceled</c> for an ended show, which was cut short.
        /// </summary>
        public string? StatusAdditional { get; set; }

        /// <summary>The air date of the first episode, in UTC.</summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? FirstAired { get; set; }

        /// <summary>The air date of the last episode, in UTC. <see langword="null" />, while the show is airing.</summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? LastAired { get; set; }

        /// <summary>The weekly airing schedule.</summary>
        public SimklAiringSchedule? Airs { get; set; }

        /// <summary>The number of aired and announced episodes.</summary>
        public uint? TotalEpisodes { get; set; }

        /// <summary>The number of specials.</summary>
        public uint? TotalSpecials { get; set; }

        /// <summary>The airing years as display text, like <c>2011 - 2019</c>, or <c>2025 - Now</c> for a running show.</summary>
        public string? YearStartEnd { get; set; }

        /// <summary>The average ratings on Simkl and IMDB.</summary>
        public SimklRatings? Ratings { get; set; }

        /// <summary>The trailers and other videos, English ones and trailers first.</summary>
        public IReadOnlyList<SimklTrailer>? Trailers { get; set; }

        /// <summary>The number of users, who have the show in each of their lists.</summary>
        public SimklListStats? UsersStats { get; set; }

        /// <summary>The titles, which the users recommend to the fans of the show.</summary>
        public IReadOnlyList<SimklRelatedItem>? UsersRecommendations { get; set; }

        /// <summary>The titles with the same genres.</summary>
        public IReadOnlyList<SimklRelatedItem>? Similar { get; set; }

        /// <summary>The official Simkl franchise lists, which include the show. Empty, if the show is in no franchise.</summary>
        public IReadOnlyList<SimklFranchise>? Franchises { get; set; }
    }
}
