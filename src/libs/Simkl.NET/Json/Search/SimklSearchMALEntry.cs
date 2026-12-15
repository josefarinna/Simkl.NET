using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The MyAnimeList entry of an anime.</summary>
    public record class SimklSearchMALEntry
    {
        /// <summary>The MyAnimeList ID.</summary>
        [JsonPropertyName("id")]
        public uint? ID { get; set; }

        /// <summary>The MyAnimeList type, like <c>tv</c> or <c>movie</c>.</summary>
        public string? Type { get; set; }
    }
}
