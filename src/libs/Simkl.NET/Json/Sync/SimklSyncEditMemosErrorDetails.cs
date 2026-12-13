namespace SimklNET
{
    /// <summary>The reason why a memo was refused.</summary>
    public record class SimklSyncEditMemosErrorDetails
    {
        /// <summary>The error code.</summary>
        public SimklEditMemosErrorCode? Code { get; set; }
    }
}
