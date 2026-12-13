namespace SimklNET
{
    /// <summary>The reason why a watch date was refused.</summary>
    public record class SimklSyncEditDatesErrorDetails
    {
        /// <summary>The error code.</summary>
        public SimklEditDatesErrorCode? Code { get; set; }

        /// <summary>The date the requested one clashes with.</summary>
        public DateTime? RefDate { get; set; }

        /// <summary>The minimum gap in days between watches of the same title.</summary>
        public int? MinGapDays { get; set; }
    }
}
