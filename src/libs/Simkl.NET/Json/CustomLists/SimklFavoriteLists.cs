using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The favorite lists of the user, one per media type. A list is <see langword="null" />, if it was not changed or does not exist.</summary>
    public record class SimklFavoriteLists
    {
        /// <summary>The favorite movies.</summary>
        public SimklCustomListSummary? Movies { get; set; }

        /// <summary>The favorite TV shows.</summary>
        [JsonPropertyName("tv")]
        public SimklCustomListSummary? TV { get; set; }

        /// <summary>The favorite anime.</summary>
        public SimklCustomListSummary? Anime { get; set; }
    }
}
