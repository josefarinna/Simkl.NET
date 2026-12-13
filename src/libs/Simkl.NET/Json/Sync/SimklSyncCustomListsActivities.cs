namespace SimklNET
{
    /// <summary>The last activities of the user's custom lists.</summary>
    public record class SimklSyncCustomListsActivities
    {
        /// <summary>The last changes of the custom lists, grouped by the kind of list.</summary>
        public SimklSyncCustomListActivities? Lists { get; set; }
    }
}
