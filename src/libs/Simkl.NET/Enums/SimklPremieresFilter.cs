namespace SimklNET
{
    /// <summary>Determines whether the recent or the upcoming premieres are returned.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklPremieresFilter
    {
        /// <summary>An invalid filter.</summary>
        Unspecified,

        /// <summary>The titles, which already premiered, the newest first.</summary>
        New,

        /// <summary>The titles, which premiere in the next weeks, the soonest first. They have no rank and ratings yet.</summary>
        Soon
    }
}
