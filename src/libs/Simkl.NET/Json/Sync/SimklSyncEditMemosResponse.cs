namespace SimklNET
{
    /// <summary>The response of setting memos.</summary>
    public record class SimklSyncEditMemosResponse
    {
        /// <summary>The counts of the updated items.</summary>
        public SimklSyncCounts? Updated { get; set; }

        /// <summary>The items, which are not in the library, could not be matched, or had an invalid memo.</summary>
        public SimklSyncNotFound? NotFound { get; set; }

        /// <summary>The memos, which were refused. The items keep their old memo.</summary>
        public IReadOnlyList<SimklSyncEditMemosError>? Errors { get; set; }
    }
}
