using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The resulting state of a written item.</summary>
    public record class SimklSyncStatusResult
    {
        /// <summary>The resulting list of the item.</summary>
        public SimklWatchlistStatus? Status { get; set; }

        /// <summary>The Simkl media type of the item.</summary>
        public SimklMediaType? SimklType { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The rewatch session this write landed in. Only set for rewatch writes.</summary>
        [JsonPropertyName("rewatch_id")]
        public uint? RewatchID { get; set; }

        /// <summary>The state of the rewatch session after this write. Only set for rewatch writes.</summary>
        public SimklRewatchStatus? RewatchStatus { get; set; }
    }
}
