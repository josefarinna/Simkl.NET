namespace SimklNET
{
    /// <summary>The filters and the order of the anime, which are browsed by genre. A filter, which is not set, matches all anime.</summary>
    /// <remarks>
    /// <see href="https://api.simkl.org/api-reference/simkl/get-anime-genres">Simkl API Documentation: Browse anime by genre</see>
    /// </remarks>
    public record class SimklAnimeGenresParameters
    {
        /// <summary>The genre slug, like <c>isekai</c> or <c>slice-of-life</c>. Simkl ignores an unknown genre.</summary>
        public string? Genre { get; set; }

        /// <summary>The type of the anime. Defaults to <see cref="SimklGenresAnimeType.All" />.</summary>
        public SimklGenresAnimeType Type { get; set; } = SimklGenresAnimeType.All;

        /// <summary>The network slug, like <c>nhk</c>. Simkl ignores an unknown network.</summary>
        public string? Network { get; set; }

        /// <summary>The release year, like <c>2019</c>, or decade, like <c>2010s</c>.</summary>
        public string? Year { get; set; }

        /// <summary>The order of the anime. Defaults to <see cref="SimklGenresSortOrder.PopularThisMonth" />.</summary>
        public SimklGenresSortOrder Sort { get; set; } = SimklGenresSortOrder.PopularThisMonth;
    }
}
