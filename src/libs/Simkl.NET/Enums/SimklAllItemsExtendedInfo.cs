namespace SimklNET
{
    /// <summary>Determines the amount of data returned for the items of the user's library.</summary>
    [SimklEnum(QueryName = "extended", HasQuerySupport = true)]
    public enum SimklAllItemsExtendedInfo
    {
        /// <summary>The default data.</summary>
        Unspecified,

        /// <summary>Full information for each item.</summary>
        Full,

        /// <summary>Full information for each item, with anime seasons.</summary>
        [SimklEnumMember(JsonValue = "full_anime_seasons", DisplayName = "Full with Anime Seasons")]
        FullAnimeSeasons,

        /// <summary>Only the Simkl IDs of each item.</summary>
        [SimklEnumMember(JsonValue = "simkl_ids_only", DisplayName = "Simkl IDs Only")]
        SimklIDsOnly,

        /// <summary>Only the IDs of each item.</summary>
        [SimklEnumMember(JsonValue = "ids_only", DisplayName = "IDs Only")]
        IDsOnly
    }
}
