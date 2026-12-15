using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// A random movie, TV show or anime.
    /// <para>The IDs and URLs of Netflix, Crunchyroll and Hulu are only set, if the item was picked from that service.</para>
    /// </summary>
    public record class SimklRandomItem
    {
        /// <summary>The Simkl ID.</summary>
        [JsonPropertyName("simkl_id")]
        public uint? SimklID { get; set; }

        /// <summary>The URL of the item on simkl.com.</summary>
        [JsonPropertyName("simkl_url")]
        public string? SimklUrl { get; set; }

        /// <summary>The Netflix ID.</summary>
        [JsonPropertyName("netflix_id")]
        public string? NetflixID { get; set; }

        /// <summary>The URL of the item on Netflix.</summary>
        [JsonPropertyName("netflix_url")]
        public string? NetflixUrl { get; set; }

        /// <summary>The Crunchyroll slug.</summary>
        [JsonPropertyName("crunchy_id")]
        public string? CrunchyrollID { get; set; }

        /// <summary>The URL of the item on Crunchyroll.</summary>
        [JsonPropertyName("crunchy_url")]
        public string? CrunchyrollUrl { get; set; }

        /// <summary>The Hulu ID.</summary>
        [JsonPropertyName("hulu_id")]
        public string? HuluID { get; set; }

        /// <summary>The URL of the item on Hulu.</summary>
        [JsonPropertyName("hulu_url")]
        public string? HuluUrl { get; set; }
    }
}
