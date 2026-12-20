using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// The full details of an anime: those of a TV show, and the data, which only anime have.
    /// A property is <see langword="null" />, if Simkl has no data for it.
    /// </summary>
    public record class SimklAnimeDetails : SimklShowDetails
    {
        /// <summary>The English title. <see cref="SimklShowDetails.Title" /> is the original title, often as romanized Japanese.
        /// It can contain HTML entities, like <c>&amp;#039;</c>.</summary>
        [JsonPropertyName("en_title")]
        public string? EnglishTitle { get; set; }

        /// <summary>The anime type.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The season number of a sequel, like 2. The Simkl API documentation doesn't list this property.</summary>
        public uint? Season { get; set; }

        /// <summary>The airing season, like <c>Spring 2013</c>.</summary>
        public string? SeasonNameYear { get; set; }

        /// <summary>The TVDB season numbers, which correspond to the anime.</summary>
        [JsonPropertyName("mapped_tvdb_seasons")]
        public IReadOnlyList<uint>? MappedTVDBSeasons { get; set; }

        /// <summary>The animation studios.</summary>
        public IReadOnlyList<SimklStudio>? Studios { get; set; }

        /// <summary>The related anime, like prequels, sequels and side stories.</summary>
        public IReadOnlyList<SimklAnimeRelation>? Relations { get; set; }

        /// <summary>The alternative titles, like localized titles and synonyms.</summary>
        public IReadOnlyList<SimklAlternativeTitle>? AltTitles { get; set; }
    }
}
