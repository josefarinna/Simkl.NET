namespace SimklNET
{
    /// <summary>
    /// Provides access to the scrobble methods, which report what the user is watching in real time.
    /// <para>
    /// Send one request per player event, never on a timer: play from the start → <see cref="StartAsync" /> with progress 0,
    /// resume → <see cref="StartAsync" />, pause → <see cref="PauseAsync" />, stop or close → <see cref="StopAsync" />,
    /// natural end → <see cref="StopAsync" /> with progress 100, next episode → <see cref="StopAsync" /> and <see cref="StartAsync" />.
    /// Seeking needs no request. A stop at or above 80% (or the minimum progress) marks the item as watched; below it saves a
    /// paused playback, which any device can resume (see <see cref="SimklPlaybackModule.GetSessionsAsync" />).
    /// </para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/scrobble">Simkl API Documentation - Scrobble</see> section.</para>
    /// </summary>
    /// <remarks>
    /// Simkl locks the scrobbles of a user for 20 seconds while a previous one runs: a request in that time fails with a
    /// <see cref="SimklApiBadRequestException" />, whose <see cref="SimklApiException.Error" /> is <c>RATE_LIMIT</c>. It is not a rate limit:
    /// retry shortly.
    /// </remarks>
    public sealed partial class SimklScrobbleModule
    {
        /// <summary>
        /// Starts or resumes the playback of an item, which is shown as "watching now".
        /// <para>It replaces the user's current session and clears the paused playback of the item. It doesn't mark the item as watched.</para>
        /// </summary>
        /// <param name="scrobblePost">The item and the progress.</param>
        /// <param name="minProgress">
        /// The progress in percent (50-100), from which Simkl marks the user's previous, unfinished session as watched. Simkl's default is 80.
        /// Use the same value for all scrobbles.
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklScrobble" />.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown, if <paramref name="minProgress" /> is not between 50 and 100.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if Simkl could not match the item. Don't retry with the same IDs.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post is not valid or has no progress.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/scrobble-start">Simkl API Documentation: Start scrobble</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklScrobble>> StartAsync(SimklScrobblePost scrobblePost, uint? minProgress = null, CancellationToken cancellationToken = default)
            => StartImplAsync(scrobblePost, minProgress, cancellationToken);

        /// <summary>
        /// Pauses the playback of an item: saves the progress as a paused playback, which any device can resume with <see cref="StartAsync" />.
        /// <para>It doesn't mark the item as watched.</para>
        /// </summary>
        /// <param name="scrobblePost">The item and the progress.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklScrobble" />.</returns>
        /// <exception cref="SimklApiNotFoundException">Thrown, if Simkl could not match the item.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post is not valid or has no progress.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/scrobble-pause">Simkl API Documentation: Pause scrobble</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklScrobble>> PauseAsync(SimklScrobblePost scrobblePost, CancellationToken cancellationToken = default)
            => PauseImplAsync(scrobblePost, cancellationToken);

        /// <summary>
        /// Stops the playback of an item.
        /// <para>
        /// At or above the minimum progress, the item is marked as watched (<see cref="SimklScrobbleAction.Scrobble" />);
        /// below it, the progress is saved as a paused playback (<see cref="SimklScrobbleAction.Pause" />).
        /// </para>
        /// </summary>
        /// <param name="scrobblePost">The item and the progress.</param>
        /// <param name="allowRewatch">
        /// Whether an item, which was already watched, is recorded as a new rewatch. Needs a PRO or VIP account; only send it, if the user
        /// asked for it. The result is in <see cref="SimklScrobble.RewatchStatus" />.
        /// </param>
        /// <param name="minProgress">The progress in percent (50-100), from which the item is marked as watched. Simkl's default is 80.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklScrobble" />.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown, if <paramref name="minProgress" /> is not between 50 and 100.</exception>
        /// <exception cref="SimklApiConflictException">
        /// Thrown, if the item was already scrobbled in the last hour. <see cref="SimklApiConflictException.WatchedAt" /> and
        /// <see cref="SimklApiConflictException.ExpiresAt" /> tell when it was watched and when the protection ends: treat it as already watched.
        /// </exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if Simkl could not match the item.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post is not valid or has no progress.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/scrobble-stop">Simkl API Documentation: Stop scrobble</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklScrobble>> StopAsync(SimklScrobblePost scrobblePost, bool? allowRewatch = null, uint? minProgress = null,
            CancellationToken cancellationToken = default)
            => StopImplAsync(scrobblePost, allowRewatch, minProgress, cancellationToken);

        /// <summary>
        /// Checks in an item, for players, which can't report when the playback stops.
        /// <para>
        /// Simkl computes the progress from the runtime and marks the item as watched, when it has passed (this can take up to 2 more minutes).
        /// A later <see cref="StopAsync" /> overrides it.
        /// </para>
        /// </summary>
        /// <param name="scrobblePost">The item. Its progress is ignored.</param>
        /// <param name="allowRewatch">
        /// Whether an item, which was already watched, is recorded as a new rewatch, when the check-in completes. Needs a PRO or VIP account.
        /// </param>
        /// <param name="minProgress">
        /// The progress in percent (50-100), from which Simkl marks the user's previous, unfinished session as watched. Simkl's default is 80.
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklScrobble" />.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown, if <paramref name="minProgress" /> is not between 50 and 100.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if Simkl could not match the item.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post is not valid.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/scrobble-checkin">Simkl API Documentation: Check in</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklScrobble>> CheckinAsync(SimklScrobblePost scrobblePost, bool? allowRewatch = null, uint? minProgress = null,
            CancellationToken cancellationToken = default)
            => CheckinImplAsync(scrobblePost, allowRewatch, minProgress, cancellationToken);

        /// <summary>
        /// Cancels the check-in of an item, before it is marked as watched. It also removes a running or paused playback of the item.
        /// <para>
        /// Send the same item as in <see cref="CheckinAsync" />: a movie, or a show with its episode. Unlike
        /// <see cref="SimklPlaybackModule.RemoveSessionAsync(uint, CancellationToken)" />, it doesn't need the ID of the playback.
        /// </para>
        /// </summary>
        /// <param name="scrobblePost">The item. Its progress is ignored.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklScrobble" />, whose action is <see cref="SimklScrobbleAction.Cancel" />.</returns>
        /// <exception cref="SimklApiConflictException">
        /// Thrown, if the item has no check-in and no running or paused playback (<see cref="SimklApiException.Error" /> is <c>empty</c>).
        /// Nothing changed, so it can be treated as already canceled.
        /// </exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if Simkl could not match the item.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the given post is not valid.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if the given post is null.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/scrobble-cancel">Simkl API Documentation: Cancel a check-in</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklScrobble>> CancelAsync(SimklScrobblePost scrobblePost, CancellationToken cancellationToken = default)
            => CancelImplAsync(scrobblePost, cancellationToken);
    }
}
