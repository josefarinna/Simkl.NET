namespace SimklNET
{
    /// <summary>
    /// Provides access to the user's library: last activities, items, history, ratings, memos, watched status and paused playbacks.
    /// <para>All methods require an authorization. See <see cref="SimklClient.Authorization" />.</para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/sync">Simkl API Documentation - Sync</see> section.</para>
    /// </summary>
    public sealed partial class SimklSyncModule
    {
        /// <summary>
        /// Gets the last activity timestamps of the user's library.
        /// <para>Call it first in every sync, and only fetch the parts of the library whose timestamp changed.</para>
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncActivities" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-activities">Simkl API Documentation: Get last activities</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncActivities>> GetActivitiesAsync(CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncActivities>(_context, new SyncActivitiesGetRequest(), cancellationToken);

        /// <summary>Gets the items of the user's library.</summary>
        /// <param name="type">Only items of this type. If not set, all types are returned.</param>
        /// <param name="status">Only items with this status. Requires <paramref name="type" />.</param>
        /// <param name="dateFrom">Only items changed after this time. Pass the matching timestamp of <see cref="GetActivitiesAsync(CancellationToken)" />.</param>
        /// <param name="extendedInfo">The amount of data returned for each item.</param>
        /// <param name="allowRewatch">Whether rewatch sessions are returned as separate entries.</param>
        /// <param name="includeNextWatchInfo">Whether information about the next episode to watch is returned.</param>
        /// <param name="includeEpisodeWatchedAt">Whether the watch date of each episode is returned.</param>
        /// <param name="includeEpisodeTVDBIDs">Whether the TVDB ID of each episode is returned.</param>
        /// <param name="includeEpisodeRuntime">Whether the runtime of each episode is returned.</param>
        /// <param name="includeAllEpisodes">Which episodes are returned for completed items.</param>
        /// <param name="includeMemos">Whether the user's memos are returned.</param>
        /// <param name="useEnglishTitles">Whether English titles are returned, instead of the titles in the user's profile language.</param>
        /// <param name="onlyAnimeMovies">Whether only anime movies are returned for anime.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncAllItems" />.</returns>
        /// <exception cref="ArgumentException">Thrown, if <paramref name="status" /> is set without <paramref name="type" />.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-all-items">Simkl API Documentation: Get all items</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncAllItems>> GetAllItemsAsync(SimklItemType? type = null, SimklWatchlistStatus? status = null,
            DateTime? dateFrom = null, SimklAllItemsExtendedInfo? extendedInfo = null, bool? allowRewatch = null, bool? includeNextWatchInfo = null,
            bool? includeEpisodeWatchedAt = null, bool? includeEpisodeTVDBIDs = null, bool? includeEpisodeRuntime = null,
            SimklIncludeAllEpisodes? includeAllEpisodes = null, bool? includeMemos = null, bool? useEnglishTitles = null, bool? onlyAnimeMovies = null,
            CancellationToken cancellationToken = default)
            => GetAllItemsImplAsync(type, status, dateFrom, extendedInfo, allowRewatch, includeNextWatchInfo, includeEpisodeWatchedAt,
                includeEpisodeTVDBIDs, includeEpisodeRuntime, includeAllEpisodes, includeMemos, useEnglishTitles, onlyAnimeMovies, cancellationToken);

        /// <summary>Moves items to a list of the user's library.</summary>
        /// <param name="addToListPost">The items and the target list.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncAddToListResponse" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post contains no items.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/add-to-list">Simkl API Documentation: Add to watchlist</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncAddToListResponse>> AddToListAsync(SimklSyncAddToListPost addToListPost, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncAddToListResponse>(_context,
                new SyncAddToListPostRequest { SimklSyncAddToListPost = addToListPost }, cancellationToken);

        /// <summary>Adds items to the user's history, marking them as watched.</summary>
        /// <param name="historyPost">The items.</param>
        /// <param name="allowRewatch">Whether already watched items are logged as a new rewatch session. Needs a PRO or VIP account.</param>
        /// <param name="skipAutoWatching">Whether shows with watched episodes are not moved to "watching" automatically.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncAddedResponse" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post contains no items.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/add-to-history">Simkl API Documentation: Add to history</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncAddedResponse>> AddToHistoryAsync(SimklSyncHistoryPost historyPost, bool? allowRewatch = null,
            bool? skipAutoWatching = null, CancellationToken cancellationToken = default)
            => AddToHistoryImplAsync(historyPost, allowRewatch, skipAutoWatching, cancellationToken);

        /// <summary>
        /// Removes items from the user's history.
        /// <para>Items without seasons and episodes are removed from the library; with <see cref="SimklSyncHistoryItem.RewatchID" />, only that rewatch session is removed.</para>
        /// </summary>
        /// <param name="historyPost">The items.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncDeletedResponse" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post contains no items.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/remove-from-history">Simkl API Documentation: Remove from history</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncDeletedResponse>> RemoveFromHistoryAsync(SimklSyncHistoryPost historyPost, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncDeletedResponse>(_context,
                new SyncHistoryRemovePostRequest { SimklSyncHistoryPost = historyPost }, cancellationToken);

        /// <summary>
        /// Edits the watch dates and the dates when items were added to the library. Nothing is marked as watched.
        /// </summary>
        /// <param name="historyPost">The items with the new dates.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncEditDatesResponse" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post contains no items.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/edit-history-dates">Simkl API Documentation: Edit watch dates</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncEditDatesResponse>> EditHistoryDatesAsync(SimklSyncHistoryPost historyPost, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncEditDatesResponse>(_context,
                new SyncHistoryEditDatesPostRequest { SimklSyncHistoryPost = historyPost }, cancellationToken);

        /// <summary>Sets or clears the memos of items in the user's library.</summary>
        /// <param name="memosPost">The items with their new memos.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncEditMemosResponse" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post contains no items.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/edit-memos">Simkl API Documentation: Edit memos</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncEditMemosResponse>> EditHistoryMemosAsync(SimklSyncMemosPost memosPost, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncEditMemosResponse>(_context,
                new SyncHistoryEditMemosPostRequest { SimklSyncMemosPost = memosPost }, cancellationToken);

        /// <summary>Gets the rated items of the user's library.</summary>
        /// <param name="type">Only items of this type. If not set, all rated items of the library are returned.</param>
        /// <param name="ratings">Only items with these ratings (1-10). Requires <paramref name="type" />. If not set, all ratings are returned.</param>
        /// <param name="dateFrom">Only items changed after this time.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncAllItems" />.</returns>
        /// <exception cref="ArgumentException">Thrown, if <paramref name="ratings" /> is set without <paramref name="type" />.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown, if a rating is not between 1 and 10.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-user-ratings">Simkl API Documentation: Get user ratings</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncAllItems>> GetRatingsAsync(SimklItemType? type = null, IEnumerable<int>? ratings = null, DateTime? dateFrom = null,
            CancellationToken cancellationToken = default)
            => GetRatingsImplAsync(type, ratings, dateFrom, cancellationToken);

        /// <summary>Adds or updates ratings.</summary>
        /// <param name="ratingsPost">The items with their ratings (1-10).</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncAddedResponse" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post contains no items, or a rating is not between 1 and 10.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/add-ratings">Simkl API Documentation: Add ratings</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncAddedResponse>> AddRatingsAsync(SimklSyncRatingsPost ratingsPost, CancellationToken cancellationToken = default)
            => AddRatingsImplAsync(ratingsPost, cancellationToken);

        /// <summary>Removes ratings. The rating of each item is ignored.</summary>
        /// <param name="ratingsPost">The items.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncDeletedResponse" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post contains no items.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/remove-ratings">Simkl API Documentation: Remove ratings</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncDeletedResponse>> RemoveRatingsAsync(SimklSyncRatingsPost ratingsPost, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncDeletedResponse>(_context,
                new SyncRatingsRemovePostRequest { SimklSyncRatingsPost = ratingsPost }, cancellationToken);

        /// <summary>Looks up whether the user watched the given items. The results are in the order of the given items.</summary>
        /// <param name="items">The items to look up.</param>
        /// <param name="extendedInfo">The additional episode data returned for shows and anime.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with a <see cref="SimklSyncWatchedItem" /> for each given item.</returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="items" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if <paramref name="items" /> is empty.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-watched">Simkl API Documentation: Look up watched status</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklSyncWatchedItem>> GetWatchedAsync(IEnumerable<SimklSyncWatchedLookupItem> items,
            SimklWatchedExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
            => GetWatchedImplAsync(items, extendedInfo, cancellationToken);

        /// <summary>Gets the user's paused playback sessions.</summary>
        /// <param name="type">Only sessions of this type. If not set, sessions of all types are returned.</param>
        /// <param name="limit">The maximum number of sessions.</param>
        /// <param name="hideWatched">Whether sessions of already watched items are hidden. Simkl hides them by default.</param>
        /// <param name="dateFrom">Only sessions paused after this time.</param>
        /// <param name="dateTo">Only sessions paused before this time.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklPlaybackSession" />s.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-playback-sessions-all">Simkl API Documentation: Get paused playback (all types)</see></para>
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-playback-sessions">Simkl API Documentation: Get paused playback (one type)</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklPlaybackSession>> GetPlaybackAsync(SimklPlaybackItemType? type = null, uint? limit = null, bool? hideWatched = null,
            DateTime? dateFrom = null, DateTime? dateTo = null, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteListRequestAsync<SimklPlaybackSession>(_context, new SyncPlaybackGetRequest
            {
                Type = type,
                Limit = limit,
                HideWatched = hideWatched,
                DateFrom = dateFrom,
                DateTo = dateTo
            }, cancellationToken);

        /// <summary>Removes a paused playback session.</summary>
        /// <param name="playbackID">The ID of the playback session. See <see cref="SimklPlaybackSession.ID" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse" />.</returns>
        /// <exception cref="SimklApiNotFoundException">Thrown, if no playback session with the given ID exists.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given ID is zero.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/delete-playback">Simkl API Documentation: Delete playback</see></para>
        /// </remarks>
        public Task<SimklResponse> RemovePlaybackAsync(uint playbackID, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteNoContentRequestAsync(_context, new SyncPlaybackDeleteRequest { PlaybackID = playbackID }, cancellationToken);
    }
}
