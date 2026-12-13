using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>Represents the payload to revoke an access token or refresh token.</summary>
    public record class SimklAuthorizationRevokePost
    {
        /// <summary>Gets or sets the token to revoke. Revoking either token of a grant invalidates both.</summary>
        [JsonPropertyName("token")]
        public string? Token { get; set; }

        /// <summary>Gets or sets an optional hint about the type of <see cref="Token" />.</summary>
        [JsonPropertyName("token_type_hint")]
        public SimklTokenTypeHint? TokenTypeHint { get; set; }

        /// <summary>Gets or sets the client ID.</summary>
        [JsonPropertyName("client_id")]
        public string? ClientID { get; set; }

        /// <summary>Gets or sets the client secret. Only for apps registered as "Server apps &amp; services".</summary>
        [JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            ArgumentValidator.ThrowIfNullOrWhiteSpace(Token, "token not valid", true);
            ArgumentValidator.ThrowIfNullOrWhiteSpace(ClientID, "client id not valid", true);
            ArgumentValidator.ThrowIfProvidedAndInvalid(ClientSecret, "client secret not valid");

            if (TokenTypeHint == SimklTokenTypeHint.Unspecified)
                throw new SimklRequestValidationException(nameof(TokenTypeHint), "token type hint must not be unspecified");
        }
    }
}
