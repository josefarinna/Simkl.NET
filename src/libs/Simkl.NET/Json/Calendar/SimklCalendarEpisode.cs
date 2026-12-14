using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An airing episode of a calendar.</summary>
    public record class SimklCalendarEpisode
    {
        /// <summary>The season number. Only set for TV shows and anime specials, which have season 0.</summary>
        public uint? Season { get; set; }

        /// <summary>The episode number.</summary>
        [JsonPropertyName("episode")]
        public uint? Number { get; set; }

        /// <summary>The title. Without a known title, Simkl sends a generated one, like <c>Episode 12</c>.</summary>
        public string? Title { get; set; }

        /// <summary>The runtime in minutes.</summary>
        public uint? Runtime { get; set; }

        /// <summary>The URL of the episode on simkl.com.</summary>
        public string? Url { get; set; }
    }
}
