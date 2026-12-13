namespace SimklNET
{
    /// <summary>Determines the Simkl media type of an item.</summary>
    [SimklEnum]
    public enum SimklMediaType
    {
        /// <summary>An invalid media type.</summary>
        Unspecified,

        /// <summary>A movie.</summary>
        Movie,

        /// <summary>A TV show.</summary>
        [SimklEnumMember(DisplayName = "TV")]
        TV,

        /// <summary>An anime.</summary>
        Anime
    }
}
