using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The statistics of the movies in a list of a user.</summary>
    public record class SimklUserMovieListStats
    {
        /// <summary>The number of movies.</summary>
        public uint? Count { get; set; }

        /// <summary>The runtime of the movies in minutes.</summary>
        [JsonPropertyName("mins")]
        public uint? Minutes { get; set; }
    }
}
