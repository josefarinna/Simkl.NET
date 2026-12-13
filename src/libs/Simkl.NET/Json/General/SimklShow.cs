using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A Simkl TV show or anime.</summary>
    public record class SimklShow
    {
        /// <summary>The show title.</summary>
        public string? Title { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>The poster path.</summary>
        public string? Poster { get; set; }

        /// <summary>The episode runtime in minutes.</summary>
        public int? Runtime { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The show IDs.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
