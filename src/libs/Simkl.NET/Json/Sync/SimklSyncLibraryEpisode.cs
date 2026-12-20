using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A watched episode of a library item.</summary>
    public record class SimklSyncLibraryEpisode
    {
        /// <summary>The episode number.</summary>
        public uint? Number { get; set; }

        /// <summary>When the user watched the episode. Only set when requested.</summary>
        public DateTime? WatchedAt { get; set; }

        /// <summary>
        /// The TVDB season and episode numbers. Only set for anime with <see cref="SimklAllItemsExtendedInfo.FullAnimeSeasons" />,
        /// which can be combined with <see cref="SimklAllItemsExtendedInfo.FullSeasonsTMDB" />.
        /// </summary>
        [JsonPropertyName("tvdb")]
        public SimklSyncTVDBEpisodeNumber? TVDB { get; set; }

        /// <summary>
        /// The TMDB season and episode numbers, for TV shows and anime. Only set with <see cref="SimklAllItemsExtendedInfo.FullSeasonsTMDB" />,
        /// and only for episodes that Simkl can map to TMDB.
        /// </summary>
        [JsonPropertyName("tmdb")]
        public SimklSyncEpisodeNumber? TMDB { get; set; }

        /// <summary>The episode IDs. Only set when requested.</summary>
        [JsonPropertyName("ids")]
        public SimklSyncEpisodeIDs? IDs { get; set; }

        /// <summary>The episode runtime in minutes. Only set when requested.</summary>
        public uint? Runtime { get; set; }
    }
}
