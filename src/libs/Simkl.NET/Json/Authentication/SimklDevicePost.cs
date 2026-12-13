using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>Represents the payload to request a device code.</summary>
    public record class SimklDevicePost
    {
        /// <summary>Gets or sets the client ID.</summary>
        [JsonPropertyName("client_id")]
        public string? ClientID { get; set; }

        /// <summary>Gets or sets the requested scope. If not set, Simkl grants <see cref="SimklAccessScope.Read" />.</summary>
        [JsonPropertyName("scope")]
        public SimklAccessScope? Scope { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            ArgumentValidator.ThrowIfNullOrWhiteSpace(ClientID, "client id not valid", true);

            if (Scope == SimklAccessScope.Unspecified)
                throw new SimklRequestValidationException(nameof(Scope), "scope must not be unspecified");
        }
    }
}
