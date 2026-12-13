namespace SimklNET
{
    /// <summary>A top level episode of a history request, with the show it belongs to.</summary>
    public record class SimklSyncHistoryEpisode : SimklSyncEpisode
    {
        /// <summary>The show the episode belongs to.</summary>
        public SimklShow? Show { get; set; }
    }
}
