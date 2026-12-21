using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An airing episode or a movie release of a calendar.</summary>
    public record class SimklCalendarEntry
    {
        /// <summary>The Simkl ID of the title. See <see cref="SimklCalendar.Metadata" />.</summary>
        [JsonPropertyName("simkl_id")]
        public uint? SimklID { get; set; }

        /// <summary>
        /// The air or release date, in UTC. If <see cref="HasTime" /> is <see langword="false" />, only the day is known, and this is
        /// midnight of that day in the home timezone of the calendar. See <see cref="HasTime" />.
        /// </summary>
        public DateTime? Date { get; set; }

        /// <summary>
        /// Whether <see cref="Date" /> has a known time.
        /// <para>
        /// If <see langword="false" />, only the day is known (always for movies): <see cref="Date" /> is midnight of that day in the
        /// home timezone of the calendar, i.e. <c>America/New_York</c> for TV shows and movies, and <c>Asia/Tokyo</c> for anime
        /// (including anime movies). Show the day in that timezone without a time, so that users in other timezones don't see the
        /// previous day or a time that isn't known, and keep the entry as upcoming for the whole day.
        /// </para>
        /// <para>
        /// <see langword="null" /> in the monthly calendars, which were created before Simkl added it (before December 2025 and
        /// some later months): use <see cref="Date" /> with its time, as before. Check for <see langword="false" />, not for
        /// "not <see langword="true" />".
        /// </para>
        /// </summary>
        /// <remarks>
        /// <para><see href="https://api.simkl.org/api-reference/calendar#when-only-the-day-is-known">Simkl API Documentation: Calendar - When only the day is known</see></para>
        /// </remarks>
        public bool? HasTime { get; set; }

        /// <summary>Whether the episode is a finale. <see langword="null" />, if it is no finale, and always for movies.</summary>
        public SimklFinaleType? FinaleType { get; set; }

        /// <summary>The episode. Not set for movies, including anime movies.</summary>
        public SimklCalendarEpisode? Episode { get; set; }
    }
}
