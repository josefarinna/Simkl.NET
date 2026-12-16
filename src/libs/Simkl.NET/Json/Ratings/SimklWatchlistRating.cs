using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The average rating of a title in the user's lists on a site.</summary>
    public record class SimklWatchlistRating
    {
        /// <summary>The average rating (0-10).</summary>
        public float? Rating { get; set; }

        /// <summary>The number of votes.</summary>
        public uint? Votes { get; set; }

        /// <summary>The rank on the site. Only set for the MyAnimeList rating.</summary>
        public uint? Rank { get; set; }

        /// <summary>The share of users who dropped the title, like <c>3.1%</c>. Only set for the Simkl rating.</summary>
        [JsonPropertyName("droprate")]
        public string? DropRate { get; set; }
    }
}
