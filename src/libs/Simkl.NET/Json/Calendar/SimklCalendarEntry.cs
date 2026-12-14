using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An airing episode or a movie release of a calendar.</summary>
    public record class SimklCalendarEntry
    {
        /// <summary>The Simkl ID of the title. See <see cref="SimklCalendar.Metadata" />.</summary>
        [JsonPropertyName("simkl_id")]
        public uint? SimklID { get; set; }

        /// <summary>The air or release date, in UTC.</summary>
        public DateTime? Date { get; set; }

        /// <summary>Whether the episode is a finale. <see langword="null" />, if it is no finale, and always for movies.</summary>
        public SimklFinaleType? FinaleType { get; set; }

        /// <summary>The episode. Not set for movies, including anime movies.</summary>
        public SimklCalendarEpisode? Episode { get; set; }
    }
}
