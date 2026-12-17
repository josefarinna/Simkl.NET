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

        /// <summary>Documentaries. Sent as <c>documentaries</c>, because Simkl ignores the documented <c>documentary</c>.</summary>
        [SimklEnumMember(JsonValue = "documentaries")]
        Documentary,

        /// <summary>Entertainment shows. The Simkl API documentation doesn't list this type.</summary>
        Entertainment
    }
}
