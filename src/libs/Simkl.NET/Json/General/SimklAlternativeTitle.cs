using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An alternative title of an item, like a localized or the original title.</summary>
    public record class SimklAlternativeTitle
    {
        /// <summary>The title.</summary>
        public string? Name { get; set; }

        /// <summary>Simkl's internal language code. It is not an ISO 639 code.</summary>
        [JsonPropertyName("lang")]
        public int? LanguageCode { get; set; }

        /// <summary>The kind of title, like <c>official</c> or <c>original</c>. The list of values is open.</summary>
        public string? Type { get; set; }
    }
}
