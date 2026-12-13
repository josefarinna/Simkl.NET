namespace SimklNET
{
    /// <summary>
    /// Items of the user's library, returned by <c>GET /sync/all-items</c> and <c>GET /sync/ratings</c>.
    /// <para>A list is only set when it contains at least one item.</para>
    /// </summary>
    public record class SimklSyncAllItems
    {
        /// <summary>The TV shows.</summary>
        public IReadOnlyList<SimklSyncLibraryItem>? Shows { get; set; }

        /// <summary>The movies.</summary>
        public IReadOnlyList<SimklSyncLibraryItem>? Movies { get; set; }

        /// <summary>The anime.</summary>
        public IReadOnlyList<SimklSyncLibraryItem>? Anime { get; set; }
    }
}
