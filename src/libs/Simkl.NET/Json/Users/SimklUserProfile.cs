using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The public profile of a user.</summary>
    public record class SimklUserProfile
    {
        /// <summary>The user name.</summary>
        public string? Name { get; set; }

        /// <summary>The time, when the user joined Simkl, in UTC.</summary>
        public DateTime? JoinedAt { get; set; }

        /// <summary>The gender. Empty, if the user hides it.</summary>
        public string? Gender { get; set; }

        /// <summary>The URL of the avatar.</summary>
        public string? Avatar { get; set; }

        /// <summary>The biography.</summary>
        public string? Bio { get; set; }

        /// <summary>The location.</summary>
        [JsonPropertyName("loc")]
        public string? Location { get; set; }

        /// <summary>The age as display text, like <c>30 years</c>. Empty, if the user hides it.</summary>
        public string? Age { get; set; }
    }
}
