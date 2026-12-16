namespace SimklNET
{
    /// <summary>Determines the type of the titles of a custom list.</summary>
    [SimklEnum]
    public enum SimklCustomListMediaType
    {
        /// <summary>An invalid value.</summary>
        Unspecified,

        /// <summary>Movies.</summary>
        Movies,

        /// <summary>TV shows.</summary>
        [SimklEnumMember(DisplayName = "TV")]
        TV,

        /// <summary>Anime.</summary>
        Anime,

        /// <summary>Manga. Only lists created on simkl.com.</summary>
        Manga,

        /// <summary>Characters. Only lists created on simkl.com.</summary>
        Characters,

        /// <summary>Companies. Only lists created on simkl.com.</summary>
        Companies
    }
}
