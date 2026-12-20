using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>An episode of an episode list.</summary>
    public record class SimklEpisode
    {
        /// <summary>The title.</summary>
        public string? Title { get; set; }

        /// <summary>The description.</summary>
        public string? Description { get; set; }

        /// <summary>The runtime in minutes.</summary>
        public uint? Runtime { get; set; }

        /// <summary>The season number. Specials have season 0, and the regular episodes of anime have none.</summary>
        public uint? Season { get; set; }

        /// <summary>The episode number in the season, or of the anime.</summary>
        [JsonPropertyName("episode")]
        public uint? Number { get; set; }

        /// <summary>The type of the episode.</summary>
        public SimklEpisodeType? Type { get; set; }

        /// <summary>Whether the episode is a finale. <see langword="null" />, if it is no finale.</summary>
        public SimklFinaleType? FinaleType { get; set; }

        /// <summary>The TVDB season and episode numbers. Only set for anime episodes, which Simkl can map to TVDB.</summary>
        [JsonPropertyName("tvdb")]
        public SimklSyncTVDBEpisodeNumber? TVDB { get; set; }

        /// <summary>
        /// The TMDB season and episode numbers. <see langword="null" />, if no TMDB episode is linked.
        /// They are numbers of the TMDB show in <see cref="SimklExternalIDs.TMDB" />, which lists the episode, or else of the show in <see cref="SimklIDs.TMDB" />.
        /// </summary>
        [JsonPropertyName("tmdb")]
        public SimklSyncEpisodeNumber? TMDB { get; set; }

        /// <summary>Whether the episode has aired.</summary>
        public bool? Aired { get; set; }

        /// <summary>The path of the still image on the Simkl image server.</summary>
        [JsonPropertyName("img")]
        public string? Image { get; set; }

        /// <summary>The air date, in UTC.</summary>
        [JsonConverter(typeof(SimklDataDateTimeJsonConverter))]
        public DateTime? Date { get; set; }

        /// <summary>The ratings. Only <see cref="SimklRatings.IMDB" /> is set, without a rating and votes, if IMDB has none.</summary>
        public SimklRatings? Ratings { get; set; }

        /// <summary>The IDs. Only <see cref="SimklIDs.SimklID" /> is set, with the Simkl ID of the episode.</summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
