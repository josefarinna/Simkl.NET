namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    [SimklGetRequest("sync/activities", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncActivitiesGetRequest
    {
    }

    [SimklGetRequest("sync/all-items", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncAllItemsGetRequest
    {
        [SimklRequestParameter]
        internal SimklItemType? Type { get; set; }

        [SimklRequestParameter]
        internal SimklWatchlistStatus? Status { get; set; }

        [SimklRequestQuery("date_from")]
        internal DateTime? DateFrom { get; set; }

        [SimklRequestQuery("extended")]
        internal SimklAllItemsExtendedInfo? ExtendedInfo { get; set; }

        [SimklRequestQuery("allow_rewatch")]
        internal string? AllowRewatch { get; set; }

        [SimklRequestQuery("next_watch_info")]
        internal string? NextWatchInfo { get; set; }

        [SimklRequestQuery("episode_watched_at")]
        internal string? EpisodeWatchedAt { get; set; }

        [SimklRequestQuery("episode_tvdb_id")]
        internal string? EpisodeTVDBID { get; set; }

        [SimklRequestQuery("episode_runtime")]
        internal string? EpisodeRuntime { get; set; }

        [SimklRequestQuery("include_all_episodes")]
        internal SimklIncludeAllEpisodes? IncludeAllEpisodes { get; set; }

        [SimklRequestQuery("memos")]
        internal string? Memos { get; set; }

        [SimklRequestQuery("language")]
        internal string? Language { get; set; }

        [SimklRequestQuery("anime_type")]
        internal string? AnimeType { get; set; }
    }

    [SimklGetRequest("sync/ratings", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncRatingsGetRequest
    {
        [SimklRequestParameter]
        internal SimklItemType? Type { get; set; }

        [SimklRequestParameter]
        internal string? Ratings { get; set; }

        [SimklRequestQuery("date_from")]
        internal DateTime? DateFrom { get; set; }
    }

    [SimklGetRequest("sync/playback", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncPlaybackGetRequest
    {
        [SimklRequestParameter]
        internal SimklPlaybackItemType? Type { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }

        [SimklRequestQuery("hide_watched")]
        internal bool? HideWatched { get; set; }

        [SimklRequestQuery("date_from")]
        internal DateTime? DateFrom { get; set; }

        [SimklRequestQuery("date_to")]
        internal DateTime? DateTo { get; set; }
    }

    // -------------------------------------------------------
    // POST Requests
    // -------------------------------------------------------

    [SimklPostRequest("sync/add-to-list", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncAddToListPostRequest
    {
        [SimklRequestPayload]
        internal required SimklSyncAddToListPost SimklSyncAddToListPost { get; set; }
    }

    [SimklPostRequest("sync/history", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncHistoryAddPostRequest
    {
        [SimklRequestPayload]
        internal required SimklSyncHistoryPost SimklSyncHistoryPost { get; set; }

        [SimklRequestQuery("allow_rewatch")]
        internal string? AllowRewatch { get; set; }

        [SimklRequestQuery("skip_auto_watching")]
        internal string? SkipAutoWatching { get; set; }
    }

    [SimklPostRequest("sync/history/remove", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncHistoryRemovePostRequest
    {
        [SimklRequestPayload]
        internal required SimklSyncHistoryPost SimklSyncHistoryPost { get; set; }
    }

    [SimklPostRequest("sync/history/edit-dates", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncHistoryEditDatesPostRequest
    {
        [SimklRequestPayload]
        internal required SimklSyncHistoryPost SimklSyncHistoryPost { get; set; }
    }

    [SimklPostRequest("sync/history/edit-memos", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncHistoryEditMemosPostRequest
    {
        [SimklRequestPayload]
        internal required SimklSyncMemosPost SimklSyncMemosPost { get; set; }
    }

    [SimklPostRequest("sync/ratings", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncRatingsAddPostRequest
    {
        [SimklRequestPayload]
        internal required SimklSyncRatingsPost SimklSyncRatingsPost { get; set; }
    }

    [SimklPostRequest("sync/ratings/remove", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncRatingsRemovePostRequest
    {
        [SimklRequestPayload]
        internal required SimklSyncRatingsPost SimklSyncRatingsPost { get; set; }
    }

    [SimklPostRequest("sync/watched", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncWatchedPostRequest
    {
        [SimklRequestPayload]
        internal required IList<SimklSyncWatchedLookupItem> SimklSyncWatchedLookupItems { get; set; }

        // Without a query name, the enum builds the query itself, which joins combined flags.
        [SimklRequestQuery]
        internal SimklWatchedExtendedInfo? ExtendedInfo { get; set; }
    }

    // -------------------------------------------------------
    // DELETE Requests
    // -------------------------------------------------------

    [SimklDeleteRequest("sync/playback", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SyncPlaybackDeleteRequest
    {
        [SimklRequestParameter]
        internal required uint PlaybackID { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.Playback;

        internal override string ObjectID => PlaybackID.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
