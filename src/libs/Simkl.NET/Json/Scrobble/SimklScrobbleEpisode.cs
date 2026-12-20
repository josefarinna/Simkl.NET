using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// The episode of a scrobble.
    /// <para>
    /// In a request, set <see cref="Season" /> and <see cref="Number" />, or <see cref="IDs" />. Anime with their own IDs
    /// (AniDB, MAL, AniList, ...) number the episodes of each season from 1, so they only need <see cref="Number" />.
    /// </para>
    /// </summary>
    public record class SimklScrobbleEpisode
    {
        /// <summary>The season number. Season 0 has the specials.</summary>
        public uint? Season { get; set; }

        /// <summary>The episode number, starting with 1.</summary>
        public uint? Number { get; set; }

        /// <summary>The episode title, or <c>Episode N</c> if there is none. Only set in responses.</summary>
        public string? Title { get; set; }

        /// <summary>The TVDB season number. Only set in responses for anime, if it differs from the AniDB numbering.</summary>
        [JsonPropertyName("tvdb_season")]
        public uint? TVDBSeason { get; set; }

        /// <summary>The TVDB episode number. Only set in responses for anime, if it differs from the AniDB numbering.</summary>
        [JsonPropertyName("tvdb_number")]
        public uint? TVDBNumber { get; set; }

        /// <summary>
        /// The episode IDs. Only <see cref="SimklIDs.TMDB" />, <see cref="SimklIDs.TVDB" /> and <see cref="SimklIDs.AniDB" /> are used,
        /// and the show or anime is still required: Simkl answers <c>404</c> if the episode is not one of its episodes.
        /// They take precedence over <see cref="Season" /> and <see cref="Number" />, but can be re-issued, so prefer the numbers.
        /// <para>For TMDB numbers instead of TMDB IDs, set <see cref="SimklShow.UseTMDBSeasons" /> of the show.</para>
        /// </summary>
        [JsonPropertyName("ids")]
        public SimklIDs? IDs { get; set; }
    }
}
