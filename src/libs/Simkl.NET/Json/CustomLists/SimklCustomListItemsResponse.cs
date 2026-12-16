namespace SimklNET
{
    /// <summary>
    /// The result of adding or removing titles of a custom list or of the favorites.
    /// <para>
    /// <see cref="Added" />, <see cref="Updated" />, <see cref="Existing" /> and <see cref="WrongType" /> are set by adds, <see cref="Deleted" /> by removes.
    /// <see cref="List" /> is set for a custom list, <see cref="Lists" /> for the favorites.
    /// </para>
    /// </summary>
    public record class SimklCustomListItemsResponse
    {
        /// <summary>The number of added titles.</summary>
        public uint? Added { get; set; }

        /// <summary>The number of titles, which were already in the list and were moved or got new notes.</summary>
        public uint? Updated { get; set; }

        /// <summary>The number of titles, which were already in the list and were not changed.</summary>
        public uint? Existing { get; set; }

        /// <summary>The number of removed titles.</summary>
        public uint? Deleted { get; set; }

        /// <summary>The posted titles, which Simkl could not find (or, when removing, which were not in the list).</summary>
        public IReadOnlyList<SimklCustomListItemPost>? NotFound { get; set; }

        /// <summary>The titles, which were not added, because their media type doesn't match the list.</summary>
        public IReadOnlyList<SimklCustomListWrongTypeItem>? WrongType { get; set; }

        /// <summary>The changed custom list.</summary>
        public SimklCustomListSummary? List { get; set; }

        /// <summary>The favorite lists.</summary>
        public SimklFavoriteLists? Lists { get; set; }
    }
}
