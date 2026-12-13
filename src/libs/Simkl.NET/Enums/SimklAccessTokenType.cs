namespace SimklNET
{
    /// <summary>Determines the type of an access token.</summary>
    [SimklEnum]
    public enum SimklAccessTokenType
    {
        /// <summary>An invalid access token type.</summary>
        Unspecified,

        /// <summary>A bearer token.</summary>
        [SimklEnumMember(JsonValue = "Bearer")]
        Bearer
    }
}
