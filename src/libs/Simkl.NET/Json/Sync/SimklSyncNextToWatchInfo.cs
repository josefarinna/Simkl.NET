namespace SimklNET
{
    /// <summary>Information about the next episode to watch.</summary>
    public record class SimklSyncNextToWatchInfo
    {
        /// <summary>The episode title.</summary>
        public string? Title { get; set; }

        /// <summary>The season number. Not set for anime.</summary>
        public int? Season { get; set; }

        /// <summary>The episode number.</summary>
        public int? Episode { get; set; }

        /// <summary>The release date of the episode.</summary>
        public DateTimeOffset? Date { get; set; }
    }
}
