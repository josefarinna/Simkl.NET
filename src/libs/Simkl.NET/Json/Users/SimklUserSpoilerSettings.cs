namespace SimklNET
{
    /// <summary>The spoilers, which a user hides.</summary>
    public record class SimklUserSpoilerSettings
    {
        /// <summary>Whether the episode images are hidden.</summary>
        public bool? HideEpisodeImages { get; set; }

        /// <summary>Whether the episode titles are hidden.</summary>
        public bool? HideEpisodeTitles { get; set; }

        /// <summary>Whether the episode descriptions are hidden.</summary>
        public bool? HideEpisodeDescriptions { get; set; }

        /// <summary>Whether the ratings are hidden.</summary>
        public bool? HideRatings { get; set; }
    }
}
