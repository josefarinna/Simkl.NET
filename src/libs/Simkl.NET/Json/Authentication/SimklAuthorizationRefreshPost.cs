using System.Text;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>Represents the payload to exchange a refresh token for a new access token.</summary>
    public record class SimklAuthorizationRefreshPost
    {
        /// <summary>Gets the grant type.</summary>
        [JsonPropertyName("grant_type")]
        public SimklAccessTokenGrantType GrantType { get; } = SimklAccessTokenGrantType.RefreshToken;

        /// <summary>Gets or sets the refresh token.</summary>
        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }

        /// <summary>Gets or sets the client ID.</summary>
        [JsonPropertyName("client_id")]
        public string? ClientID { get; set; }

        /// <summary>Gets or sets the client secret. Only for apps registered as "Server apps &amp; services".</summary>
        [JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            ArgumentValidator.ThrowIfNullOrWhiteSpace(RefreshToken, "refresh token not valid", true);
            ArgumentValidator.ThrowIfNullOrWhiteSpace(ClientID, "client id not valid", true);
            ArgumentValidator.ThrowIfProvidedAndInvalid(ClientSecret, "client secret not valid");
        }

        /// <summary>Prints the members for <see cref="object.ToString" />, with the secrets replaced by <c>***</c>, so that the post can be logged.</summary>
        /// <param name="builder">The builder of the string representation.</param>
        /// <returns><see langword="true" />, since members were printed.</returns>
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("GrantType = ").Append(GrantType)
                .Append(", RefreshToken = ").Append(SecretFormatter.Redact(RefreshToken))
                .Append(", ClientID = ").Append(ClientID)
                .Append(", ClientSecret = ").Append(SecretFormatter.Redact(ClientSecret));
            return true;
        }
    }
}
