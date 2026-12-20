using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// An entry of another site, which holds a part of a Simkl title, with the Simkl seasons and episodes it covers.
    /// The items of <see cref="Seasons" /> and <see cref="ExternalSeasons" />, and of <see cref="Episodes" /> and <see cref="ExternalEpisodes" />, pair item by item.
    /// </summary>
    /// <remarks>
    /// For example, TMDB show <c>74321</c> holds the Simkl seasons 9 to 11 of Will &amp; Grace as its seasons 1 to 3.
    /// On anime, season 1 has the regular episodes and season 0 the specials.
    /// </remarks>
    public record class SimklExternalTitlePart
    {
        /// <summary>The ID of the entry on the other site, like the TMDB show ID.</summary>
        [JsonPropertyName("ext_id")]
        public string? ExternalID { get; set; }

        /// <summary>The Simkl seasons, which the entry covers.</summary>
        public IReadOnlyList<SimklNumberRange>? Seasons { get; set; }

        /// <summary>
        /// The Simkl episodes of the one season in <see cref="Seasons" />, which the entry covers.
        /// <see langword="null" />, if the entry covers whole seasons.
        /// </summary>
        public IReadOnlyList<SimklNumberRange>? Episodes { get; set; }

        /// <summary>The matching seasons of the entry. <see langword="null" /> for MyAnimeList, which has no seasons.</summary>
        [JsonPropertyName("ext_seasons")]
        public IReadOnlyList<SimklNumberRange>? ExternalSeasons { get; set; }

        /// <summary>The matching episodes of the entry. <see langword="null" />, if the entry covers whole seasons.</summary>
        [JsonPropertyName("ext_episodes")]
        public IReadOnlyList<SimklNumberRange>? ExternalEpisodes { get; set; }
    }
}
