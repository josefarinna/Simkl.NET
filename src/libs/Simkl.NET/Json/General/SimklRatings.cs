namespace SimklNET
{
    /// <summary>The average ratings of an item on Simkl and other sites.</summary>
    public record class SimklRatings
    {
        /// <summary>The Simkl rating. Always set.</summary>
        public SimklRating? Simkl { get; set; }

        /// <summary>The IMDb rating. Set for movies and TV shows, and for some anime.</summary>
        public SimklRating? IMDB { get; set; }

        /// <summary>The MyAnimeList rating. Only set for anime.</summary>
        public SimklRating? MAL { get; set; }
    }
}
