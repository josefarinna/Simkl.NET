namespace SimklNET
{
    /// <summary>
    /// Represents the payload to add items to the history, to remove items from the history, or to edit watch dates.
    /// <para>Anime can be sent as <see cref="Shows" /> or as <see cref="Anime" />.</para>
    /// </summary>
    public record class SimklSyncHistoryPost
    {
        /// <summary>The movies.</summary>
        public IList<SimklSyncHistoryItem>? Movies { get; set; }

        /// <summary>The TV shows.</summary>
        public IList<SimklSyncHistoryItem>? Shows { get; set; }

        /// <summary>The anime.</summary>
        public IList<SimklSyncHistoryItem>? Anime { get; set; }

        /// <summary>
        /// Top level episodes, each with the show it belongs to, or only with the TMDB, TVDB or AniDB ID of the episode. Not used to edit watch dates.
        /// </summary>
        public IList<SimklSyncHistoryEpisode>? Episodes { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            if ((Movies?.Count ?? 0) + (Shows?.Count ?? 0) + (Anime?.Count ?? 0) + (Episodes?.Count ?? 0) == 0)
                throw new SimklPostValidationException(nameof(SimklSyncHistoryPost), "no items set");
        }
    }
}
