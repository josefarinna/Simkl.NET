namespace SimklNET
{
    /// <summary>The season and episode numbers of an episode on another site, like TVDB or TMDB.</summary>
    public record class SimklSyncEpisodeNumber
    {
        /// <summary>The season number.</summary>
        public int? Season { get; set; }

        /// <summary>The episode number.</summary>
        public int? Episode { get; set; }
    }
}
