namespace SimklNET
{
    /// <summary>Determines the type of the item, which a search by TMDB ID looks for, because TMDB uses the same IDs for movies and TV shows.</summary>
    [SimklEnum(QueryName = "type", HasQuerySupport = true)]
    public enum SimklSearchIDType
    {
        /// <summary>No type.</summary>
        Unspecified,

        /// <summary>A TV show or an anime.</summary>
        Show,

        /// <summary>A movie.</summary>
        Movie
    }
}
