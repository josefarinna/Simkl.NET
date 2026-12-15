namespace SimklNET
{
    /// <summary>
    /// Provides access to the user's paused playback sessions, which any device can resume ("Continue Watching").
    /// <para>
    /// A playback session is a saved pause point, not watch history. <see cref="SimklScrobbleModule.PauseAsync" /> creates it at any progress,
    /// and <see cref="SimklScrobbleModule.StopAsync" /> below the watched threshold (80% by default). Simkl keeps one session per item: a new
    /// pause replaces the previous one. Sessions expire after 7 days (Free), 30 days (PRO) or 90 days (VIP).
    /// </para>
    /// <para>
    /// To sync them across devices, check <see cref="SimklSyncMediaActivities.Playback" /> of <see cref="SimklSyncModule.GetActivitiesAsync" />
    /// and only fetch the sessions again when it changed.
    /// </para>
    /// <para>All methods require an authorization. See <see cref="SimklClient.Authorization" />.</para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/playback">Simkl API Documentation - Playback</see> section.</para>
    /// </summary>
    public sealed partial class SimklPlaybackModule
    {
        /// <summary>Gets the user's paused playback sessions.</summary>
        /// <param name="type">Only sessions of this type. If not set, sessions of all types are returned.</param>
        /// <param name="dateFrom">Only sessions paused at or after this time.</param>
        /// <param name="dateTo">Only sessions paused before this time.</param>
        /// <param name="hideWatched">
        /// Whether the sessions of items that were watched after the pause are hidden. Simkl hides them by default.
        /// Sessions of rewatches are always returned.
        /// </param>
        /// <param name="limit">The maximum number of sessions (1-10000). Simkl's default is 10000.</param>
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
        public Task<SimklListResponse<SimklPlaybackSession>> GetSessionsAsync(SimklPlaybackItemType? type = null, DateTime? dateFrom = null, DateTime? dateTo = null,
            bool? hideWatched = null, uint? limit = null, CancellationToken cancellationToken = default)
            => GetSessionsImplAsync(type, dateFrom, dateTo, hideWatched, limit, cancellationToken);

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
        public Task<SimklResponse> RemoveSessionAsync(uint playbackID, CancellationToken cancellationToken = default)
            => RemoveSessionImplAsync(playbackID, cancellationToken);
    }
}
