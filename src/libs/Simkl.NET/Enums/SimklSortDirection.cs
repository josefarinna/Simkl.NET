namespace SimklNET
{
    /// <summary>Determines the direction of a sort.</summary>
    [SimklEnum(QueryName = "direction", HasQuerySupport = true)]
    public enum SimklSortDirection
    {
        /// <summary>An invalid value.</summary>
        Unspecified,

        /// <summary>Ascending.</summary>
        [SimklEnumMember(JsonValue = "asc")]
        Ascending,

        /// <summary>Descending.</summary>
        [SimklEnumMember(JsonValue = "desc")]
        Descending
    }
}
