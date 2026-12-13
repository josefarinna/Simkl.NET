namespace SimklNET
{
    /// <summary>
    /// Determines the access scope of an AUTH V2 authorization.
    /// <para>See <see href="https://api.simkl.org/api-reference/oauth2-scopes">Simkl API Documentation - Scopes</see> for more information.</para>
    /// </summary>
    [SimklEnum]
    public enum SimklAccessScope
    {
        /// <summary>An invalid access scope.</summary>
        Unspecified,

        /// <summary>Read-only access to the user's library. This is the default scope.</summary>
        [SimklEnumMember(JsonValue = "media:read", DisplayName = "Read")]
        Read,

        /// <summary>Read and write access to the user's library.</summary>
        [SimklEnumMember(JsonValue = "media:read media:write", DisplayName = "Read & Write")]
        ReadWrite
    }
}
