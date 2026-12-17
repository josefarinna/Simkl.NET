namespace SimklNET
{
    /// <summary>The weekly airing schedule of a show.</summary>
    public record class SimklAiringSchedule
    {
        /// <summary>The day of the week, like <c>Sunday</c>.</summary>
        public string? Day { get; set; }

        /// <summary>The time of the day, like <c>09:00 PM</c>.</summary>
        public string? Time { get; set; }

        /// <summary>The time zone of the day and time, like <c>America/New_York</c>.</summary>
        public string? Timezone { get; set; }
    }
}
