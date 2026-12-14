namespace SimklNET
{
    /// <summary>Determines the number of items of a trending list.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklTrendingSize
    {
        /// <summary>An invalid size.</summary>
        Unspecified,

        /// <summary>The top 100 items.</summary>
        [SimklEnumMember(JsonValue = "100", DisplayName = "Top 100")]
        Top100,

        /// <summary>The top 500 items.</summary>
        [SimklEnumMember(JsonValue = "500", DisplayName = "Top 500")]
        Top500
    }
}
