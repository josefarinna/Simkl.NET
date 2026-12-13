using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An item, which is moved to a list of the user's library.</summary>
    public record class SimklSyncListItem
    {
        /// <summary>The title. Helps the match when the IDs are ambiguous or missing.</summary>
        public string? Title { get; set; }

        /// <summary>The release year. Helps the match when the IDs are ambiguous or missing.</summary>
        public int? Year { get; set; }

        /// <summary>The target list of this item. Overrides the target list of the request.</summary>
        public SimklWatchlistStatus? To { get; set; }

        /// <summary>The item IDs.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The item type. Only set in responses.</summary>
        public SimklItemType? Type { get; set; }

        /// <summary>The anime type, if the item is an anime. Only set in responses.</summary>
        public SimklAnimeType? AnimeType { get; set; }
    }
}
