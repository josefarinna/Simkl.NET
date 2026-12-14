namespace SimklNET
{
    /// <summary>Determines where the Simkl redirect sends to.</summary>
    [SimklEnum(QueryName = "to", HasQuerySupport = true)]
    public enum SimklRedirectTarget
    {
        /// <summary>An invalid target.</summary>
        Unspecified,

        /// <summary>The page of the item on simkl.com, or of the episode, if a season or an episode is set.</summary>
        Simkl,

        /// <summary>The trailer page of the item on simkl.com.</summary>
        Trailer,

        /// <summary>A tweet composer, prefilled with the title and the link to Simkl.</summary>
        Twitter,

        /// <summary>
        /// Marks the item or the episode as watched in the user's library.
        /// <para>Only works in the user's browser: without a Simkl session, the user is asked to sign in first.</para>
        /// </summary>
        Watched
    }
}
