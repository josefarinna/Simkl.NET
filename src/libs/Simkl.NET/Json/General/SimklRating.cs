using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>The average rating of an item on a site.</summary>
    public record class SimklRating
    {
        /// <summary>The average rating, from 1 to 10. <see langword="null" /> or 0, if the site has no rating.</summary>
        [JsonConverter(typeof(SimklRatingValueJsonConverter))]
        public float? Rating { get; set; }

        /// <summary>The number of votes.</summary>
        public uint? Votes { get; set; }

        /// <summary>The rank on the site. Only set for the MyAnimeList rating of a text search and of the anime details.</summary>
        public uint? Rank { get; set; }

        /// <summary>The share of users who dropped the item, like <c>2.7%</c>. Only set for the Simkl rating of the titles of a custom list.</summary>
        public string? DropRate { get; set; }
    }
}
