using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A movie, TV show or anime found by a search by ID.</summary>
    public record class SimklSearchIDResult
    {
        /// <summary>The type of the item.</summary>
        public SimklMediaType? Type { get; set; }

        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>The status, like <c>released</c> or <c>upcoming</c> for movies, and <c>tba</c>, <c>aired</c> or <c>ended</c> for TV shows and anime.</summary>
        public string? Status { get; set; }

        /// <summary>The number of episodes. Only set for TV shows and anime.</summary>
        public uint? TotalEpisodes { get; set; }

        /// <summary>The number of specials. Only set for TV shows and anime.</summary>
        public uint? TotalSpecials { get; set; }

        /// <summary>The anime type. Only set for anime.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The MyAnimeList entry. Only set for anime, which are on MyAnimeList.</summary>
        [JsonPropertyName("mal")]
        public SimklSearchMALEntry? MAL { get; set; }

        /// <summary>The IDs: only <see cref="SimklIDs.Simkl" /> and <see cref="SimklIDs.Slug" />.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
