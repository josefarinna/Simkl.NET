using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An episode of a sync request.</summary>
    public record class SimklSyncEpisode
    {
        /// <summary>The season number. Only needed for top level episodes.</summary>
        public uint? Season { get; set; }

        /// <summary>The episode number. Not needed, if the episode has <see cref="IDs" />.</summary>
        public uint? Number { get; set; }

        /// <summary>When the episode was watched.</summary>
        public DateTime? WatchedAt { get; set; }

        /// <summary>
        /// The episode IDs: only <see cref="SimklIDs.TMDB" />, <see cref="SimklIDs.TVDB" /> or <see cref="SimklIDs.AniDB" />, with the ID of the episode.
        /// IMDB episode IDs are not supported.
        /// </summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
