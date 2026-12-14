using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The trending movies, TV shows and anime of a period, each sorted by rank.</summary>
    public record class SimklTrending
    {
        /// <summary>The trending movies.</summary>
        public IReadOnlyList<SimklCatalogItem>? Movies { get; set; }

        /// <summary>The trending TV shows.</summary>
        [JsonPropertyName("tv")]
        public IReadOnlyList<SimklCatalogItem>? Shows { get; set; }

        /// <summary>The trending anime.</summary>
        public IReadOnlyList<SimklCatalogItem>? Anime { get; set; }
    }
}
