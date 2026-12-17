namespace SimklNET
{
    /// <summary>Determines the type of the anime of a top list.</summary>
    [SimklEnum(QueryName = "type", HasQuerySupport = true)]
    public enum SimklBestAnimeType
    {
        /// <summary>An invalid type.</summary>
        Unspecified,

        /// <summary>Anime TV series.</summary>
        [SimklEnumMember(JsonValue = "tv", DisplayName = "TV")]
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
