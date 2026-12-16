namespace SimklNET
{
    /// <summary>
    /// Provides access to the catalog items whose metadata changed recently.
    /// <para>This module contains the method of the <see href="https://api.simkl.org/api-reference/simkl/get-changes">Simkl API Documentation - Changes</see> section.</para>
    /// </summary>
    public sealed partial class SimklChangesModule
    {
        /// <summary>
        /// Gets the Simkl IDs of the movies, TV shows and anime whose metadata changed (new episodes, release status, posters, runtime, overview...).
        /// <para>
        /// Use them to refresh the details of the titles in the user's lists: intersect them with the active items of the user and get only those again.
        /// Call it at most once a day per user, on a user event (app start, manual refresh), with the date of the last call; never on a background timer.
        /// </para>
        /// </summary>
        /// <param name="dateFrom">
        /// The date from which the changes are returned. Simkl's default is 14 days ago, and older dates are treated as 14 days ago.
        /// A future date returns no changes.
        /// </param>
        /// <param name="types">The types of the items. Simkl's default is <see cref="SimklChangesType.Movies" />, <see cref="SimklChangesType.Shows" /> and <see cref="SimklChangesType.Anime" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklChanges" />. Items changed in the last 5 minutes are not included,
        /// and a response has at most 50,000 IDs: narrow wide ranges with <paramref name="types" />.
        /// </returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-changes">Simkl API Documentation: Recently changed catalog items</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklChanges>> GetChangesAsync(DateTime? dateFrom = null, SimklChangesType? types = null,
            CancellationToken cancellationToken = default)
            => GetChangesImplAsync(dateFrom, types, cancellationToken);
    }
}
