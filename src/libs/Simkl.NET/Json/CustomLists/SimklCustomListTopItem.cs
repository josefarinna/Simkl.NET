using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>One of the first titles of a custom list, as a preview.</summary>
    public record class SimklCustomListTopItem
    {
        /// <summary>The Simkl ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The type of the title.</summary>
        public SimklMediaType? Type { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }
    }
}
