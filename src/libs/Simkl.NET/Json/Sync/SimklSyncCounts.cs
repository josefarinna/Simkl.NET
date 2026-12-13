namespace SimklNET
{
    /// <summary>The counts of a sync write. Which counts are set depends on the endpoint.</summary>
    public record class SimklSyncCounts
    {
        /// <summary>The number of movies.</summary>
        public int? Movies { get; set; }

        /// <summary>The number of TV shows and anime.</summary>
        public int? Shows { get; set; }

        /// <summary>The number of episodes.</summary>
        public int? Episodes { get; set; }

        /// <summary>The number of deleted rewatch sessions.</summary>
        public int? Rewatches { get; set; }

        /// <summary>The number of episodes removed from rewatch sessions.</summary>
        public int? RewatchEpisodes { get; set; }

        /// <summary>The result of each written item.</summary>
        public IReadOnlyList<SimklSyncStatusItem>? Statuses { get; set; }
    }
}
