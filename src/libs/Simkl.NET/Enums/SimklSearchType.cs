namespace SimklNET
{
    /// <summary>Determines the type of the items, which a text search looks for.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklSearchType
    {
        /// <summary>An invalid search type.</summary>
        Unspecified,

        /// <summary>Movies.</summary>
        Movie,

        /// <summary>TV shows.</summary>
        [SimklEnumMember(DisplayName = "TV")]
        TV,

        /// <summary>Anime.</summary>
        Anime,

        /// <summary>Movies, TV shows and anime.</summary>
        All
    }
}
