using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A movie, TV show or anime of a history request.</summary>
    public record class SimklSyncHistoryItem
    {
        /// <summary>The title. Helps the match when the IDs are ambiguous or missing.</summary>
        public string? Title { get; set; }

        /// <summary>The release year. Helps the match when the IDs are ambiguous or missing.</summary>
        public int? Year { get; set; }

        /// <summary>The item IDs.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>When the item was watched. If not set, Simkl uses the time of the request.</summary>
        public DateTime? WatchedAt { get; set; }

        /// <summary>When the item was added to the library.</summary>
        public DateTime? AddedAt { get; set; }

        /// <summary>The list the item is moved to.</summary>
        public SimklWatchlistStatus? Status { get; set; }

        /// <summary>The user's rating (1-10).</summary>
        public int? Rating { get; set; }

        /// <summary>The user's memo.</summary>
        public SimklMemo? Memo { get; set; }

        /// <summary>Gets or sets, whether this item is logged as a rewatch. Needs rewatches to be allowed and a PRO or VIP account.</summary>
        public bool? IsRewatch { get; set; }

        /// <summary>The ID of the rewatch session, to add to, remove from or edit.</summary>
        [JsonPropertyName("rewatch_id")]
        public uint? RewatchID { get; set; }

        /// <summary>The state of the rewatch session.</summary>
        public SimklRewatchStatus? RewatchStatus { get; set; }

        /// <summary>The seasons with their episodes. Not used for movies.</summary>
        public IList<SimklSyncSeason>? Seasons { get; set; }

        /// <summary>The episodes. Shorthand for season 1 (or the sequential numbering of anime). Not used for movies.</summary>
        public IList<SimklSyncEpisode>? Episodes { get; set; }

        /// <summary>Gets or sets, whether the season and episode numbers are TVDB numbers. Only for anime.</summary>
        [JsonPropertyName("use_tvdb_anime_seasons")]
        public bool? UseTVDBAnimeSeasons { get; set; }

        /// <summary>
        /// Gets or sets, whether the season and episode numbers are TMDB numbers, to add, remove or edit the watch dates of TMDB episodes.
        /// <para>
        /// Read them back with <see cref="SimklAllItemsExtendedInfo.FullSeasonsTMDB" /> in <see cref="SimklSyncModule.GetAllItemsAsync" />.
        /// </para>
        /// <para>
        /// A show named by a TMDB show of its <see cref="SimklExternalIDs.TMDB" /> (in <see cref="SimklIDs.TMDB" />) is always read with
        /// that TMDB show's numbers, with or without this flag: TMDB show <c>74321</c> season 3 episode 18 is Will &amp; Grace season 11 episode 18.
        /// </para>
        /// </summary>
        [JsonPropertyName("use_tmdb_seasons")]
        public bool? UseTMDBSeasons { get; set; }
    }
}
