using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// A title of a custom list, with its metadata and statistics.
    /// <para>The properties of TV shows and anime, and of movies, are only set for that type.</para>
    /// </summary>
    public record class SimklCustomListItem
    {
        /// <summary>The notes of the title in the list.</summary>
        public SimklCustomListItemNote? Note { get; set; }

        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>The type of the title.</summary>
        public SimklMediaType? Type { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>The path of the fanart image on the Simkl image server.</summary>
        public string? Fanart { get; set; }

        /// <summary>The runtime in minutes: of the movie, or of all episodes.</summary>
        public uint? Runtime { get; set; }

        /// <summary>The IDs. <see cref="SimklIDs.SimklID" /> and <see cref="SimklIDs.Slug" /> are always set.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The Simkl rank.</summary>
        public uint? Rank { get; set; }

        /// <summary>The position in the requested sort (1-based).</summary>
        public uint? Position { get; set; }

        /// <summary>The position, which the user set (1-based). <see langword="null" /> for auto lists.</summary>
        public uint? UserPosition { get; set; }

        /// <summary>The average ratings on Simkl and other sites.</summary>
        public SimklRatings? Ratings { get; set; }

        /// <summary>The number of users who watched the title.</summary>
        public uint? Watched { get; set; }

        /// <summary>The number of users who plan to watch the title.</summary>
        public uint? PlanToWatch { get; set; }

        /// <summary>The number of users who are watching the title.</summary>
        public uint? Watching { get; set; }

        /// <summary>The number of users who completed the title.</summary>
        public uint? Completed { get; set; }

        /// <summary>The number of users who put the title on hold.</summary>
        public uint? Hold { get; set; }

        /// <summary>The number of users who dropped the title.</summary>
        public uint? Dropped { get; set; }

        /// <summary>The status, like <c>ended</c>.</summary>
        public string? Status { get; set; }

        /// <summary>The release date, in UTC.</summary>
        public DateTime? ReleaseDate { get; set; }

        /// <summary>The genres.</summary>
        public IReadOnlyList<string>? Genres { get; set; }

        /// <summary>The lowercase two-letter codes of the countries of origin.</summary>
        public IReadOnlyList<string>? OriginCountries { get; set; }

        /// <summary>The lowercase two-letter code of the original language.</summary>
        public string? OriginalLanguage { get; set; }

        /// <summary>A summary line as display text, like the airing years, the network and the episode count.</summary>
        public string? Metadata { get; set; }

        /// <summary>The overview. Only set with the extended info.</summary>
        public string? Overview { get; set; }

        /// <summary>The budget in US dollars. Only set for movies.</summary>
        public ulong? Budget { get; set; }

        /// <summary>The box office in US dollars. Only set for movies.</summary>
        public ulong? BoxOffice { get; set; }

        /// <summary>The digital or DVD release date, in UTC. Only set for movies.</summary>
        [JsonPropertyName("dvd_date")]
        public DateTime? DVDDate { get; set; }

        /// <summary>The airing years as display text, like <c>2006 - 2013</c>. Only set for TV shows and anime.</summary>
        public string? YearStartEnd { get; set; }

        /// <summary>The number of episodes. Only set for TV shows and anime.</summary>
        public uint? TotalEpisodes { get; set; }

        /// <summary>The number of specials. Only set for TV shows and anime.</summary>
        public uint? TotalSpecials { get; set; }

        /// <summary>The runtime of an episode in minutes. Only set for TV shows and anime.</summary>
        public uint? RuntimeEpisode { get; set; }

        /// <summary>The network. Only set for TV shows and anime.</summary>
        public string? Network { get; set; }

        /// <summary>The air date of the next episode, in UTC. Only set for TV shows and anime.</summary>
        public DateTime? NextEpisodeDate { get; set; }

        /// <summary>The number of seasons. Only set for TV shows.</summary>
        public uint? TotalSeasons { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The TVDB seasons, which the anime covers. Only set for anime.</summary>
        [JsonPropertyName("mapped_tvdb_seasons")]
        public IReadOnlyList<uint>? MappedTVDBSeasons { get; set; }
    }
}
