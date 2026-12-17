namespace SimklNET
{
    /// <summary>Determines which top list of titles is returned.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklBestFilter
    {
        /// <summary>An invalid filter.</summary>
        Unspecified,

        /// <summary>The top-rated titles of all time.</summary>
        All,

        /// <summary>The top-rated titles of the current year.</summary>
        Year,

        /// <summary>The top-rated titles of the current month.</summary>
        Month,

        /// <summary>The titles with the most votes. Sets <see cref="SimklBrowseItem.Votes" />.</summary>
        Voted,

        /// <summary>The most watched titles of the current month. Sets <see cref="SimklBrowseItem.Watched" />.</summary>
        Watched
    }
}
