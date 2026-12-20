using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A Simkl TV show or anime.</summary>
    public record class SimklShow
    {
        /// <summary>The show title.</summary>
        public string? Title { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>The poster path.</summary>
        public string? Poster { get; set; }

        /// <summary>The episode runtime in minutes.</summary>
        public uint? Runtime { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The show IDs.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>
        /// The entries of other sites, which each hold a part of the show. Only set by <see cref="SimklSyncModule.GetAllItemsAsync" />
        /// with <see cref="SimklAllItemsExtendedInfo.FullSeasonsTMDB" />, and <see langword="null" /> for most shows.
        /// </summary>
        [JsonPropertyName("ext_ids")]
        public SimklExternalIDs? ExternalIDs { get; set; }

        /// <summary>
        /// Gets or sets, whether the season and episode numbers of the episode are TMDB numbers.
        /// Only used in a <see cref="SimklScrobblePost.Show" /> and never set in responses.
        /// </summary>
        [JsonPropertyName("use_tmdb_seasons")]
        public bool? UseTMDBSeasons { get; set; }
    }
}
