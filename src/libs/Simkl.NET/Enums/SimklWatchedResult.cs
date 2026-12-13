namespace SimklNET
{
    /// <summary>Determines the watched status of a looked up item.</summary>
    public enum SimklWatchedResult
    {
        /// <summary>An unknown result.</summary>
        Unspecified,

        /// <summary>The user watched (or is watching) the item.</summary>
        Watched,

        /// <summary>The item was matched, but it is not in the user's library.</summary>
        NotWatched,

        /// <summary>The item could not be matched.</summary>
        NotFound
    }
}
