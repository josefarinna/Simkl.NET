using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The TV show or anime statistics of a user, by list.</summary>
    public record class SimklUserShowStats
    {
        /// <summary>The total watched time in minutes.</summary>
        [JsonPropertyName("total_mins")]
        public uint? TotalMinutes { get; set; }

        /// <summary>The shows, which the user is watching.</summary>
        public SimklUserShowListStats? Watching { get; set; }

        /// <summary>The shows, which the user put on hold.</summary>
        public SimklUserShowListStats? Hold { get; set; }

        /// <summary>The shows, which the user plans to watch.</summary>
        [JsonPropertyName("plantowatch")]
        public SimklUserShowListStats? PlanToWatch { get; set; }

        /// <summary>The completed shows.</summary>
        public SimklUserShowListStats? Completed { get; set; }

        /// <summary>The dropped shows.</summary>
        public SimklUserShowListStats? Dropped { get; set; }
    }
}
