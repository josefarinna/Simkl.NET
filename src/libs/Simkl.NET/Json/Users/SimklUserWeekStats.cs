using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The watched time of a user in the last 7 days.</summary>
    public record class SimklUserWeekStats
    {
        /// <summary>The total watched time in minutes.</summary>
        [JsonPropertyName("total_mins")]
        public uint? TotalMinutes { get; set; }

        /// <summary>The watched time of movies in minutes.</summary>
        [JsonPropertyName("movies_mins")]
        public uint? MovieMinutes { get; set; }

        /// <summary>The watched time of TV shows in minutes.</summary>
        [JsonPropertyName("tv_mins")]
        public uint? TVMinutes { get; set; }

        /// <summary>The watched time of anime in minutes.</summary>
        [JsonPropertyName("anime_mins")]
        public uint? AnimeMinutes { get; set; }
    }
}
