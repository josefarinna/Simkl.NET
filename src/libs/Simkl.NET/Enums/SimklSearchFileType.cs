namespace SimklNET
{
    /// <summary>Determines the type of the item, which Simkl recognized in a file name.</summary>
    [SimklEnum]
    public enum SimklSearchFileType
    {
        /// <summary>An invalid type.</summary>
        Unspecified,

        /// <summary>A movie.</summary>
        Movie,

        /// <summary>A TV show or an anime, without an episode.</summary>
        Show,

        /// <summary>An episode of a TV show or an anime.</summary>
        Episode
    }
}
