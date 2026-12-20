using System.Text.Json.Serialization;

namespace SimklNET
{
    /// <summary>
    /// The internal and external identifiers of an item.
    /// <para>In a request, pass as many as you have: Simkl resolves them to the canonical record. <see cref="Simkl" /> is the most reliable.</para>
    /// </summary>
    [JsonConverter(typeof(SimklIDsJsonConverter))]
    public record class SimklIDs
    {
        /// <summary>The Simkl ID.</summary>
        public uint? Simkl { get; set; }

        /// <summary>
        /// The Simkl ID, as named by the trending and calendar files (<c>simkl_id</c>). Only set in responses.
        /// <para>Use <see cref="Simkl" /> in requests.</para>
        /// </summary>
        public uint? SimklID { get; set; }

        /// <summary>The Simkl slug.</summary>
        public string? Slug { get; set; }

        /// <summary>The IMDb ID.</summary>
        public string? IMDB { get; set; }

        /// <summary>
        /// The TMDb ID.
        /// <para>TMDB uses the same IDs for movies and TV shows: for a few anime, it is a movie ID of an OVA, ONA or special, or a TV ID of a movie.</para>
        /// </summary>
        public string? TMDB { get; set; }

        /// <summary>
        /// The TVDB ID or slug.
        /// <para>For some anime movies, it is the ID of the series.</para>
        /// </summary>
        public string? TVDB { get; set; }

        /// <summary>The MyAnimeList ID.</summary>
        public string? MAL { get; set; }

        /// <summary>The AniDB ID.</summary>
        public string? AniDB { get; set; }

        /// <summary>The AniList ID.</summary>
        public string? AniList { get; set; }

        /// <summary>The Kitsu ID.</summary>
        public string? Kitsu { get; set; }

        /// <summary>The aniSearch ID.</summary>
        public string? AniSearch { get; set; }

        /// <summary>The Anime-Planet slug.</summary>
        public string? AnimePlanet { get; set; }

        /// <summary>The LiveChart ID.</summary>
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
        public string? TVDBSlug { get; set; }

        /// <summary>The MyDramaList slug. Only set in responses.</summary>
        public string? MDLSlug { get; set; }

        /// <summary>The Trakt slug.</summary>
        public string? TraktSlug { get; set; }

        /// <summary>The MyDramaList ID (e.g. <c>18452</c>). Only set in responses.</summary>
        public string? MDL { get; set; }

        /// <summary>Gets, whether any ID is set. Simkl treats <c>0</c> and empty IDs as missing.</summary>
        internal bool HasAnyID
            => Simkl > 0 || SimklID > 0
            || HasValue(Slug) || HasValue(IMDB) || HasValue(TMDB) || HasValue(TVDB) || HasValue(MAL) || HasValue(AniDB) || HasValue(AniList)
            || HasValue(Kitsu) || HasValue(AniSearch) || HasValue(AnimePlanet) || HasValue(LiveChart) || HasValue(Letterboxd)
            || HasValue(Netflix) || HasValue(Hulu) || HasValue(Crunchyroll) || HasValue(TVDBSlug) || HasValue(MDLSlug)
            || HasValue(TraktSlug) || HasValue(MDL);

        private static bool HasValue(string? id) => !string.IsNullOrWhiteSpace(id);
    }
}
