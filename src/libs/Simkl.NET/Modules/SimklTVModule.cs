namespace SimklNET
{
    /// <summary>
    /// Provides access to the details and episodes of TV shows, and to the airing, premiering, top-rated and filtered TV shows.
    /// <para>
    /// If you only have an external ID (IMDB, TMDB, TVDB), get the Simkl ID with <see cref="SimklRedirectModule.ResolveAsync" /> first.
    /// </para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/tv">Simkl API Documentation - TV</see> section.</para>
    /// </summary>
    public sealed partial class SimklTVModule
    {
        /// <summary>
        /// Gets the full details of a TV show: overview, status, schedule, ratings, images, IDs, trailers, recommendations and similar titles.
        /// </summary>
        /// <param name="showID">The Simkl ID of the TV show.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklShowDetails" />,
        /// or without a value, if no TV show has the ID.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="showID" /> is zero.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-tv-show">Simkl API Documentation: Get TV show details</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklShowDetails>> GetShowAsync(uint showID, CancellationToken cancellationToken = default)
            => GetShowImplAsync(showID, cancellationToken);

        /// <summary>Gets all episodes of a TV show, ordered by season and episode, with the specials (season 0) at the end.</summary>
        /// <param name="showID">The Simkl ID of the TV show.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklEpisode" />s. It is empty, if no TV show has the ID.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="showID" /> is zero.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-tv-episodes">Simkl API Documentation: List episodes for a TV show</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklEpisode>> GetEpisodesAsync(uint showID, CancellationToken cancellationToken = default)
            => GetEpisodesImplAsync(showID, cancellationToken);

        /// <summary>
        /// Gets the TV shows with an episode, which airs on a day.
        /// <para>
        /// Simkl doesn't cache this request: for widgets, home screens or anything, which is loaded on launch or by a timer,
        /// use <see cref="SimklCalendarModule.GetCalendarAsync" /> instead.
        /// </para>
        /// </summary>
        /// <param name="date">The day. Its time and time zone are ignored. Simkl's default is today.</param>
        /// <param name="sort">The order of the TV shows. Simkl's default is <see cref="SimklAiringSortOrder.Time" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklAiringItem" />s.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-tv-airing">Simkl API Documentation: TV shows airing today, tomorrow, or on a specific date</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklAiringItem>> GetAiringAsync(DateTime? date = null, SimklAiringSortOrder? sort = null,
            CancellationToken cancellationToken = default)
            => GetAiringImplAsync(date, sort, cancellationToken);

        /// <summary>
        /// Gets the TV shows from the US and Canada, which premiered recently or premiere in the next weeks.
        /// <para>For other countries, use <see cref="GetByGenreAsync" /> with <see cref="SimklTVGenresParameters.Country" />.</para>
        /// </summary>
        /// <param name="filter">Whether the recent or the upcoming premieres are returned. Defaults to <see cref="SimklPremieresFilter.New" />.</param>
        /// <param name="type">The type of the TV shows. Simkl's default is series, without documentaries and entertainment shows.</param>
        /// <param name="page">The page (1-20). Simkl's default is 1.</param>
        /// <param name="limit">The number of TV shows per page (1-60). Simkl's default is 60.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklPagedResponse{TResponseContentType}" /> with the <see cref="SimklBrowseItem" />s.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="filter" /> is unspecified.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-tv-premieres">Simkl API Documentation: TV premieres (new + upcoming)</see></para>
        /// </remarks>
        public Task<SimklPagedResponse<SimklBrowseItem>> GetPremieresAsync(SimklPremieresFilter filter = SimklPremieresFilter.New,
            SimklPremieresTVType? type = null, uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
            => GetPremieresImplAsync(filter, type, page, limit, cancellationToken);

        /// <summary>Gets up to 60 top-rated, most voted or most watched TV shows.</summary>
        /// <param name="filter">The top list. Defaults to <see cref="SimklBestFilter.All" />.</param>
        /// <param name="type">The type of the TV shows. Simkl's default is series, without documentaries and entertainment shows.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklBrowseItem" />s.
        /// It is empty, if no TV show of the list has the <paramref name="type" />.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="filter" /> is unspecified.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-best-tv">Simkl API Documentation: Top-rated TV shows</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklBrowseItem>> GetBestAsync(SimklBestFilter filter = SimklBestFilter.All, SimklBestTVType? type = null,
            CancellationToken cancellationToken = default)
            => GetBestImplAsync(filter, type, cancellationToken);

        /// <summary>
        /// Gets the TV shows of a genre, type, country, network and year.
        /// <para>
        /// For the most watched TV shows of a genre this month, prefer <see cref="SimklTrendingModule.GetTrendingByGenreAsync" />,
        /// which has more details and doesn't count against any rate limit.
        /// </para>
        /// </summary>
        /// <param name="parameters">The filters and the order. Without them, the most popular TV shows of this month are returned.</param>
        /// <param name="page">The page (1-20). Simkl's default is 1.</param>
        /// <param name="limit">The number of TV shows per page (1-60). Simkl's default is 60.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklPagedResponse{TResponseContentType}" /> with the <see cref="SimklBrowseItem" />s.
        /// It is empty, if no TV show matches the filters. Simkl ignores an unknown genre, country or network.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">
        /// Thrown, if a filter of <paramref name="parameters" /> is empty or contains spaces, or the type or the order is unspecified.
        /// </exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-tv-genres">Simkl API Documentation: Browse TV shows by genre</see></para>
        /// </remarks>
        public Task<SimklPagedResponse<SimklBrowseItem>> GetByGenreAsync(SimklTVGenresParameters? parameters = null, uint? page = null,
            uint? limit = null, CancellationToken cancellationToken = default)
            => GetByGenreImplAsync(parameters, page, limit, cancellationToken);
    }
}
