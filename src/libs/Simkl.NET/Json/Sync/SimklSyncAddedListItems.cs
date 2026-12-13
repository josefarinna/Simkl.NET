namespace SimklNET
{
    /// <summary>
    /// The items moved to a list of the user's library.
    /// <para>The list may differ from the requested one, e.g. "completed" is downgraded to "watching" for airing shows.</para>
    /// </summary>
    public record class SimklSyncAddedListItems
    {
        /// <summary>The moved movies.</summary>
        public IReadOnlyList<SimklSyncListItem>? Movies { get; set; }

        /// <summary>The moved TV shows.</summary>
        public IReadOnlyList<SimklSyncListItem>? Shows { get; set; }

        /// <summary>The moved anime.</summary>
        public IReadOnlyList<SimklSyncListItem>? Anime { get; set; }
    }
}
