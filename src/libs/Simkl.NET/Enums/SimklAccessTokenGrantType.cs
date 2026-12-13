namespace SimklNET
{
    /// <summary>Determines the grant type of an access token request.</summary>
    [SimklEnum]
    public enum SimklAccessTokenGrantType
    {
        /// <summary>An invalid grant type.</summary>
        Unspecified,

        /// <summary>Exchanges an authorization code for an access token.</summary>
        AuthorizationCode,

        /// <summary>Exchanges a refresh token for a new access token.</summary>
        RefreshToken,

        /// <summary>Exchanges an approved device code for an access token.</summary>
        [SimklEnumMember(JsonValue = "urn:ietf:params:oauth:grant-type:device_code", DisplayName = "Device Code")]
        DeviceCode
    }
}
