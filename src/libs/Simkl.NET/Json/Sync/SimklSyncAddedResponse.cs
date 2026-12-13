namespace SimklNET
{
    /// <summary>The response of adding items to the history, or of adding ratings.</summary>
    public record class SimklSyncAddedResponse
    {
        /// <summary>The counts of the added items.</summary>
        public SimklSyncCounts? Added { get; set; }

        /// <summary>The items, which could not be matched.</summary>
        public SimklSyncNotFound? NotFound { get; set; }
    }
}
