namespace SimklNET
{
    /// <summary>
    /// The Simkl IDs of the catalog items whose metadata changed, grouped by type.
    /// <para>A type is null, if none of its items changed or it was not requested. The IDs are in no particular order.</para>
    /// </summary>
    public record class SimklChanges
    {
        /// <summary>The Simkl IDs of the changed movies.</summary>
        public IReadOnlyList<uint>? Movies { get; set; }

        /// <summary>The Simkl IDs of the changed TV shows.</summary>
        public IReadOnlyList<uint>? Shows { get; set; }

        /// <summary>The Simkl IDs of the changed anime.</summary>
        public IReadOnlyList<uint>? Anime { get; set; }
    }
}
