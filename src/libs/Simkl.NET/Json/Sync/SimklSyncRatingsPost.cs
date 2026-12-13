namespace SimklNET
{
    /// <summary>Represents the payload to add or remove ratings.</summary>
    public record class SimklSyncRatingsPost
    {
        /// <summary>The movies.</summary>
        public IList<SimklSyncRatingItem>? Movies { get; set; }

        /// <summary>The TV shows.</summary>
        public IList<SimklSyncRatingItem>? Shows { get; set; }

        /// <summary>The anime.</summary>
        public IList<SimklSyncRatingItem>? Anime { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            if ((Movies?.Count ?? 0) + (Shows?.Count ?? 0) + (Anime?.Count ?? 0) == 0)
                throw new SimklPostValidationException(nameof(SimklSyncRatingsPost), "no items set");
        }
    }
}
