using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The releases of a movie in a country.</summary>
    public record class SimklMovieReleases
    {
        /// <summary>The two-letter code of the country, like <c>US</c>.</summary>
        [JsonPropertyName("iso_3166_1")]
        public string? Country { get; set; }

        /// <summary>The releases in the country, like in theaters, digital and on DVD or Blu-ray.</summary>
        [JsonPropertyName("results")]
        public IReadOnlyList<SimklMovieRelease>? Releases { get; set; }
    }
}
