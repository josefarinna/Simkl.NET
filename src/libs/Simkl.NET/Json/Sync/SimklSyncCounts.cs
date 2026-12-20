namespace SimklNET
{
    /// <summary>The counts of a sync write. Which counts are set depends on the endpoint.</summary>
    public record class SimklSyncCounts
    {
        /// <summary>The number of movies.</summary>
        public uint? Movies { get; set; }

        /// <summary>The number of TV shows and anime.</summary>
        public uint? Shows { get; set; }

        /// <summary>The number of episodes.</summary>
        public uint? Episodes { get; set; }

        /// <summary>The number of deleted rewatch sessions.</summary>
        public uint? Rewatches { get; set; }

        /// <summary>The number of episodes removed from rewatch sessions.</summary>
        public uint? RewatchEpisodes { get; set; }

        /// <summary>The result of each written item.</summary>
        public IReadOnlyList<SimklSyncStatusItem>? Statuses { get; set; }
    }
}
