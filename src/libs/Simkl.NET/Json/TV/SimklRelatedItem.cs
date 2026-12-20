using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A movie, TV show or anime, which is related to a title: recommended by its viewers, or with the same genres.</summary>
    public record class SimklRelatedItem
    {
        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The English title. Only set for anime, if it differs from <see cref="Title" />.</summary>
        [JsonPropertyName("en_title")]
        public string? EnglishTitle { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>The release date, in UTC. Only set for the top items of a franchise.</summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? ReleaseDate { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>The path of the fanart image on the Simkl image server.</summary>
        public string? Fanart { get; set; }

        /// <summary>The path of the logo image, for <c>https://simkl.in/logos/{logo}_w.avif</c>.</summary>
        public string? Logo { get; set; }

        /// <summary>The type, which can differ from the type of the requested title.</summary>
        public SimklMediaType? Type { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>
        /// The share of this title in all recommendations, like <c>24%</c>. Only set for recommendations,
        /// and <see langword="null" />, if the requested title has too few of them.
        /// </summary>
        public string? UsersPercent { get; set; }

        /// <summary>The number of users who recommended this title. Only set for recommendations.</summary>
        public uint? UsersCount { get; set; }

        /// <summary>The IDs. <see cref="SimklIDs.Simkl" /> is always set.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
