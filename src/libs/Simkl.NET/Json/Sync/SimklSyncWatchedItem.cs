using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The watched status of a looked up item. The identifiers of the request are echoed.</summary>
    public record class SimklSyncWatchedItem : SimklSyncWatchedLookupItem
    {
        /// <summary>Whether the user watched the item, or whether it could not be matched.</summary>
        [JsonConverter(typeof(SimklWatchedResultJsonConverter))]
        public SimklWatchedResult? Result { get; set; }

        /// <summary>The canonical Simkl ID of the matched item. Not set, if the item could not be matched.</summary>
        [JsonPropertyName("simkl")]
        public uint? SimklID { get; set; }

        /// <summary>The list of the item in the user's library. Null, if it is in no list.</summary>
        public SimklWatchlistStatus? List { get; set; }

        /// <summary>When the user last watched the item.</summary>
        public DateTime? LastWatchedAt { get; set; }

        /// <summary>The number of episodes. Only set with counters or episodes.</summary>
        public uint? EpisodesTotal { get; set; }

        /// <summary>The number of aired episodes. Only set with counters or episodes.</summary>
        public uint? EpisodesAired { get; set; }

        /// <summary>The number of not yet aired episodes. Only set with counters or episodes.</summary>
        public uint? EpisodesToBeAired { get; set; }

        /// <summary>The number of watched episodes. Only set with counters or episodes.</summary>
        public uint? EpisodesWatched { get; set; }

        /// <summary>The seasons. Only set with counters or episodes.</summary>
        public IReadOnlyList<SimklSyncWatchedSeason>? Seasons { get; set; }
    }
}
