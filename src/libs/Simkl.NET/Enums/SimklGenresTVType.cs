namespace SimklNET
{
    /// <summary>Determines the type of the TV shows, which are browsed by genre.</summary>
    [SimklEnum(HasPathSupport = true)]
    public enum SimklGenresTVType
    {
        /// <summary>An invalid type.</summary>
        Unspecified,

        /// <summary>The default type. Simkl returns series, without documentaries and entertainment shows.</summary>
        All,

        /// <summary>Series.</summary>
        Series,

        /// <summary>Mini-series. Simkl currently ignores this type and returns all series.</summary>
        [SimklEnumMember(JsonValue = "mini-series", DisplayName = "Mini-Series")]
        MiniSeries,

        /// <summary>Specials. Simkl currently ignores this type and returns all series.</summary>
        Specials,

        /// <summary>Documentaries. The Simkl API documentation doesn't list this type.</summary>
        Documentaries,

        /// <summary>Entertainment shows. The Simkl API documentation doesn't list this type.</summary>
        Entertainment
    }
}
