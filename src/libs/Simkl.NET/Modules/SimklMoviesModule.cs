namespace SimklNET
{
    /// <summary>
    /// Provides access to the details of movies and to the movies of a genre.
    /// <para>
    /// If you only have an external ID (IMDB, TMDB, TVDB), get the Simkl ID with <see cref="SimklRedirectModule.ResolveAsync" /> first.
    /// </para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/movies">Simkl API Documentation - Movies</see> section.</para>
    /// </summary>
    public sealed partial class SimklMoviesModule
    {
        /// <summary>
        /// Gets the full details of a movie: overview, release dates, budget, ratings, images, IDs, trailers, recommendations and similar titles.
        /// </summary>
        /// <param name="movieID">The Simkl ID of the movie.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklMovieDetails" />,
        /// or without a value, if no title has the ID.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">Thrown, if <paramref name="movieID" /> is zero.</exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-movie">Simkl API Documentation: Movie details</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklMovieDetails>> GetMovieAsync(uint movieID, CancellationToken cancellationToken = default)
            => GetMovieImplAsync(movieID, cancellationToken);

        /// <summary>
        /// Gets the movies of a genre, country and year.
        /// <para>
        /// For the most watched movies of a genre this month, prefer <see cref="SimklTrendingModule.GetTrendingByGenreAsync" />,
        /// which has more details and doesn't count against any rate limit.
        /// </para>
        /// </summary>
        /// <param name="parameters">The filters and the order. Without them, the most popular movies of this month are returned.</param>
        /// <param name="page">The page (1-20). Simkl's default is 1.</param>
        /// <param name="limit">The number of movies per page (1-60). Simkl's default is 60.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A <see cref="SimklPagedResponse{TResponseContentType}" /> with the <see cref="SimklBrowseItem" />s.
        /// It is empty, if no movie matches the filters or the genre is unknown.
        /// </returns>
        /// <exception cref="SimklRequestValidationException">
        /// Thrown, if a filter of <paramref name="parameters" /> is empty or contains spaces, or the order is unspecified.
        /// </exception>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-movies-genres">Simkl API Documentation: Movies by genre</see></para>
        /// </remarks>
        public Task<SimklPagedResponse<SimklBrowseItem>> GetByGenreAsync(SimklMovieGenresParameters? parameters = null, uint? page = null,
            uint? limit = null, CancellationToken cancellationToken = default)
            => GetByGenreImplAsync(parameters, page, limit, cancellationToken);
    }
}
