namespace SimklNET
{
    /// <summary>Represents the payload to move items to a list of the user's library.</summary>
    public record class SimklSyncAddToListPost
    {
        /// <summary>The target list for all items, which don't have their own target list.</summary>
        public SimklWatchlistStatus? To { get; set; }

        /// <summary>The movies. Movies cannot be moved to "watching" or "on hold".</summary>
        public IList<SimklSyncListItem>? Movies { get; set; }

        /// <summary>The TV shows.</summary>
        public IList<SimklSyncListItem>? Shows { get; set; }

        /// <summary>The anime.</summary>
        public IList<SimklSyncListItem>? Anime { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            if ((Movies?.Count ?? 0) + (Shows?.Count ?? 0) + (Anime?.Count ?? 0) == 0)
                throw new SimklPostValidationException(nameof(SimklSyncAddToListPost), "no items set");

            if (To == SimklWatchlistStatus.Unspecified)
                throw new SimklPostValidationException(nameof(To), "target list must not be unspecified");
        }
    }
}
