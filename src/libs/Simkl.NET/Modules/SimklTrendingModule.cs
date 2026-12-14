namespace SimklNET
{
    /// <summary>
    /// Provides access to the trending movies, TV shows and anime, the trending lists by genre and the latest DVD and digital releases.
    /// <para>
    /// The lists are static files on Simkl's CDN (<c>data.simkl.in</c>): they need no authorization, do not count against any rate limit,
    /// and are cached for up to one hour. Today's lists are regenerated every hour, the others once a day.
    /// </para>
    /// <para>Simkl requires an attribution ("Trending on Simkl") wherever the data is shown.</para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/trending">Simkl API Documentation - Trending</see> section.</para>
    /// </summary>
    public sealed partial class SimklTrendingModule
    {
        /// <summary>Gets the trending movies, TV shows and anime of a period in one response.</summary>
        /// <param name="period">The time period.</param>
        /// <param name="size">The number of items of each type.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklTrending" /> lists.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="period" /> or <paramref name="size" /> is unspecified.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/trending">Simkl API Documentation: Trending</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklTrending>> GetTrendingAsync(SimklTrendingPeriod period, SimklTrendingSize size = SimklTrendingSize.Top100,
            CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklTrending>(_context, new TrendingGetRequest
            {
                Period = period,
                Size = size
            }, cancellationToken);

        /// <summary>Gets the trending items of one type in a period, sorted by rank.</summary>
        /// <param name="type">The type of the items.</param>
        /// <param name="period">The time period.</param>
        /// <param name="size">The number of items.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the trending <see cref="SimklCatalogItem" />s.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="type" />, <paramref name="period" /> or <paramref name="size" /> is unspecified.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/trending">Simkl API Documentation: Trending</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklCatalogItem>> GetTrendingItemsAsync(SimklMediaType type, SimklTrendingPeriod period,
            SimklTrendingSize size = SimklTrendingSize.Top100, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteListRequestAsync<SimklCatalogItem>(_context, new TrendingItemsGetRequest
            {
                Type = type,
                Period = period,
                Size = size
            }, cancellationToken);

        /// <summary>Gets the genres with a trending list of this month, sorted by name.</summary>
        /// <param name="type">The type of the items.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklTrendingGenre" />s.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="type" /> is unspecified.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para>The genres include adult genres (<c>erotica</c>, <c>hentai</c>), which general-audience apps should skip.</para>
        /// <para><see href="https://api.simkl.org/api-reference/trending">Simkl API Documentation: Trending</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklTrendingGenre>> GetGenresAsync(SimklMediaType type, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteListRequestAsync<SimklTrendingGenre>(_context, new TrendingGenresGetRequest { Type = type }, cancellationToken);

        /// <summary>Gets the trending items of one type and genre this month, up to 500, sorted by the number of watchers.</summary>
        /// <param name="type">The type of the items.</param>
        /// <param name="genre">The genre slug. Take it from <see cref="GetGenresAsync(SimklMediaType, CancellationToken)" />, as the slugs differ between the types.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the trending <see cref="SimklCatalogItem" />s.</returns>
        /// <exception cref="SimklApiNotFoundException">Thrown, if there is no trending list for the given genre.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">
        /// Thrown, if <paramref name="type" /> is unspecified, or <paramref name="genre" /> is null, empty or contains spaces.
        /// </exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/trending">Simkl API Documentation: Trending</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklCatalogItem>> GetTrendingByGenreAsync(SimklMediaType type, string genre, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteListRequestAsync<SimklCatalogItem>(_context, new TrendingGenreItemsGetRequest
            {
                Type = type,
                Genre = genre
            }, cancellationToken);

        /// <summary>Gets the movies with the latest DVD and digital releases.</summary>
        /// <param name="size">The number of movies.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklCatalogItem" />s.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="size" /> is unspecified.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/trending">Simkl API Documentation: Trending</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklCatalogItem>> GetDVDReleasesAsync(SimklTrendingSize size = SimklTrendingSize.Top100,
            CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteListRequestAsync<SimklCatalogItem>(_context, new TrendingDVDReleasesGetRequest { Size = size }, cancellationToken);
    }
}
