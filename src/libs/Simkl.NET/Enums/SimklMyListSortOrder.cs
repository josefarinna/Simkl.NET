namespace SimklNET
{
    /// <summary>Determines the sort of the "My List" dashboard of the user.</summary>
    [SimklEnum]
    public enum SimklMyListSortOrder
    {
        /// <summary>An invalid sort order.</summary>
        Unspecified,

        /// <summary>By the last aired episode.</summary>
        LastAired,

        /// <summary>By the last watched episode.</summary>
        LastWatched
    }
}
