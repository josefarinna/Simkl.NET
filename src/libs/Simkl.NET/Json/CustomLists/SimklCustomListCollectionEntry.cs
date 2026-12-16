using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A custom list of a collection.</summary>
    public record class SimklCustomListCollectionEntry
    {
        /// <summary>The list ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The list name.</summary>
        public string? Name { get; set; }

        /// <summary>The type of the titles of the list.</summary>
        public SimklCustomListMediaType? MediaType { get; set; }
    }
}
