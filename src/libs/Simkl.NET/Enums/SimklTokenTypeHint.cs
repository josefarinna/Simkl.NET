namespace SimklNET
{
    /// <summary>Determines the type of a token, which will be revoked.</summary>
    [SimklEnum]
    public enum SimklTokenTypeHint
    {
        /// <summary>No hint.</summary>
        Unspecified,

        /// <summary>The token is an access token.</summary>
        AccessToken,

        /// <summary>The token is a refresh token.</summary>
        RefreshToken
    }
}
