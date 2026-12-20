using System.Text;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>Represents the payload to poll for the access token of an approved device code.</summary>
    public record class SimklAuthorizationPollPost
    {
        private string? _deviceCode;

        /// <summary>Gets the grant type.</summary>
        [JsonPropertyName("grant_type")]
        public SimklAccessTokenGrantType GrantType { get; } = SimklAccessTokenGrantType.DeviceCode;

        /// <summary>Gets or sets the device instance.</summary>
        [JsonIgnore]
        public SimklDevice? Device { get; set; }

        /// <summary>Gets or sets the device code. Defaults to the code of <see cref="Device" />.</summary>
        [JsonPropertyName("device_code")]
        public string? DeviceCode
        {
            get => Device?.DeviceCode ?? _deviceCode;
            set => _deviceCode = value;
        }

        /// <summary>Gets or sets the client ID.</summary>
        [JsonPropertyName("client_id")]
        public string? ClientID { get; set; }

        /// <summary>Gets or sets the client secret. Only for apps registered as "Server apps &amp; services".</summary>
        [JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            if (Device == null)
                throw new SimklRequestValidationException(nameof(Device), "device must not be null");

            if (Device.IsExpiredUnused)
                throw new SimklRequestValidationException(nameof(Device), "device code expired unused");

            if (!Device.IsValid)
                throw new SimklRequestValidationException(nameof(Device), "device not valid");

            ArgumentValidator.ThrowIfNullOrWhiteSpace(DeviceCode, "device code not valid", true);
            ArgumentValidator.ThrowIfNullOrWhiteSpace(ClientID, "client id not valid", true);
            ArgumentValidator.ThrowIfProvidedAndInvalid(ClientSecret, "client secret not valid");
        }

        /// <summary>Prints the members for <see cref="object.ToString" />, with the secrets replaced by <c>***</c>, so that the post can be logged.</summary>
        /// <param name="builder">The builder of the string representation.</param>
        /// <returns><see langword="true" />, since members were printed.</returns>
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("GrantType = ").Append(GrantType)
                .Append(", Device = ").Append(Device)
                .Append(", DeviceCode = ").Append(SecretFormatter.Redact(DeviceCode))
                .Append(", ClientID = ").Append(ClientID)
                .Append(", ClientSecret = ").Append(SecretFormatter.Redact(ClientSecret));
            return true;
        }
    }
}
