using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// The internal and external identifiers of an item.
    /// <para>In a request, pass as many as you have: Simkl resolves them to the canonical record. <see cref="Simkl" /> is the most reliable.</para>
    /// </summary>
    public record class SimklIDs
    {
        /// <summary>The Simkl ID.</summary>
        public uint? Simkl { get; set; }

        /// <summary>
        /// The Simkl ID, as named by the trending and calendar files (<c>simkl_id</c>). Only set in responses.
        /// <para>Use <see cref="Simkl" /> in requests.</para>
        /// </summary>
        [JsonPropertyName("simkl_id")]
        public uint? SimklID { get; set; }

        /// <summary>The Simkl slug.</summary>
        public string? Slug { get; set; }

        /// <summary>The IMDb ID.</summary>
        public string? IMDB { get; set; }

        /// <summary>The TMDb ID.</summary>
        public string? TMDB { get; set; }

        /// <summary>The TVDB ID or slug.</summary>
        public string? TVDB { get; set; }

        /// <summary>The MyAnimeList ID.</summary>
        public string? MAL { get; set; }

        /// <summary>The AniDB ID.</summary>
        [JsonPropertyName("anidb")]
        public string? AniDB { get; set; }

        /// <summary>The AniList ID.</summary>
        [JsonPropertyName("anilist")]
        public string? AniList { get; set; }

        /// <summary>The Kitsu ID.</summary>
        public string? Kitsu { get; set; }

        /// <summary>The aniSearch ID.</summary>
        [JsonPropertyName("anisearch")]
        public string? AniSearch { get; set; }

        /// <summary>The Anime-Planet slug.</summary>
        [JsonPropertyName("animeplanet")]
        public string? AnimePlanet { get; set; }

        /// <summary>The LiveChart ID.</summary>
        [JsonPropertyName("livechart")]
        public string? LiveChart { get; set; }

        /// <summary>The Letterboxd slug.</summary>
        public string? Letterboxd { get; set; }

        /// <summary>The Netflix ID.</summary>
        public string? Netflix { get; set; }

        /// <summary>The Hulu ID.</summary>
        public string? Hulu { get; set; }

        /// <summary>The Crunchyroll ID.</summary>
        public string? Crunchyroll { get; set; }

        /// <summary>The TVDB slug. Only set in responses.</summary>
        [JsonPropertyName("tvdbslug")]
        public string? TVDBSlug { get; set; }

        /// <summary>The MyDramaList slug. Only set in responses.</summary>
        [JsonPropertyName("mdlslug")]
        public string? MDLSlug { get; set; }

        /// <summary>The Trakt slug.</summary>
        [JsonPropertyName("traktslug")]
        public string? TraktSlug { get; set; }

        /// <summary>The TMDB movie ID of an anime. Only set in responses.</summary>
        [JsonPropertyName("tmdbm")]
        public string? TMDBMovie { get; set; }

        /// <summary>The TMDB TV ID of an anime movie. Only set in responses.</summary>
        [JsonPropertyName("tmdbtv")]
        public string? TMDBTV { get; set; }

        /// <summary>The TVDB series ID of an anime movie. Only set in responses.</summary>
        [JsonPropertyName("tvdbtv")]
        public string? TVDBTV { get; set; }

        /// <summary>The TVDB series slug of an anime movie. Only set in responses.</summary>
        [JsonPropertyName("tvdbtvslug")]
        public string? TVDBTVSlug { get; set; }

        /// <summary>The TVDB movie slug of an anime. Only set in responses.</summary>
        [JsonPropertyName("tvdbmslug")]
        public string? TVDBMovieSlug { get; set; }

        /// <summary>The Trakt movie slug of an anime. Only set in responses.</summary>
        [JsonPropertyName("traktmslug")]
        public string? TraktMovieSlug { get; set; }
    }
}
