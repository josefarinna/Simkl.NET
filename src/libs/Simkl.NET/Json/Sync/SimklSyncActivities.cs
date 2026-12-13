namespace SimklNET
{
    /// <summary>
    /// The last activity timestamps of the user's library, returned by <c>GET /sync/activities</c>.
    /// <para>Compare <see cref="All" /> with the stored value first, and only fetch the parts of the library whose timestamp changed.</para>
    /// </summary>
    public record class SimklSyncActivities
    {
        /// <summary>The newest timestamp across all activities.</summary>
        public DateTime? All { get; set; }

        /// <summary>The last change of the account settings.</summary>
        public SimklSyncSettingsActivities? Settings { get; set; }

        /// <summary>The last activities of TV shows.</summary>
        public SimklSyncMediaActivities? TVShows { get; set; }

        /// <summary>The last activities of anime.</summary>
        public SimklSyncMediaActivities? Anime { get; set; }

        /// <summary>The last activities of movies. <see cref="SimklSyncMediaActivities.Watching" /> and <see cref="SimklSyncMediaActivities.Hold" /> are never set for movies.</summary>
        public SimklSyncMediaActivities? Movies { get; set; }

        /// <summary>The last activities of custom lists.</summary>
        public SimklSyncCustomListsActivities? CustomLists { get; set; }
    }
}
