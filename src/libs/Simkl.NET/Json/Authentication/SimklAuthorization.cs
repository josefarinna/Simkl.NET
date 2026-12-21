using System.Text;
using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// A Simkl AUTH V2 authorization response, which contains information, such as access token and refresh token.
    /// <para>
    /// The access token expires after 7 days. The refresh token expires after 180 days without use; every refresh extends it,
    /// and it is not rotated, so keep using the same refresh token.
    /// </para>
    /// </summary>
    public record class SimklAuthorization
    {
        /// <summary>The default lifetime of an access token: 7 days.</summary>
        public const uint DefaultExpiresInSeconds = 604800;

        /// <summary>Initializes a new instance of the <see cref="SimklAuthorization" /> class, created at the current UTC time.</summary>
        public SimklAuthorization() => CreatedAt = CalculateTimestamp(DateTime.UtcNow);

        /// <summary>The access token.</summary>
        public string? AccessToken { get; set; }

        /// <summary>The refresh token. Use this to exchange it for a new access token.</summary>
        public string? RefreshToken { get; set; }

        /// <summary>The token type. See also <seealso cref="SimklAccessTokenType" />.</summary>
        public SimklAccessTokenType? TokenType { get; set; }

        /// <summary>The granted scope. See also <seealso cref="SimklAccessScope" />.</summary>
        public SimklAccessScope? Scope { get; set; }

        /// <summary>
        /// The unix timestamp, when this token was created.
        /// <para>Simkl doesn't return it, so it is set to the time when the response was received.</para>
        /// </summary>
        public ulong? CreatedAt { get; set; }

        /// <summary>The seconds, after which the access token will expire.</summary>
        public uint? ExpiresIn { get; set; }

        /// <summary>The unix timestamp, when this token was created.</summary>
        [JsonIgnore]
        public ulong CreatedAtTimestamp => CreatedAt ?? 0;

        /// <summary>The seconds, after which the access token will expire.</summary>
        [JsonIgnore]
        public uint ExpiresInSeconds => ExpiresIn ?? 0;

        /// <summary>Returns the UTC DateTime, when this authorization information was created.</summary>
        [JsonIgnore]
        public DateTime CreatedAtDateTime
            => CreatedAtTimestamp > 0 ? DateTimeOffset.FromUnixTimeSeconds((long)CreatedAtTimestamp).UtcDateTime : default;

        /// <summary>
        /// Returns, whether this authorization information is expired.
        /// <para>Returns true, if <see cref="IsValid" /> returns false, or, if the authorization information is expired.</para>
        /// </summary>
        [JsonIgnore]
        public bool IsExpired => !IsValid || (!IgnoreExpiration && CreatedAtDateTime.AddSeconds(ExpiresInSeconds) <= DateTime.UtcNow);

        /// <summary>
        /// Returns, whether this authorization information is valid.
        /// <para>Returns false, if <see cref="AccessToken" /> is null, empty or contains spaces.</para>
        /// </summary>
        [JsonIgnore]
        public bool IsValid => !string.IsNullOrWhiteSpace(AccessToken) && !AccessToken!.ContainsWhiteSpace();

        /// <summary>
        /// Returns, whether this authorization information can be refreshed with a refresh token.
        /// <para>Returns false, if <see cref="RefreshToken" /> is null, empty or contains spaces.</para>
        /// </summary>
        [JsonIgnore]
        public bool IsRefreshPossible => !string.IsNullOrEmpty(RefreshToken) && !RefreshToken!.ContainsWhiteSpace();

        /// <summary>Gets or sets, whether token expiration should be ignored.</summary>
        [JsonIgnore]
        public bool IgnoreExpiration { get; set; }

        /// <summary>Gets a string representation of the authorization, without the access and refresh tokens.</summary>
        /// <returns>
        /// A string representation of the authorization, with whether its access token is valid and until when. The tokens are
        /// left out, so that the authorization can be logged.
        /// </returns>
        public override string ToString()
        {
            string value = IsValid ? "valid access token" : "no valid access token";
            value += IsExpired ? " (expired)" : $" (valid until {CreatedAtDateTime.AddSeconds(ExpiresInSeconds)})";
            return value;
        }

        /// <summary>
        /// Prints the members for the <see cref="object.ToString" /> of a derived record, with the tokens replaced by <c>***</c>, so
        /// that it can be logged.
        /// </summary>
        /// <param name="builder">The builder of the string representation.</param>
        /// <returns><see langword="true" />, since members were printed.</returns>
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("AccessToken = ").Append(SecretFormatter.Redact(AccessToken))
                .Append(", RefreshToken = ").Append(SecretFormatter.Redact(RefreshToken))
                .Append(", TokenType = ").Append(TokenType)
                .Append(", Scope = ").Append(Scope)
                .Append(", CreatedAt = ").Append(CreatedAt)
                .Append(", ExpiresIn = ").Append(ExpiresIn)
                .Append(", IgnoreExpiration = ").Append(IgnoreExpiration);
            return true;
        }

        /// <summary>Gets a string representation of the access token in the Bearer &lt;access-token&gt; format.</summary>
        /// <returns>A string representation of the access token in the Bearer &lt;access-token&gt; format.</returns>
        public string AsBearerToken() => $"Bearer {AccessToken ?? "invalid access token"}";

        /// <summary>Creates a new <see cref="SimklAuthorization" /> instance with the given values, which ignores expiration.</summary>
        /// <param name="accessToken">The access token for the new <see cref="SimklAuthorization" /> instance.</param>
        /// <param name="refreshToken">The optional refresh token for the new <see cref="SimklAuthorization" /> instance.</param>
        /// <returns>A new <see cref="SimklAuthorization" /> instance with the given values.</returns>
        public static SimklAuthorization CreateWith(string? accessToken, string? refreshToken = null)
        {
            SimklAuthorization authorization = CreateWith(DateTime.UtcNow, accessToken, refreshToken);
            authorization.IgnoreExpiration = true;
            return authorization;
        }

        /// <summary>Creates a new <see cref="SimklAuthorization" /> instance with the given values.</summary>
        /// <param name="expiresInSeconds">The seconds, after which the given access token will expire.</param>
        /// <param name="accessToken">The access token for the new <see cref="SimklAuthorization" /> instance.</param>
        /// <param name="refreshToken">The optional refresh token for the new <see cref="SimklAuthorization" /> instance.</param>
        /// <returns>A new <see cref="SimklAuthorization" /> instance with the given values.</returns>
        public static SimklAuthorization CreateWith(uint expiresInSeconds, string? accessToken, string? refreshToken = null)
            => CreateWith(DateTime.UtcNow, expiresInSeconds, accessToken, refreshToken);

        /// <summary>
        /// Creates a new <see cref="SimklAuthorization" /> instance with the given values, which ignores expiration.
        /// <see cref="ExpiresInSeconds" /> of the created instance will have the default value of <see cref="DefaultExpiresInSeconds" />.
        /// </summary>
        /// <param name="createdAt">The datetime, when the given access token was created. A local time is converted to UTC; a time without a kind is UTC.</param>
        /// <param name="accessToken">The access token for the new <see cref="SimklAuthorization" /> instance.</param>
        /// <param name="refreshToken">The optional refresh token for the new <see cref="SimklAuthorization" /> instance.</param>
        /// <returns>A new <see cref="SimklAuthorization" /> instance with the given values.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown, if <paramref name="createdAt" /> is before 1970.</exception>
        public static SimklAuthorization CreateWith(DateTime createdAt, string? accessToken, string? refreshToken = null)
        {
            SimklAuthorization authorization = CreateWith(createdAt, DefaultExpiresInSeconds, accessToken, refreshToken);
            authorization.IgnoreExpiration = true;
            return authorization;
        }

        /// <summary>Creates a new <see cref="SimklAuthorization" /> instance with the given values.</summary>
        /// <param name="createdAt">The datetime, when the given access token was created. A local time is converted to UTC; a time without a kind is UTC.</param>
        /// <param name="expiresInSeconds">The seconds, after which the given access token will expire.</param>
        /// <param name="accessToken">The access token for the new <see cref="SimklAuthorization" /> instance.</param>
        /// <param name="refreshToken">The optional refresh token for the new <see cref="SimklAuthorization" /> instance.</param>
        /// <returns>A new <see cref="SimklAuthorization" /> instance with the given values.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown, if <paramref name="createdAt" /> is before 1970.</exception>
        public static SimklAuthorization CreateWith(DateTime createdAt, uint expiresInSeconds, string? accessToken, string? refreshToken = null)
            => new()
            {
                AccessToken = accessToken ?? string.Empty,
                RefreshToken = refreshToken ?? string.Empty,
                ExpiresIn = expiresInSeconds,
                CreatedAt = CalculateTimestamp(createdAt),
                Scope = SimklAccessScope.Read,
                TokenType = SimklAccessTokenType.Bearer
            };

        private static ulong CalculateTimestamp(DateTime createdAt)
        {
            long timestamp = new DateTimeOffset(createdAt.ToSimklUniversalTime()).ToUnixTimeSeconds();

            // The timestamp is unsigned: a time before 1970 would wrap around to a time in the far future.
            return timestamp >= 0 ? (ulong)timestamp : throw new ArgumentOutOfRangeException(nameof(createdAt), "the creation time must not be before 1970");
        }
    }
}
