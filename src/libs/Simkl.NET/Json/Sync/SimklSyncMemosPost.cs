namespace SimklNET
{
    /// <summary>Represents the payload to set the memos of items in the user's library.</summary>
    public record class SimklSyncMemosPost
    {
        /// <summary>The movies.</summary>
        public IList<SimklSyncMemoItem>? Movies { get; set; }

        /// <summary>The TV shows.</summary>
        public IList<SimklSyncMemoItem>? Shows { get; set; }

        /// <summary>The anime.</summary>
        public IList<SimklSyncMemoItem>? Anime { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            if ((Movies?.Count ?? 0) + (Shows?.Count ?? 0) + (Anime?.Count ?? 0) == 0)
                throw new SimklPostValidationException(nameof(SimklSyncMemosPost), "no items set");
        }
    }
}
