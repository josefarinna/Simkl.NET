namespace SimklNET
{
    /// <summary>The watched status of an episode.</summary>
    public record class SimklSyncWatchedEpisode
    {
        /// <summary>The episode number.</summary>
        public uint? Number { get; set; }

        /// <summary>Gets, whether the user watched the episode.</summary>
        public bool? Watched { get; set; }

        /// <summary>Gets, whether the episode aired.</summary>
        public bool? Aired { get; set; }

        /// <summary>When the user last watched the episode.</summary>
        public DateTime? LastWatchedAt { get; set; }
    }
}
