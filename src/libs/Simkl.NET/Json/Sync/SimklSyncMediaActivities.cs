using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The last activity timestamps of a media type (TV shows, anime or movies).</summary>
    public record class SimklSyncMediaActivities
    {
        /// <summary>The latest activity of this media type.</summary>
        public DateTime? All { get; set; }

        /// <summary>The last rating change.</summary>
        public DateTime? RatedAt { get; set; }

        /// <summary>The last playback activity. See <see cref="SimklPlaybackModule.GetSessionsAsync" />.</summary>
        public DateTime? Playback { get; set; }

        /// <summary>The last change of the "plan to watch" list.</summary>
        [JsonPropertyName("plantowatch")]
        public DateTime? PlanToWatch { get; set; }

        /// <summary>The last change of the "watching" list. Not set for movies.</summary>
        public DateTime? Watching { get; set; }

        /// <summary>The last change of the "completed" list.</summary>
        public DateTime? Completed { get; set; }

        /// <summary>The last change of the "on hold" list. Not set for movies.</summary>
        public DateTime? Hold { get; set; }

        /// <summary>The last change of the "dropped" list.</summary>
        public DateTime? Dropped { get; set; }

        /// <summary>The last removal of an item from the library.</summary>
        public DateTime? RemovedFromList { get; set; }
    }
}
