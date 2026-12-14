namespace SimklNET
{
    /// <summary>Determines the type of a calendar.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklCalendarType
    {
        /// <summary>An invalid calendar type.</summary>
        Unspecified,

        /// <summary>The airing TV episodes.</summary>
        [SimklEnumMember(DisplayName = "TV")]
        TV,

        /// <summary>The airing anime episodes and the anime movie releases.</summary>
        Anime,

        /// <summary>The movie releases.</summary>
        [SimklEnumMember(JsonValue = "movie_release", DisplayName = "Movie Releases")]
        MovieReleases
    }
}
