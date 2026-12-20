using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A Simkl movie.</summary>
    public record class SimklMovie
    {
        /// <summary>The movie title.</summary>
        public string? Title { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>The poster path.</summary>
        public string? Poster { get; set; }

        /// <summary>The runtime in minutes.</summary>
        public uint? Runtime { get; set; }

        /// <summary>The movie IDs.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
