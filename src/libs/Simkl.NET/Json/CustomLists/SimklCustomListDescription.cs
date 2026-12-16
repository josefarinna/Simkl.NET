using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The description of a custom list. In a post, an empty string clears a text.</summary>
    public record class SimklCustomListDescription
    {
        /// <summary>The short description, up to 140 characters.</summary>
        [JsonPropertyName("short")]
        public string? ShortDescription { get; set; }

        /// <summary>The full description.</summary>
        [JsonPropertyName("full")]
        public string? FullDescription { get; set; }
    }
}
