namespace SimklNET
{
    /// <summary>Determines the type of an item in the user's library.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklItemType
    {
        /// <summary>An invalid item type.</summary>
        Unspecified,

        /// <summary>A movie.</summary>
        [SimklEnumMember(UriValue = "movies")]
        Movie,

        /// <summary>A TV show.</summary>
        [SimklEnumMember(UriValue = "shows")]
        Show,

        /// <summary>An anime.</summary>
        [SimklEnumMember(UriValue = "anime")]
        Anime
    }
}
