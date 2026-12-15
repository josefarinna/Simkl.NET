namespace SimklNET
{
    /// <summary>
    /// The movie, TV show or episode, which Simkl recognized in a file name.
    /// <para>
    /// <see cref="Movie" /> is set for movies; <see cref="Show" /> for TV shows and anime, with <see cref="Episode" /> for episodes.
    /// The IDs have the Simkl ID and, for movies and shows, the external IDs Simkl knows.
    /// </para>
    /// </summary>
    public record class SimklSearchFileResult
    {
        /// <summary>The type of the recognized item.</summary>
        public SimklSearchFileType? Type { get; set; }

        /// <summary>The movie. Only set for movies.</summary>
        public SimklMovie? Movie { get; set; }

        /// <summary>The TV show or anime. Only set for shows and episodes.</summary>
        public SimklShow? Show { get; set; }

        /// <summary>The episode. Only set for episodes.</summary>
        public SimklSearchFileEpisode? Episode { get; set; }
    }
}
