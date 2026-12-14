namespace SimklNET
{
    /// <summary>Determines the time period of a trending list.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklTrendingPeriod
    {
        /// <summary>An invalid period.</summary>
        Unspecified,

        /// <summary>Trending today. Regenerated every hour.</summary>
        Today,

        /// <summary>Trending this week. Regenerated once a day.</summary>
        Week,

        /// <summary>Trending this month. Regenerated once a day.</summary>
        Month
    }
}
