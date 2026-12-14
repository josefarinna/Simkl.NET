namespace SimklNET
{
    /// <summary>Determines the type of the item, which the Simkl redirect looks for.</summary>
    [SimklEnum(QueryName = "type", HasQuerySupport = true)]
    public enum SimklRedirectItemType
    {
        /// <summary>No type.</summary>
        Unspecified,

        /// <summary>A TV show or an anime.</summary>
        Show,

        /// <summary>A TV show.</summary>
        [SimklEnumMember(DisplayName = "TV")]
        TV,

        /// <summary>A movie.</summary>
        Movie,

        /// <summary>An anime.</summary>
        Anime
    }
}
