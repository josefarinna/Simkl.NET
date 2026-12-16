using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A title, which was not added, because its media type doesn't match the list.</summary>
    public record class SimklCustomListWrongTypeItem
    {
        /// <summary>The IDs: only <see cref="SimklIDs.Simkl" />.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The actual type of the title.</summary>
        public SimklMediaType? Type { get; set; }
    }
}
