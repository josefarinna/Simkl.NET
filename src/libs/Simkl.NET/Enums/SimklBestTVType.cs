namespace SimklNET
{
    /// <summary>Determines the type of the TV shows of a top list.</summary>
    [SimklEnum(QueryName = "type", HasQuerySupport = true)]
    public enum SimklBestTVType
    {
        /// <summary>An invalid type.</summary>
        Unspecified,

        /// <summary>Series.</summary>
        Series,

        /// <summary>Documentaries.</summary>
        Documentary,

        /// <summary>Entertainment shows.</summary>
        Entertainment,

        /// <summary>Animated shows.</summary>
        Animation
    }
}
