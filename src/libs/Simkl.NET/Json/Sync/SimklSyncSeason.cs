namespace SimklNET
{
    /// <summary>A season of a sync request.</summary>
    public record class SimklSyncSeason
    {
        /// <summary>The season number.</summary>
        public uint? Number { get; set; }

        /// <summary>The episodes.</summary>
        public IList<SimklSyncEpisode>? Episodes { get; set; }
    }
}
