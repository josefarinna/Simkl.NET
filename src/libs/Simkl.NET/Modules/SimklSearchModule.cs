namespace SimklNET
{
    /// <summary>
    /// Provides access to the search methods: by text, by ID, by file name and random picks.
    /// <para>
    /// Prefer IDs over text: when you have any ID, use <see cref="SearchByIDAsync" /> or <see cref="SimklRedirectModule.ResolveAsync" />,
    /// and cache the found Simkl IDs instead of searching the same items again.
    /// </para>
    /// <para>All methods require an authorization. See <see cref="SimklClient.Authorization" />.</para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/search">Simkl API Documentation - Search</see> section.</para>
    /// </summary>
    public sealed partial class SimklSearchModule
    {
        /// <summary>Searches movies, TV shows and anime by their titles, including alternative titles.</summary>
        /// <param name="query">The search text. Required.</param>
        /// <param name="type">The type of the items. Defaults to <see cref="SimklSearchType.All" />.</param>
        /// <param name="extendedInfo">
        /// Whether the results have the extended info: all titles, URL, episode count, rank, status and ratings.
        /// </param>
        /// <param name="sort">
        /// The order of the results. Simkl's default is <see cref="SimklSearchSortOrder.Relevance" />.
        /// <see cref="SimklSearchSortOrder.LastAirDate" /> is not supported by movie searches,
        /// and <see cref="SimklSearchSortOrder.Rank" /> not with <see cref="SimklSearchType.All" />: Simkl answers them with status 400.
        /// </param>
        /// <param name="page">The page (1-20). Simkl's default is 1.</param>
        /// <param name="limit">The number of results per page (1-50). Simkl's default is 10.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklPagedResponse{TResponseContentType}" /> with the <see cref="SimklSearchResult" />s. It is empty without a match.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="query" /> is null, empty or whitespace, or <paramref name="type" /> is unspecified.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para>
        /// If <paramref name="query" /> is a number, Simkl can add an unrelated item as the first result, which can have another type
        /// and is not counted by <paramref name="limit" />.
        /// </para>
        /// <para><see href="https://api.simkl.org/api-reference/simkl/search-by-text">Simkl API Documentation: Search by text</see></para>
        /// </remarks>
        public Task<SimklPagedResponse<SimklSearchResult>> SearchByTextAsync(string query, SimklSearchType type = SimklSearchType.All,
            bool? extendedInfo = null, SimklSearchSortOrder? sort = null, uint? page = null, uint? limit = null,
            CancellationToken cancellationToken = default)
            => SearchByTextImplAsync(query, type, extendedInfo, sort, page, limit, cancellationToken);

        /// <summary>Finds a movie, TV show or anime by any of its IDs (Simkl, IMDB, TMDB, TVDB, MAL, AniList, ...) or by its exact title.</summary>
        /// <param name="parameters">The IDs or the title of the item.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the found <see cref="SimklSearchIDResult" />. It is empty without a match.</returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="parameters" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if <paramref name="parameters" /> has neither an ID nor the title.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required. Send these requests one after the other, not in parallel loops, which hit the rate limits.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/search-by-id">Simkl API Documentation: Find by external ID</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklSearchIDResult>> SearchByIDAsync(SimklSearchIDParameters parameters, CancellationToken cancellationToken = default)
            => SearchByIDImplAsync(parameters, cancellationToken);

        /// <summary>Recognizes the movie, TV show or episode of a file name, like <c>Dexter.S01E02.720p.HDTV.mkv</c>.</summary>
        /// <param name="filePost">The file name.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSearchFileResult" />. It has no content without a match.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="filePost" /> is null.</exception>
        /// <exception cref="SimklPostValidationException">Thrown, if the file name is not set, or the part is zero.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required, with the <see cref="SimklAccessScope.ReadWrite" /> scope.
        /// Use it for the files a player opens, not to scan whole libraries: Simkl throttles that.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/search-by-file">Simkl API Documentation: Find by file name</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSearchFileResult>> SearchByFileAsync(SimklSearchFilePost filePost, CancellationToken cancellationToken = default)
            => SearchByFileImplAsync(filePost, cancellationToken);

        /// <summary>Picks random movies, TV shows or anime, optionally filtered by service, type, genres, country, years, ratings and rank.</summary>
        /// <param name="parameters">The filters. Without filters, Simkl picks from its whole catalog.</param>
        /// <param name="limit">The number of items (1-50). Defaults to 1.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklRandomItem" />s. It is empty, if no item matches the filters.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown, if <paramref name="limit" /> is not between 1 and 50, or a rating is above 10.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/search-random">Simkl API Documentation: Random pick</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklRandomItem>> GetRandomAsync(SimklRandomParameters? parameters = null, uint limit = 1,
            CancellationToken cancellationToken = default)
            => GetRandomImplAsync(parameters, limit, cancellationToken);
    }
}
