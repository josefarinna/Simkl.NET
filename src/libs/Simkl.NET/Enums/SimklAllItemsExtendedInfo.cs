namespace SimklNET
{
    /// <summary>
    /// Determines the amount of data returned for the items of the user's library.
    /// <para>
    /// This enum can be used as a flag and multiple values can be combined, e.g. <see cref="FullAnimeSeasons" /> | <see cref="FullSeasonsTMDB" />
    /// for both the TVDB and the TMDB numbers of the episodes. Simkl never rejects a combination: <see cref="SimklIDsOnly" /> takes precedence
    /// over all other values, and <see cref="IDsOnly" /> over the full values.
    /// </para>
    /// </summary>
    [SimklEnum(QueryName = "extended", HasQuerySupport = true)]
    [Flags]
    public enum SimklAllItemsExtendedInfo
    {
        /// <summary>The default data.</summary>
        Unspecified = 0,

        /// <summary>Full information for each item.</summary>
        Full = 1,

        /// <summary>Full information for each item, with anime seasons. Includes <see cref="Full" />.</summary>
        [SimklEnumMember(JsonValue = "full_anime_seasons", DisplayName = "Full with Anime Seasons")]
        FullAnimeSeasons = 2,

        /// <summary>Only the Simkl IDs of each item. Takes precedence over all other values.</summary>
        [SimklEnumMember(JsonValue = "simkl_ids_only", DisplayName = "Simkl IDs Only")]
        SimklIDsOnly = 4,

        /// <summary>Only the IDs of each item. Takes precedence over the full values.</summary>
        [SimklEnumMember(JsonValue = "ids_only", DisplayName = "IDs Only")]
        IDsOnly = 8,

        /// <summary>Full information for each item, with the TMDB season and episode numbers of each episode. Includes <see cref="Full" />.</summary>
        [SimklEnumMember(JsonValue = "full_seasons_tmdb", DisplayName = "Full with TMDB Seasons")]
        FullSeasonsTMDB = 16
    }
}
