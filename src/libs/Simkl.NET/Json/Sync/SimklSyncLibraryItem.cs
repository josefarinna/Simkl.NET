using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An item of the user's library. Which properties are set depends on the requested options.</summary>
    public record class SimklSyncLibraryItem
    {
        /// <summary>When the user added the item to the library.</summary>
        public DateTime? AddedToWatchlistAt { get; set; }

        /// <summary>When the user last watched the item.</summary>
        public DateTime? LastWatchedAt { get; set; }

        /// <summary>When the user rated the item.</summary>
        public DateTime? UserRatedAt { get; set; }

        /// <summary>The user's rating (1-10).</summary>
        public int? UserRating { get; set; }

        /// <summary>The status of the item in the library.</summary>
        public SimklWatchlistStatus? Status { get; set; }

        /// <summary>The last watched episode, e.g. <c>S05E16</c>.</summary>
        public string? LastWatched { get; set; }

        /// <summary>The next episode to watch, e.g. <c>S08E03</c>.</summary>
        public string? NextToWatch { get; set; }

        /// <summary>The number of watched regular episodes.</summary>
        public uint? WatchedEpisodesCount { get; set; }

        /// <summary>The number of regular episodes, including the not aired ones.</summary>
        public uint? TotalEpisodesCount { get; set; }

        /// <summary>The number of not aired episodes.</summary>
        public uint? NotAiredEpisodesCount { get; set; }

        /// <summary>The TV show or anime. Not set for movies.</summary>
        public SimklShow? Show { get; set; }

        /// <summary>The movie. Only set for movies.</summary>
        public SimklMovie? Movie { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The TVDB seasons this anime maps to. Only set with <see cref="SimklAllItemsExtendedInfo.FullAnimeSeasons" />.</summary>
        [JsonPropertyName("mapped_tvdb_seasons")]
        public IReadOnlyList<uint>? MappedTVDBSeasons { get; set; }

        /// <summary>The user's memo. Only set when memos are requested.</summary>
        public SimklMemo? Memo { get; set; }

        /// <summary>Information about the next episode to watch. Only set when requested and the item is being watched.</summary>
        public SimklSyncNextToWatchInfo? NextToWatchInfo { get; set; }

        /// <summary>The watched seasons. Only set with full extended info.</summary>
        public IReadOnlyList<SimklSyncLibrarySeason>? Seasons { get; set; }

        /// <summary>Gets, whether this entry is a rewatch session. Only set when rewatches are requested.</summary>
        public bool? IsRewatch { get; set; }

        /// <summary>The ID of the rewatch session. Only set for rewatch entries.</summary>
        [JsonPropertyName("rewatch_id")]
        public uint? RewatchID { get; set; }

        /// <summary>The status of the rewatch session. Only set for rewatch entries.</summary>
        public SimklRewatchStatus? RewatchStatus { get; set; }
    }
}
