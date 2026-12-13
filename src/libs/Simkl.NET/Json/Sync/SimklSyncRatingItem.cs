using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A rated movie, TV show or anime.</summary>
    public record class SimklSyncRatingItem
    {
        /// <summary>The title. Helps the match when the IDs are ambiguous or missing.</summary>
        public string? Title { get; set; }

        /// <summary>The release year. Helps the match when the IDs are ambiguous or missing.</summary>
        public int? Year { get; set; }

        /// <summary>The item IDs.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The rating (1-10). Not used to remove ratings.</summary>
        public int? Rating { get; set; }

        /// <summary>When the item was rated. If not set, Simkl uses the time of the request.</summary>
        public DateTime? RatedAt { get; set; }
    }
}
