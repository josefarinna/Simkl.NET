namespace SimklNET
{
    /// <summary>The settings of the "My List" dashboard of a user.</summary>
    public record class SimklUserMyListSettings
    {
        /// <summary>The number of days, for which the premieres are shown: 0 hides them, -1 shows them all.</summary>
        public int? PremieresDays { get; set; }

        /// <summary>The sort order.</summary>
        public SimklMyListSortOrder? Sort { get; set; }

        /// <summary>Whether the next episodes are shown, when the list is empty.</summary>
        public bool? UpNextWhenEmpty { get; set; }
    }
}
