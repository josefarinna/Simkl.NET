namespace SimklNET
{
    /// <summary>The TVDB season and episode numbers of an anime episode.</summary>
    public record class SimklSyncTVDBEpisodeNumber
    {
        /// <summary>The TVDB season number.</summary>
        public int? Season { get; set; }

        /// <summary>The TVDB episode number.</summary>
        public int? Episode { get; set; }
    }
}
