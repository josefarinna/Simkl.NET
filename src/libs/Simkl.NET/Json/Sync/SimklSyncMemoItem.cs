using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An item of the user's library, whose memo is set.</summary>
    public record class SimklSyncMemoItem
    {
        /// <summary>The title. Helps the match when the IDs are ambiguous.</summary>
        public string? Title { get; set; }

        /// <summary>The release year. Helps the match when the IDs are ambiguous.</summary>
        public int? Year { get; set; }

        /// <summary>The item IDs.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The new memo. An empty text clears the memo.</summary>
        public SimklMemo? Memo { get; set; }
    }
}
