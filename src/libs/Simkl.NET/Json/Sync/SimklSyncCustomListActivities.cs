namespace SimklNET
{
    /// <summary>The last changes of the user's custom lists, grouped by the kind of list.</summary>
    public record class SimklSyncCustomListActivities
    {
        /// <summary>The newest change across all custom lists.</summary>
        public DateTime? All { get; set; }

        /// <summary>The last change of the regular lists.</summary>
        public DateTime? Regular { get; set; }

        /// <summary>The last change of the favorites.</summary>
        public DateTime? Favorites { get; set; }

        /// <summary>The last change of the recommendation lists.</summary>
        public DateTime? Recommendations { get; set; }

        /// <summary>The last change of the auto lists.</summary>
        public DateTime? Auto { get; set; }
    }
}
