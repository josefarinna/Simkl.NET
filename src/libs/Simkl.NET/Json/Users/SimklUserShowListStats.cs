using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The statistics of the TV shows or anime in a list of a user. The episodes left to watch are only set for the lists, which aren't completed or dropped.</summary>
    public record class SimklUserShowListStats
    {
        /// <summary>The number of shows.</summary>
        public uint? Count { get; set; }

        /// <summary>The number of watched episodes.</summary>
        [JsonPropertyName("watched_episodes_count")]
        public uint? WatchedEpisodeCount { get; set; }

        /// <summary>The number of episodes of the shows.</summary>
        [JsonPropertyName("total_episodes_count")]
        public uint? TotalEpisodeCount { get; set; }

        /// <summary>The number of episodes left to watch.</summary>
        [JsonPropertyName("left_to_watch_episodes")]
        public uint? LeftToWatchEpisodes { get; set; }

        /// <summary>The runtime of the episodes left to watch in minutes.</summary>
        [JsonPropertyName("left_to_watch_mins")]
        public uint? LeftToWatchMinutes { get; set; }
    }
}
