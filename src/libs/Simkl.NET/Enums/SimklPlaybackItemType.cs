namespace SimklNET
{
    /// <summary>Determines the type of a playback session.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklPlaybackItemType
    {
        /// <summary>An invalid playback type.</summary>
        Unspecified,

        /// <summary>A movie playback.</summary>
        [SimklEnumMember(UriValue = "movies")]
        Movie,

        /// <summary>An episode playback.</summary>
        [SimklEnumMember(UriValue = "episodes")]
        Episode
    }
}
