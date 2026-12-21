using System.Text;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A Simkl AUTH V2 device code response.</summary>
    public record class SimklDevice
    {
        /// <summary>Initializes a new instance of the <see cref="SimklDevice" /> class, created at the current UTC time.</summary>
        public SimklDevice() => CreatedAt = DateTime.UtcNow;

        /// <summary>The device code, which is used to poll for the access token. Keep it in the app; never show it to the user.</summary>
        public string? DeviceCode { get; set; }

        /// <summary>The short code, which the user enters on <see cref="VerificationUri" /> (format <c>XXXX-YYYY</c>).</summary>
        public string? UserCode { get; set; }

        /// <summary>The URL, where the user enters the <see cref="UserCode" />.</summary>
        public string? VerificationUri { get; set; }

        /// <summary>The verification URL with the user code already filled in, e.g. for a QR code.</summary>
        public string? VerificationUriComplete { get; set; }

        /// <summary>The seconds, after which the device code will expire.</summary>
        public uint? ExpiresIn { get; set; }

        /// <summary>The minimum interval in seconds between polls for the access token.</summary>
        public uint? Interval { get; set; }

        /// <summary>The seconds, after which the device code will expire.</summary>
        [JsonIgnore]
        public uint ExpiresInSeconds => ExpiresIn ?? 0;

        /// <summary>The minimum interval in seconds between polls for the access token.</summary>
        [JsonIgnore]
        public uint IntervalInSeconds => Interval ?? 0;

        /// <summary>The UTC DateTime, when this device was created.</summary>
        [JsonIgnore]
        public DateTime CreatedAt { get; }

        /// <summary>Gets, whether this device code is expired without actually using it for polling for an access token.</summary>
        [JsonIgnore]
        public bool IsExpiredUnused => CreatedAt.AddSeconds(ExpiresInSeconds) <= DateTime.UtcNow;

        /// <summary>
        /// Returns, whether this device is valid.
        /// <para>
        /// A Simkl device is valid, as long as <see cref="DeviceCode" />, <see cref="UserCode" /> and <see cref="VerificationUri" />
        /// are neither null nor empty, <see cref="IntervalInSeconds" /> is greater than zero and this device is not expired.
        /// </para>
        /// </summary>
        [JsonIgnore]
        public bool IsValid => !string.IsNullOrWhiteSpace(DeviceCode) && !string.IsNullOrWhiteSpace(UserCode)
            && !string.IsNullOrWhiteSpace(VerificationUri) && !IsExpiredUnused && IntervalInSeconds > 0;

        /// <summary>Gets a string representation of the device.</summary>
        /// <returns>A string representation of the device.</returns>
        public override string ToString()
        {
            string value = IsValid ? UserCode! : "no valid device code";
            value += IsExpiredUnused ? " (expired unused)" : $" (valid until {CreatedAt.AddSeconds(ExpiresInSeconds)})";
            return value;
        }

        /// <summary>
        /// Prints the members for the <see cref="object.ToString" /> of a derived record, with the device code replaced by <c>***</c>,
        /// so that it can be logged.
        /// </summary>
        /// <param name="builder">The builder of the string representation.</param>
        /// <returns><see langword="true" />, since members were printed.</returns>
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("DeviceCode = ").Append(SecretFormatter.Redact(DeviceCode))
                .Append(", UserCode = ").Append(UserCode)
                .Append(", VerificationUri = ").Append(VerificationUri)
                .Append(", VerificationUriComplete = ").Append(VerificationUriComplete)
                .Append(", ExpiresIn = ").Append(ExpiresIn)
                .Append(", Interval = ").Append(Interval)
                .Append(", CreatedAt = ").Append(CreatedAt);
            return true;
        }
    }
}
