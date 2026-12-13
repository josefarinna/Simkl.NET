using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An episode of a sync request.</summary>
    public record class SimklSyncEpisode
    {
        /// <summary>The season number. Only needed for top level episodes.</summary>
        public int? Season { get; set; }

        /// <summary>The episode number.</summary>
        public int? Number { get; set; }

        /// <summary>When the episode was watched.</summary>
        public DateTime? WatchedAt { get; set; }

        /// <summary>The episode IDs.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
