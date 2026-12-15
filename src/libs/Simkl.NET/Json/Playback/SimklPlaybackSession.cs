using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A paused playback session. Exactly one of <see cref="Movie" />, <see cref="Show" /> and <see cref="Anime" /> is set.</summary>
    public record class SimklPlaybackSession
    {
        /// <summary>The playback session ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The progress in percent (0-100).</summary>
        public float? Progress { get; set; }

        /// <summary>When the session was paused.</summary>
        public DateTime? PausedAt { get; set; }

        /// <summary>The playback type.</summary>
        public SimklPlaybackItemType? Type { get; set; }

        /// <summary>The paused episode. Only set for episodes.</summary>
        public SimklPlaybackEpisode? Episode { get; set; }

        /// <summary>The paused movie.</summary>
        public SimklMovie? Movie { get; set; }

        /// <summary>The TV show of the paused episode.</summary>
        public SimklShow? Show { get; set; }

        /// <summary>The anime of the paused episode.</summary>
        public SimklShow? Anime { get; set; }
    }
}
