namespace SimklNET
{
    /// <summary>
    /// Provides access to the details and episodes of anime, and to the airing, premiering, top-rated and filtered anime.
    /// <para>
    /// If you only have an external ID (MAL, AniDB, AniList, Kitsu, TVDB), get the Simkl ID with <see cref="SimklRedirectModule.ResolveAsync" /> first.
    /// </para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/anime">Simkl API Documentation - Anime</see> section.</para>
    /// </summary>
    public sealed partial class SimklAnimeModule
    {
        /// <summary>
        /// Gets the full details of an anime: overview, status, schedule, ratings, images, IDs, trailers, studios, related anime,
        /// alternative titles, recommendations and similar titles.
        /// </summary>
        /// <param name="animeID">The Simkl ID of the anime.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklAnimeDetails" />,
        /// or without a value, if no title has the ID.
        /// The ID of a TV show returns its details, with <see cref="SimklItemType.Show" /> as type.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="animeID" /> is zero.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-anime">Simkl API Documentation: Get anime details</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklAnimeDetails>> GetAnimeAsync(uint animeID, CancellationToken cancellationToken = default)
            => GetAnimeImplAsync(animeID, cancellationToken);

        /// <summary>Gets all episodes and specials of an anime. The episodes are numbered without seasons, as on AniDB.</summary>
        /// <param name="animeID">The Simkl ID of the anime.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklEpisode" />s. It is empty, if no anime has the ID.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="animeID" /> is zero.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-anime-episodes">Simkl API Documentation: List episodes for an anime</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklEpisode>> GetEpisodesAsync(uint animeID, CancellationToken cancellationToken = default)
            => GetEpisodesImplAsync(animeID, cancellationToken);

        /// <summary>
        /// Gets the anime with an episode, which airs on a day.
        /// <para>
        /// Simkl doesn't cache this request: for widgets, home screens or anything, which is loaded on launch or by a timer,
        /// use <see cref="SimklCalendarModule.GetCalendarAsync" /> instead.
        /// </para>
        /// </summary>
        /// <param name="date">The day. Its time and time zone are ignored. Simkl's default is today.</param>
        /// <param name="sort">The order of the anime. Simkl's default is <see cref="SimklAiringSortOrder.Time" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklAiringItem" />s.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-anime-airing">Simkl API Documentation: Anime airing today, tomorrow, or on a specific date</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklAiringItem>> GetAiringAsync(DateTime? date = null, SimklAiringSortOrder? sort = null,
            CancellationToken cancellationToken = default)
            => GetAiringImplAsync(date, sort, cancellationToken);

        /// <summary>
        /// Gets the anime, which premiered recently or premiere in the next weeks.
        /// </summary>
        /// <param name="filter">Whether the recent or the upcoming premieres are returned. Defaults to <see cref="SimklPremieresFilter.New" />.</param>
        /// <param name="type">The type of the anime. Simkl's default is all types.</param>
        /// <param name="page">The page (1-20). Simkl's default is 1.</param>
        /// <param name="limit">The number of anime per page (1-60). Simkl's default is 60.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklPagedResponse{TResponseContentType}" /> with the <see cref="SimklBrowseItem" />s.</returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="filter" /> is unspecified.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-anime-premieres">Simkl API Documentation: Anime premieres (new + upcoming)</see></para>
        /// </remarks>
        public Task<SimklPagedResponse<SimklBrowseItem>> GetPremieresAsync(SimklPremieresFilter filter = SimklPremieresFilter.New,
            SimklPremieresAnimeType? type = null, uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
            => GetPremieresImplAsync(filter, type, page, limit, cancellationToken);

        /// <summary>Gets up to 60 top-rated, most voted or most watched anime.</summary>
        /// <param name="filter">The top list. Defaults to <see cref="SimklBestFilter.All" />.</param>
        /// <param name="type">The type of the anime. Simkl's default is all types.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklListResponse{TResponseContentType}" /> with the <see cref="SimklBrowseItem" />s.
        /// It is empty, if no anime of the list has the <paramref name="type" />.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="filter" /> is unspecified.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-best-anime">Simkl API Documentation: Top-rated anime</see></para>
        /// </remarks>
        public Task<SimklListResponse<SimklBrowseItem>> GetBestAsync(SimklBestFilter filter = SimklBestFilter.All, SimklBestAnimeType? type = null,
            CancellationToken cancellationToken = default)
            => GetBestImplAsync(filter, type, cancellationToken);

        /// <summary>
        /// Gets the anime of a genre, type, network and year.
        /// <para>
        /// For the most watched anime of a genre this month, prefer <see cref="SimklTrendingModule.GetTrendingByGenreAsync" />,
        /// which has more details and doesn't count against any rate limit.
        /// </para>
        /// </summary>
        /// <param name="parameters">The filters and the order. Without them, the most popular anime of this month are returned.</param>
        /// <param name="page">The page (1-20). Simkl's default is 1.</param>
        /// <param name="limit">The number of anime per page (1-60). Simkl's default is 60.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklPagedResponse{TResponseContentType}" /> with the <see cref="SimklBrowseItem" />s.
        /// It is empty, if no anime matches the filters. Simkl ignores an unknown genre or network.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">
        /// Thrown, if a filter of <paramref name="parameters" /> is empty or contains spaces, or the type or the order is unspecified.
        /// </exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-anime-genres">Simkl API Documentation: Browse anime by genre</see></para>
        /// </remarks>
        public Task<SimklPagedResponse<SimklBrowseItem>> GetByGenreAsync(SimklAnimeGenresParameters? parameters = null, uint? page = null,
            uint? limit = null, CancellationToken cancellationToken = default)
            => GetByGenreImplAsync(parameters, page, limit, cancellationToken);
    }
}
