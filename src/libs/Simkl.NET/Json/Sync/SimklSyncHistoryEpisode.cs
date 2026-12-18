namespace SimklNET
{
    /// <summary>
    /// A top level episode of a history request: with the show it belongs to, or only with the TMDB, TVDB or AniDB ID of the episode.
    /// </summary>
    public record class SimklSyncHistoryEpisode : SimklSyncEpisode
    {
        /// <summary>The show the episode belongs to. Not needed, if the episode has <see cref="SimklSyncEpisode.IDs" />.</summary>
        public SimklShow? Show { get; set; }
    }
}
