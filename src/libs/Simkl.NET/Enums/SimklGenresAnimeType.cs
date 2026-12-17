namespace SimklNET
{
    /// <summary>Determines the type of the anime, which are browsed by genre.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklGenresAnimeType
    {
        /// <summary>An invalid type.</summary>
        Unspecified,

        /// <summary>All types.</summary>
        All,

        /// <summary>Anime TV series. Sent as <c>series</c>, because Simkl ignores the documented <c>tv</c>.</summary>
        [SimklEnumMember(JsonValue = "series", DisplayName = "TV")]
        TV,

        /// <summary>Anime movies.</summary>
        Movies,

        /// <summary>Original video animations.</summary>
        [SimklEnumMember(JsonValue = "ovas", DisplayName = "OVAs")]
        OVAs,

        /// <summary>Original net animations.</summary>
        [SimklEnumMember(JsonValue = "onas", DisplayName = "ONAs")]
        ONAs,

        /// <summary>Anime specials. Simkl currently ignores this type and returns all types.</summary>
        Specials,

        /// <summary>Anime music videos. Simkl currently ignores this type and returns all types.</summary>
        Music
    }
}
