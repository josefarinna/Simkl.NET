namespace SimklNET
{
    /// <summary>A season of a library item, with its watched episodes.</summary>
    public record class SimklSyncLibrarySeason
    {
        /// <summary>The season number.</summary>
        public uint? Number { get; set; }

        /// <summary>The watched episodes.</summary>
        public IReadOnlyList<SimklSyncLibraryEpisode>? Episodes { get; set; }
    }
}
