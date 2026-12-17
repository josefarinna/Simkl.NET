namespace SimklNET
{
    /// <summary>Determines the order of the titles, which are browsed by genre.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklGenresSortOrder
    {
        /// <summary>An invalid sort order.</summary>
        Unspecified,

        /// <summary>The most popular titles of this week first.</summary>
        [SimklEnumMember(JsonValue = "popular-this-week", DisplayName = "Popular This Week")]
        PopularThisWeek,

        /// <summary>The most popular titles of this month first.</summary>
        [SimklEnumMember(JsonValue = "popular-this-month", DisplayName = "Popular This Month")]
        PopularThisMonth,

        /// <summary>The most popular titles of all time first.</summary>
        [SimklEnumMember(JsonValue = "popular-all-time", DisplayName = "Popular All Time")]
        PopularAllTime,

        /// <summary>The best ranked titles first.</summary>
        Rank,

        /// <summary>By release date.</summary>
        [SimklEnumMember(JsonValue = "release-date", DisplayName = "Release Date")]
        ReleaseDate,

        /// <summary>By number of votes.</summary>
        Voted,

        /// <summary>By number of users who watched the title.</summary>
        Watched
    }
}
