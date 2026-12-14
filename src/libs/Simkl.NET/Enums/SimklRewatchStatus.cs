namespace SimklNET
{
    /// <summary>Determines the status of a rewatch.</summary>
    [SimklEnum]
    public enum SimklRewatchStatus
    {
        /// <summary>An invalid rewatch status.</summary>
        Unspecified,

        /// <summary>The rewatch is in progress.</summary>
        Active,

        /// <summary>The rewatch was completed.</summary>
        Completed,

        /// <summary>The rewatch was closed without completing it.</summary>
        Closed,

        /// <summary>The item was not watched before, so it was recorded as a normal watch, not as a rewatch.</summary>
        [SimklEnumMember(DisplayName = "First Watch")]
        FirstWatch,

        /// <summary>The rewatch was rejected, because the item was watched less than 2 days ago.</summary>
        [SimklEnumMember(DisplayName = "Too Soon")]
        TooSoon,

        /// <summary>The rewatch was rejected, because the item is in the plan to watch list.</summary>
        [SimklEnumMember(DisplayName = "Not Eligible")]
        NotEligible,

        /// <summary>The rewatch was rejected, because rewatches need a PRO or VIP account.</summary>
        [SimklEnumMember(DisplayName = "PRO Required")]
        ProRequired
    }
}
