using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The airing episode of a <see cref="SimklAiringItem" />.</summary>
    public record class SimklAiringEpisode
    {
        /// <summary>The season number. Not set for anime, whose episodes are numbered without seasons.</summary>
        public uint? Season { get; set; }

        /// <summary>The episode number in the season, or of the anime.</summary>
        [JsonPropertyName("episode")]
        public uint? Number { get; set; }

        /// <summary>The path of the episode on simkl.com.</summary>
        public string? Url { get; set; }
    }
}
