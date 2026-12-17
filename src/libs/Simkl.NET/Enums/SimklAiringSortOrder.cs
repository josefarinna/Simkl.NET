namespace SimklNET
{
    /// <summary>Determines the order of the airing episodes of a day.</summary>
    [SimklEnum(QueryName = "sort", HasQuerySupport = true)]
    public enum SimklAiringSortOrder
    {
        /// <summary>An invalid sort order.</summary>
        Unspecified,

        /// <summary>By air time. This is Simkl's default.</summary>
        Time,

        /// <summary>The best ranked titles first.</summary>
        Rank,

        /// <summary>The most popular titles first.</summary>
        Popularity
    }
}
