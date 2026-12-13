namespace SimklNET
{
    /// <summary>The response of moving items to a list of the user's library.</summary>
    public record class SimklSyncAddToListResponse
    {
        /// <summary>The moved items, with the list they were actually moved to.</summary>
        public SimklSyncAddedListItems? Added { get; set; }

        /// <summary>The items, which could not be matched.</summary>
        public SimklSyncNotFound? NotFound { get; set; }
    }
}
