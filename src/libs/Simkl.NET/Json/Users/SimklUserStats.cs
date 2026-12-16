using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The watch statistics of a user.</summary>
    public record class SimklUserStats
    {
        /// <summary>The total watched time in minutes.</summary>
        [JsonPropertyName("total_mins")]
        public uint? TotalMinutes { get; set; }

        /// <summary>The movie statistics.</summary>
        public SimklUserMovieStats? Movies { get; set; }

        /// <summary>The TV show statistics.</summary>
        [JsonPropertyName("tv")]
        public SimklUserShowStats? TV { get; set; }

        /// <summary>The anime statistics.</summary>
        public SimklUserShowStats? Anime { get; set; }

        /// <summary>The watched time in the last 7 days.</summary>
        public SimklUserWeekStats? WatchedLastWeek { get; set; }
    }
}
