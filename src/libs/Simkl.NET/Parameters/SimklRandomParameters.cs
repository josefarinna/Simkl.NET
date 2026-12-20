namespace SimklNET
{
    /// <summary>The filters of a random pick. Without filters, Simkl picks any movie, TV show or anime of its catalog.</summary>
    /// <remarks>
    /// <see href="https://api.simkl.org/api-reference/simkl/search-random">Simkl API Documentation: Random pick</see>
    /// </remarks>
    public record class SimklRandomParameters
    {
        /// <summary>The catalog, from which the item is picked. Simkl's default is <see cref="SimklRandomService.Simkl" />.</summary>
        public SimklRandomService? Service { get; set; }

        /// <summary>The type of the item. If not set, Simkl picks a type first.</summary>
        public SimklMediaType? Type { get; set; }

        /// <summary>The genre slugs, like <c>horror</c> or <c>science-fiction</c>. The item has one of them. Simkl ignores unknown genres.</summary>
        public IEnumerable<string>? Genres { get; set; }

        /// <summary>The two-letter code of the country of origin, like <c>us</c>. Simkl documents this filter, but currently ignores it.</summary>
        public string? Country { get; set; }

        /// <summary>The earliest release year. Simkl's default is 1990.</summary>
        public uint? YearFrom { get; set; }

        /// <summary>The latest release year. Set <see cref="YearFrom" /> too for years before 1990, which find nothing without it.</summary>
        public uint? YearTo { get; set; }

        /// <summary>
        /// The lowest rating (1-10): the IMDB rating for movies and TV shows, the MyAnimeList rating for anime. Simkl's default is 1;
        /// 0 is the same as not setting it.
        /// </summary>
        public uint? RatingFrom { get; set; }

        /// <summary>
        /// The highest rating (1-10): the IMDB rating for movies and TV shows, the MyAnimeList rating for anime. 0 is the same as not
        /// setting it: Simkl reads it as no limit.
        /// </summary>
        public uint? RatingTo { get; set; }

        /// <summary>The highest (least popular) Simkl rank.</summary>
        public uint? RankLimit { get; set; }
    }
}
