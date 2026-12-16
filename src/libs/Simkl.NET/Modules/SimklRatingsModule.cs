namespace SimklNET
{
    /// <summary>
    /// Provides access to the community ratings of the titles in the user's lists.
    /// <para>
    /// The user's own ratings are in <see cref="SimklSyncModule" />: <see cref="SimklSyncModule.GetRatingsAsync" />, or the user rating of the items
    /// of <see cref="SimklSyncModule.GetAllItemsAsync" />. The ratings of a single title are in its details.
    /// </para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/ratings">Simkl API Documentation - Ratings</see> section.</para>
    /// </summary>
    public sealed partial class SimklRatingsModule
    {
        /// <summary>Gets the Simkl, IMDB and MyAnimeList ratings of the titles in the user's lists.</summary>
        /// <param name="type">The type of the titles. <see cref="SimklRatingsType.All" /> returns movies, TV shows and anime, with their types.</param>
        /// <param name="statuses">
        /// The lists of the titles: <see cref="SimklWatchlistStatus.Watching" />, <see cref="SimklWatchlistStatus.PlanToWatch" />,
        /// <see cref="SimklWatchlistStatus.Completed" />, <see cref="SimklWatchlistStatus.Hold" /> or <see cref="SimklWatchlistStatus.Dropped" />.
        /// If null or empty, the titles of all lists are returned. Movies are never watching or on hold.
        /// </param>
        /// <param name="fields">
        /// The data returned with the Simkl IDs. Simkl's default is <see cref="SimklRatingsFields.Simkl" />.
        /// The requested data replaces the default: combine <see cref="SimklRatingsFields.Simkl" /> with the other values to keep the Simkl rating.
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklWatchlistRatings" />. It is empty, if no title matches.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="type" /> is <see cref="SimklRatingsType.Unspecified" />.</exception>
        /// <exception cref="ArgumentException">Thrown, if <paramref name="statuses" /> contains another status.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-watchlist-ratings">Simkl API Documentation: Community ratings for items in the user's watchlist</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklWatchlistRatings>> GetWatchlistRatingsAsync(SimklRatingsType type,
            IEnumerable<SimklWatchlistStatus>? statuses = null, SimklRatingsFields? fields = null, CancellationToken cancellationToken = default)
            => GetWatchlistRatingsImplAsync(type, statuses, fields, cancellationToken);
    }
}
