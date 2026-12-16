namespace SimklNET
{
    /// <summary>
    /// Provides access to the settings, statistics and recently watched title of the users.
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/users">Simkl API Documentation - Users</see> section.</para>
    /// </summary>
    public sealed partial class SimklUsersModule
    {
        /// <summary>
        /// Gets the profile, account and preferences of the authorized user.
        /// <para>
        /// The settings rarely change: cache them, and get them again only when <see cref="SimklSyncActivities.Settings" /> of
        /// <see cref="SimklSyncModule.GetActivitiesAsync" /> changes.
        /// </para>
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklUserSettings" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-user-settings">Simkl API Documentation: Get user settings</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklUserSettings>> GetSettingsAsync(CancellationToken cancellationToken = default)
            => GetSettingsImplAsync(cancellationToken);

        /// <summary>
        /// Gets the watch statistics of a user: the watched time and the number of movies, TV shows, anime and episodes in each list.
        /// <para>
        /// The statistics are computed on each request, which makes it the most expensive request of the Simkl API: only get them, when the user asks
        /// for them, never on launch, by polling or in bulk. Simkl returns zeros for a user ID, which doesn't exist.
        /// </para>
        /// </summary>
        /// <param name="userID">The user ID. For the authorized user, use <see cref="SimklUserAccount.ID" /> of <see cref="GetSettingsAsync" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklUserStats" />.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="userID" /> is zero.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if Simkl rejects the user ID.</exception>
        /// <exception cref="SimklApiException">
        /// Thrown, if the request fails, e.g. with a <see cref="SimklApiForbiddenException" /> for a private profile of another user.
        /// </exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-user-stats">Simkl API Documentation: Get user stats</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklUserStats>> GetStatsAsync(uint userID, CancellationToken cancellationToken = default)
            => GetStatsImplAsync(userID, cancellationToken);

        /// <summary>
        /// Gets the title, which a user watched last, as shown in the background of the user's profile.
        /// <para>The poster and fanart are paths on the Simkl image server, which <see cref="SimklUserRecentlyWatched.Poster" /> and <see cref="SimklUserRecentlyWatched.Fanart" /> describe.</para>
        /// </summary>
        /// <param name="userID">The user ID. For the authorized user, use <see cref="SimklUserAccount.ID" /> of <see cref="GetSettingsAsync" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklUserRecentlyWatched" />,
        /// or without a value, if the user doesn't exist or has no watched title.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="userID" /> is zero.</exception>
        /// <exception cref="SimklApiNotFoundException">Thrown, if Simkl rejects the user ID, e.g. for a private profile.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-recently-watched-image">Simkl API Documentation: Get the recently watched background</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklUserRecentlyWatched>> GetRecentlyWatchedAsync(uint userID, CancellationToken cancellationToken = default)
            => GetRecentlyWatchedImplAsync(userID, cancellationToken);
    }
}
