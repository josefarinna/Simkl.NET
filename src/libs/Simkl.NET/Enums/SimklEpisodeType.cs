namespace SimklNET
{
    /// <summary>Determines the type of an episode.</summary>
    [SimklEnum]
    public enum SimklEpisodeType
    {
        /// <summary>An invalid episode type.</summary>
        Unspecified,

        /// <summary>A regular episode.</summary>
        Episode,

        /// <summary>A special, like a clip show or a behind-the-scenes episode.</summary>
        Special
    }
}
