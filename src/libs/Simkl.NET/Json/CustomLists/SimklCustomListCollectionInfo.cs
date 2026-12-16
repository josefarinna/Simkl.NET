namespace SimklNET
{
    /// <summary>The collection, which groups a custom list with other lists of the same owner.</summary>
    public record class SimklCustomListCollectionInfo
    {
        /// <summary>The name of the collection.</summary>
        public string? Name { get; set; }

        /// <summary>The lists of the collection.</summary>
        public IReadOnlyList<SimklCustomListCollectionEntry>? Lists { get; set; }
    }
}
