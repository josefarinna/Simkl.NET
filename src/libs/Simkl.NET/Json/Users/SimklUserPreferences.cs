namespace SimklNET
{
    /// <summary>The preferences of a user, which apps should follow.</summary>
    public record class SimklUserPreferences
    {
        /// <summary>Whether anime are hidden.</summary>
        public bool? HideAnime { get; set; }

        /// <summary>The hidden spoilers.</summary>
        public SimklUserSpoilerSettings? Spoilers { get; set; }

        /// <summary>The date, which is logged, when an item is marked as watched.</summary>
        public SimklUserDefaultWatchedDates? DefaultWatchedDate { get; set; }

        /// <summary>The dashboard settings.</summary>
        public SimklUserDashboardSettings? Dashboard { get; set; }
    }
}
