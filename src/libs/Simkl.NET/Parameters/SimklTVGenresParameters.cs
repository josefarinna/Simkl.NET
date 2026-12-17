namespace SimklNET
{
    /// <summary>The filters and the order of the TV shows, which are browsed by genre. A filter, which is not set, matches all TV shows.</summary>
    /// <remarks>
    /// <see href="https://api.simkl.org/api-reference/simkl/get-tv-genres">Simkl API Documentation: Browse TV shows by genre</see>
    /// </remarks>
    public record class SimklTVGenresParameters
    {
        /// <summary>The genre slug, like <c>drama</c> or <c>science-fiction</c>. Simkl ignores an unknown genre.</summary>
        public string? Genre { get; set; }

        /// <summary>The type of the TV shows. Defaults to <see cref="SimklGenresTVType.All" />.</summary>
        public SimklGenresTVType Type { get; set; } = SimklGenresTVType.All;

        /// <summary>The two-letter code of the country of origin, like <c>us</c>. Simkl ignores an unknown country.</summary>
        public string? Country { get; set; }

        /// <summary>The network slug, like <c>hbo</c>, <c>netflix</c> or <c>apple-tv</c>. Simkl ignores an unknown network.</summary>
        public string? Network { get; set; }

        /// <summary>The release year, like <c>2019</c>, or decade, like <c>2010s</c>.</summary>
        public string? Year { get; set; }

        /// <summary>The order of the TV shows. Defaults to <see cref="SimklGenresSortOrder.PopularThisMonth" />.</summary>
        public SimklGenresSortOrder Sort { get; set; } = SimklGenresSortOrder.PopularThisMonth;
    }
}
