namespace SimklNET
{
    /// <summary>
    /// Determines the date, which the user wants to log, when an item is marked as watched.
    /// <para>Apps should follow it, when they add items to the history with <see cref="SimklSyncModule.AddToHistoryAsync" />.</para>
    /// </summary>
    [SimklEnum]
    public enum SimklDefaultWatchedDate
    {
        /// <summary>An invalid value.</summary>
        Unspecified,

        /// <summary>Ask the user for the date.</summary>
        Ask,

        /// <summary>The current time: don't send a watched date.</summary>
        Now,

        /// <summary>The release or air date of the item.</summary>
        Released,

        /// <summary>An unknown date: Simkl's "very long time ago", <c>1970-01-01T00:00:01Z</c>.</summary>
        Unknown
    }
}
