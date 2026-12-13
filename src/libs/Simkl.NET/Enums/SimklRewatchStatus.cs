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
        Closed
    }
}
