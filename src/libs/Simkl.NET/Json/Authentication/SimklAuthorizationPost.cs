using System.Text;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>Represents the payload to exchange an authorization code for an access token, with PKCE.</summary>
    public record class SimklAuthorizationPost
    {
        /// <summary>Gets the grant type.</summary>
        [JsonPropertyName("grant_type")]
        public SimklAccessTokenGrantType GrantType { get; } = SimklAccessTokenGrantType.AuthorizationCode;

        /// <summary>Gets or sets the authorization code.</summary>
        [JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>Gets or sets the PKCE code verifier, which belongs to the code challenge of the authorization URL.</summary>
        [JsonPropertyName("code_verifier")]
        public string? CodeVerifier { get; set; }

        /// <summary>Gets or sets the client ID.</summary>
        [JsonPropertyName("client_id")]
        public string? ClientID { get; set; }

        /// <summary>Gets or sets the client secret. Only for apps registered as "Server apps &amp; services".</summary>
        [JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>Gets or sets the redirect URI. It must match the one of the authorization URL exactly.</summary>
        [JsonPropertyName("redirect_uri")]
        public string? RedirectUri { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            ArgumentValidator.ThrowIfNullOrWhiteSpace(Code, "authorization code not valid", true);
            SimklPkce.ThrowIfInvalidCodeVerifier(CodeVerifier, nameof(CodeVerifier));
            ArgumentValidator.ThrowIfNullOrWhiteSpace(ClientID, "client id not valid", true);
            ArgumentValidator.ThrowIfProvidedAndInvalid(ClientSecret, "client secret not valid");
            ArgumentValidator.ThrowIfNullOrWhiteSpace(RedirectUri, "redirect uri not valid", true);
        }

        /// <summary>Prints the members for <see cref="object.ToString" />, with the secrets replaced by <c>***</c>, so that the post can be logged.</summary>
        /// <param name="builder">The builder of the string representation.</param>
        /// <returns><see langword="true" />, since members were printed.</returns>
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("GrantType = ").Append(GrantType)
                .Append(", Code = ").Append(SecretFormatter.Redact(Code))
                .Append(", CodeVerifier = ").Append(SecretFormatter.Redact(CodeVerifier))
                .Append(", ClientID = ").Append(ClientID)
                .Append(", ClientSecret = ").Append(SecretFormatter.Redact(ClientSecret))
                .Append(", RedirectUri = ").Append(RedirectUri);
            return true;
        }
    }
}
