using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The account of a user.</summary>
    public record class SimklUserAccount
    {
        /// <summary>The user ID, for <see cref="SimklUsersModule.GetStatsAsync" /> and <see cref="SimklUsersModule.GetRecentlyWatchedAsync" />.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The IANA time zone, like <c>Europe/Paris</c>.</summary>
        public string? Timezone { get; set; }

        /// <summary>The plan of the account.</summary>
        public SimklAccountType? Type { get; set; }

        /// <summary>The language of the anime titles.</summary>
        public SimklAnimeTitleLanguage? AnimeTitleLanguage { get; set; }
    }
}
