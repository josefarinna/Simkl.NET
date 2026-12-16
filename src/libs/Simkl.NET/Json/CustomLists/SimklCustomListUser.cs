using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A Simkl user of a custom list: the owner or a collaborator.</summary>
    public record class SimklCustomListUser
    {
        /// <summary>The user ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The user name.</summary>
        public string? Name { get; set; }

        /// <summary>The URL of the avatar (100 pixels).</summary>
        public string? Avatar { get; set; }
    }
}
