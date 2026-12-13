namespace SimklNET
{
    /// <summary>The response of editing watch dates.</summary>
    public record class SimklSyncEditDatesResponse
    {
        /// <summary>The counts of the updated items, including dates which were already right.</summary>
        public SimklSyncCounts? Updated { get; set; }

        /// <summary>The items, which are not in the library, are not watched or could not be matched.</summary>
        public SimklSyncNotFound? NotFound { get; set; }

        /// <summary>The items, which were found but refused.</summary>
        public IReadOnlyList<SimklSyncEditDatesError>? Errors { get; set; }
    }
}
