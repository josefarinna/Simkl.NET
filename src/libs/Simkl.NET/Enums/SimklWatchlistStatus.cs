namespace SimklNET
{
    /// <summary>
    /// Determines the status of an item in the user's library.
    /// <para>Simkl returns the status as a string or as a number (1 = watching, 2 = plan to watch, 3 = completed, 4 = dropped, 5 = on hold).</para>
    /// </summary>
    [SimklEnum(HasPathSupport = true, SupportNumberDeserialization = true)]
    public enum SimklWatchlistStatus
    {
        /// <summary>An invalid status.</summary>
        Unspecified = 0,

        /// <summary>The user is watching the item.</summary>
        Watching = 1,

        /// <summary>The user plans to watch the item.</summary>
        [SimklEnumMember(JsonValue = "plantowatch", DisplayName = "Plan to Watch")]
        PlanToWatch = 2,

        /// <summary>The user completed the item.</summary>
        Completed = 3,

        /// <summary>The user dropped the item.</summary>
        Dropped = 4,

        /// <summary>The user put the item on hold.</summary>
        [SimklEnumMember(DisplayName = "On Hold")]
        Hold = 5,

        /// <summary>The item was removed from the user's library.</summary>
        Removed = 6,

        /// <summary>The user is not interested in the item. Only returned to legacy apps.</summary>
        [SimklEnumMember(JsonValue = "notinteresting", DisplayName = "Not Interested")]
        NotInteresting = 7
    }
}
