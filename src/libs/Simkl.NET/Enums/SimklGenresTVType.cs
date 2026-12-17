namespace SimklNET
{
    /// <summary>Determines the type of the TV shows, which are browsed by genre.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklGenresTVType
    {
        /// <summary>An invalid type.</summary>
        Unspecified,

        /// <summary>All types.</summary>
        All,

        /// <summary>Series.</summary>
        Series,

        /// <summary>Mini-series.</summary>
        [SimklEnumMember(JsonValue = "mini-series", DisplayName = "Mini-Series")]
        MiniSeries,

        /// <summary>Specials.</summary>
        Specials
    }
}
