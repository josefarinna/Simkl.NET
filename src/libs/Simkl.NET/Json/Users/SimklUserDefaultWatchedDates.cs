using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The date, which a user wants to log, when an item is marked as watched, by type.</summary>
    public record class SimklUserDefaultWatchedDates
    {
        /// <summary>The date for TV show episodes.</summary>
        [JsonPropertyName("tv")]
        public SimklDefaultWatchedDate? TV { get; set; }

        /// <summary>The date for anime episodes.</summary>
        public SimklDefaultWatchedDate? Anime { get; set; }

        /// <summary>The date for movies.</summary>
        public SimklDefaultWatchedDate? Movies { get; set; }
    }
}
