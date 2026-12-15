using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The episode of a paused playback session.</summary>
    public record class SimklPlaybackEpisode
    {
        /// <summary>The season number.</summary>
        public int? Season { get; set; }

        /// <summary>The episode number.</summary>
        public int? Number { get; set; }

        /// <summary>The episode title, or <c>Episode N</c> if there is none.</summary>
        public string? Title { get; set; }

        /// <summary>The TVDB season number. Only set for anime.</summary>
        [JsonPropertyName("tvdb_season")]
        public int? TVDBSeason { get; set; }

        /// <summary>The TVDB episode number. Only set for anime.</summary>
        [JsonPropertyName("tvdb_number")]
        public int? TVDBNumber { get; set; }
    }
}
