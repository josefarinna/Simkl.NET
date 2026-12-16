namespace SimklNET
{
    /// <summary>Determines the type of the titles, whose ratings are returned.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklRatingsType
    {
        /// <summary>An invalid type.</summary>
        Unspecified,

        /// <summary>Movies.</summary>
        Movies,

        /// <summary>TV shows.</summary>
        [SimklEnumMember(DisplayName = "TV")]
        TV,

        /// <summary>Anime.</summary>
        Anime,

        /// <summary>Movies, TV shows and anime.</summary>
        All
    }
}
