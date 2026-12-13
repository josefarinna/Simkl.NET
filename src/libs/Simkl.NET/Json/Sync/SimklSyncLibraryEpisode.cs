using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A watched episode of a library item.</summary>
    public record class SimklSyncLibraryEpisode
    {
        /// <summary>The episode number.</summary>
        public int? Number { get; set; }

        /// <summary>When the user watched the episode. Only set when requested.</summary>
        public DateTime? WatchedAt { get; set; }

        /// <summary>The TVDB season and episode numbers. Only set for anime with <see cref="SimklAllItemsExtendedInfo.FullAnimeSeasons" />.</summary>
        [JsonPropertyName("tvdb")]
        public SimklSyncTVDBEpisodeNumber? TVDB { get; set; }

        /// <summary>The episode IDs. Only set when requested.</summary>
        [JsonPropertyName("ids")]
        public SimklSyncEpisodeIDs? IDs { get; set; }

        /// <summary>The episode runtime in minutes. Only set when requested.</summary>
        public int? Runtime { get; set; }
    }
}
