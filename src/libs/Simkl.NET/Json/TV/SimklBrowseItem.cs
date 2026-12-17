using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>A title of a top list, of the premieres or of a genre.</summary>
    public record class SimklBrowseItem
    {
        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The release year.</summary>
        public int? Year { get; set; }

        /// <summary>
        /// The release date, in UTC. Not set in top lists.
        /// <para>Simkl returns midnight of the release day: in Japan for anime, so the UTC date of an anime is the day before.</para>
        /// </summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? Date { get; set; }

        /// <summary>The path of the title on simkl.com, like <c>/tv/11121/breaking-bad</c>.</summary>
        public string? Url { get; set; }

        /// <summary>The path of the poster image on the Simkl image server.</summary>
        public string? Poster { get; set; }

        /// <summary>The path of the fanart image on the Simkl image server. Only set when browsing by genre.</summary>
        public string? Fanart { get; set; }

        /// <summary>The IDs. <see cref="SimklIDs.SimklID" /> and <see cref="SimklIDs.Slug" /> are always set.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }

        /// <summary>The anime type. Only set for anime, but not in top lists.</summary>
        public SimklAnimeType? AnimeType { get; set; }

        /// <summary>The Simkl rank. Not set in top lists and for upcoming premieres, and <see langword="null" />, if the title is not ranked.</summary>
        public uint? Rank { get; set; }

        /// <summary>The average ratings on Simkl and other sites. Not set for upcoming premieres.</summary>
        public SimklRatings? Ratings { get; set; }

        /// <summary>The number of votes on IMDB, or on MyAnimeList for anime. Only set by <see cref="SimklBestFilter.Voted" />.</summary>
        public uint? Votes { get; set; }

        /// <summary>The number of users who watched the title this month. Only set by <see cref="SimklBestFilter.Watched" />.</summary>
        public uint? Watched { get; set; }
    }
}
