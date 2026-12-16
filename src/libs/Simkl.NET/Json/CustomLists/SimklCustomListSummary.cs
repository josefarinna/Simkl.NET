using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The counts and the last change of a custom list, after its titles were changed.</summary>
    public record class SimklCustomListSummary
    {
        /// <summary>The list ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The counts.</summary>
        public SimklCustomListCounts? Counts { get; set; }

        /// <summary>The last change, in UTC.</summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
