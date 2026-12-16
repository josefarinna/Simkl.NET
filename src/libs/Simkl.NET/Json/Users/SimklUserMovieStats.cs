using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The movie statistics of a user, by list.</summary>
    public record class SimklUserMovieStats
    {
        /// <summary>The total watched time of movies in minutes.</summary>
        [JsonPropertyName("total_mins")]
        public uint? TotalMinutes { get; set; }

        /// <summary>The movies, which the user plans to watch.</summary>
        [JsonPropertyName("plantowatch")]
        public SimklUserMovieListStats? PlanToWatch { get; set; }

        /// <summary>The watched movies.</summary>
        public SimklUserMovieListStats? Completed { get; set; }

        /// <summary>The dropped movies.</summary>
        public SimklUserMovieListStats? Dropped { get; set; }
    }
}
