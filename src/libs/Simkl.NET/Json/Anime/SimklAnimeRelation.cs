using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An anime, which is related to another anime, like its sequel.</summary>
    public record class SimklAnimeRelation
    {
        /// <summary>The original title, often as romanized Japanese.</summary>
        public string? Title { get; set; }

        /// <summary>The English title.</summary>
        [JsonPropertyName("en_title")]
        public string? EnglishTitle { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>The path of the fanart image on the Simkl image server.</summary>
        public string? Fanart { get; set; }

        /// <summary>The path of the logo image, for <c>https://simkl.in/logos/{logo}_w.avif</c>.</summary>
        public string? Logo { get; set; }

        /// <summary>The anime type.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The relation, like <c>prequel</c>, <c>sequel</c>, <c>side story</c> or <c>summary</c>. The list of values is open.</summary>
        public string? RelationType { get; set; }

        /// <summary>Whether the anime are directly related, and not only by another anime.</summary>
        public bool? IsDirect { get; set; }

        /// <summary>The IDs. <see cref="SimklIDs.Simkl" /> is always set.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
