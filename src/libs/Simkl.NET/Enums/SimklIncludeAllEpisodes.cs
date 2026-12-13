namespace SimklNET
{
    /// <summary>Determines which episodes are returned for each show or anime of the user's library.</summary>
    [SimklEnum(QueryName = "include_all_episodes", HasQuerySupport = true)]
    public enum SimklIncludeAllEpisodes
    {
        /// <summary>The default behavior.</summary>
        Unspecified,

        /// <summary>All episodes, also of rewatches.</summary>
        Yes,

        /// <summary>Only the episodes of the original watch.</summary>
        Original,

        /// <summary>No episodes.</summary>
        No
    }
}
