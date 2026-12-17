namespace SimklNET
{
    /// <summary>Determines the order of the results of a text search.</summary>
    [SimklEnum(QueryName = "sort", HasQuerySupport = true)]
    public enum SimklSearchSortOrder
    {
        /// <summary>An invalid sort order.</summary>
        Unspecified,

        /// <summary>The best matches first. This is Simkl's default.</summary>
        Relevance,

        /// <summary>The newest releases first.</summary>
        [SimklEnumMember(JsonValue = "release-date", DisplayName = "Release Date")]
        ReleaseDate,

        /// <summary>The most recently aired TV shows and anime first. Not supported by movie searches.</summary>
        [SimklEnumMember(JsonValue = "last-air-date", DisplayName = "Last Air Date")]
        LastAirDate,

        /// <summary>Alphabetically by title.</summary>
        Title,

        /// <summary>The best ranked items first. Not supported with <see cref="SimklSearchType.All" />, which Simkl answers with status 400.</summary>
        Rank
    }
}
