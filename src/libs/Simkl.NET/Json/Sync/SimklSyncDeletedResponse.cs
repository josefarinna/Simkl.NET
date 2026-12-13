namespace SimklNET
{
    /// <summary>The response of removing items from the history, or of removing ratings.</summary>
    public record class SimklSyncDeletedResponse
    {
        /// <summary>The counts of the removed items.</summary>
        public SimklSyncCounts? Deleted { get; set; }

        /// <summary>The items, which could not be matched.</summary>
        public SimklSyncNotFound? NotFound { get; set; }
    }
}
