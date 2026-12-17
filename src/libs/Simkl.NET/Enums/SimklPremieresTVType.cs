namespace SimklNET
{
    /// <summary>Determines the type of the premiering TV shows.</summary>
    [SimklEnum(QueryName = "type", HasQuerySupport = true)]
    public enum SimklPremieresTVType
    {
        /// <summary>An invalid type.</summary>
        Unspecified,

        /// <summary>Series.</summary>
        Series,

        /// <summary>Documentaries.</summary>
        Documentary
    }
}
