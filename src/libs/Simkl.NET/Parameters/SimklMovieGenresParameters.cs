namespace SimklNET
{
    /// <summary>The filters and the order of the movies, which are browsed by genre. A filter, which is not set, matches all movies.</summary>
    /// <remarks>
    /// <see href="https://api.simkl.org/api-reference/simkl/get-movies-genres">Simkl API Documentation: Movies by genre</see>
    /// </remarks>
    public record class SimklMovieGenresParameters
    {
        /// <summary>The genre slug, like <c>action</c> or <c>science-fiction</c>. Simkl answers with no movies for an unknown genre.</summary>
        public string? Genre { get; set; }

        /// <summary>
        /// The two-letter code of the country of origin, like <c>gb</c>.
        /// Simkl ignores an unknown country and also some known ones, like <c>us</c>, <c>jp</c> or <c>fr</c>.
        /// </summary>
        public string? Country { get; set; }

        /// <summary>
        /// The release year, like <c>2019</c>, or decade, like <c>2000s</c>.
        /// Simkl ignores an invalid year and the decade <c>2010s</c>.
        /// </summary>
        public string? Year { get; set; }

        /// <summary>
        /// The order of the movies. Defaults to <see cref="SimklGenresSortOrder.PopularThisMonth" />.
        /// Simkl sorts by <see cref="SimklGenresSortOrder.Rank" /> for <see cref="SimklGenresSortOrder.PopularAllTime" />,
        /// <see cref="SimklGenresSortOrder.Voted" /> and <see cref="SimklGenresSortOrder.Watched" />.
        /// </summary>
        public SimklGenresSortOrder Sort { get; set; } = SimklGenresSortOrder.PopularThisMonth;
    }
}
