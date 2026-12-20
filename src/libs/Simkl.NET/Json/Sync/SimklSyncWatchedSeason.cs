namespace SimklNET
{
    /// <summary>The watched status of a season.</summary>
    public record class SimklSyncWatchedSeason
    {
        /// <summary>The season number.</summary>
        public uint? Number { get; set; }

        /// <summary>The number of episodes.</summary>
        public uint? EpisodesTotal { get; set; }

        /// <summary>The number of aired episodes.</summary>
        public uint? EpisodesAired { get; set; }

        /// <summary>The number of not yet aired episodes.</summary>
        public uint? EpisodesToBeAired { get; set; }

        /// <summary>The number of watched episodes.</summary>
        public uint? EpisodesWatched { get; set; }

        /// <summary>The episodes. Only set with <see cref="SimklWatchedExtendedInfo.Episodes" />.</summary>
        public IReadOnlyList<SimklSyncWatchedEpisode>? Episodes { get; set; }
    }
}
