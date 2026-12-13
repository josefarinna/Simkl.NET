namespace SimklNET
{
    /// <summary>The items, which Simkl could not match, as they were sent. Anime is reported as shows.</summary>
    public record class SimklSyncNotFound
    {
        /// <summary>The movies, which could not be matched.</summary>
        public IReadOnlyList<SimklSyncHistoryItem>? Movies { get; set; }

        /// <summary>The TV shows and anime, which could not be matched.</summary>
        public IReadOnlyList<SimklSyncHistoryItem>? Shows { get; set; }

        /// <summary>The matched shows, each with only the episodes, which could not be matched.</summary>
        public IReadOnlyList<SimklSyncHistoryItem>? Episodes { get; set; }
    }
}
