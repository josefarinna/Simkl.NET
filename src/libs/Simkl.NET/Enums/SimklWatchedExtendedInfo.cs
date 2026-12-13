namespace SimklNET
{
    /// <summary>
    /// Determines the additional data returned when looking up the watched status of items.
    /// <para>This enum can be used as a flag and multiple values can be combined.</para>
    /// </summary>
    [SimklEnum(QueryName = "extended", HasQuerySupport = true)]
    [Flags]
    public enum SimklWatchedExtendedInfo
    {
        /// <summary>No additional data.</summary>
        None = 0,

        /// <summary>Episode counters.</summary>
        Counters = 1,

        /// <summary>The watched status of each episode.</summary>
        Episodes = 2,

        /// <summary>Include specials.</summary>
        Specials = 4
    }
}
