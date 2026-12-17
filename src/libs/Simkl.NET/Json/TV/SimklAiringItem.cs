using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A title with an episode, which airs on the requested day.</summary>
    public record class SimklAiringItem
    {
        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The year, in which the episode airs.</summary>
        public int? Year { get; set; }

        /// <summary>The air date of the episode, in UTC. <see langword="null" />, if Simkl doesn't know the air time.</summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? Date { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>The Simkl rank. <see langword="null" />, if the title is not ranked.</summary>
        public uint? Rank { get; set; }

        /// <summary>The path of the title on simkl.com, like <c>/tv/584618/men-on-a-mission</c>.</summary>
        public string? Url { get; set; }

        /// <summary>The IDs. <see cref="SimklIDs.SimklID" /> and <see cref="SimklIDs.Slug" /> are always set.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The episode.</summary>
        public SimklAiringEpisode? Episode { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        public SimklAnimeType? AnimeType { get; set; }
    }
}
