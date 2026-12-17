namespace SimklNET
{
    /// <summary>Determines the type of the premiering anime.</summary>
    [SimklEnum(QueryName = "type", HasQuerySupport = true)]
    public enum SimklPremieresAnimeType
    {
        /// <summary>An invalid type.</summary>
        Unspecified,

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

        /// <summary>Anime music videos.</summary>
        Music
    }
}
