namespace SimklNET
{
    /// <summary>
    /// The item of a search by ID: any combination of IDs, or a title, optionally narrowed by year.
    /// <para>At least one ID or the title is required. A title, which matches more than one item, finds nothing.</para>
    /// </summary>
    /// <remarks>
    /// <see href="https://api.simkl.org/api-reference/simkl/search-by-id">Simkl API Documentation: Find by external ID</see>
    /// </remarks>
    public record class SimklSearchIDParameters
    {
        /// <summary>The Simkl ID.</summary>
        public uint? SimklID { get; set; }

        /// <summary>The IMDB ID (e.g. <c>tt1375666</c>) or the full IMDB URL.</summary>
        public string? IMDBID { get; set; }

        /// <summary>The TMDB ID. Set <see cref="Type" /> too, because TMDB uses the same IDs for movies and TV shows.</summary>
        public uint? TMDBID { get; set; }

        /// <summary>The type of the item with the <see cref="TMDBID" />. It is only used with the TMDB ID.</summary>
        public SimklSearchIDType? Type { get; set; }

        /// <summary>The TVDB ID or slug (e.g. <c>79349</c> or <c>dexter</c>).</summary>
        public string? TVDBID { get; set; }

        /// <summary>The MyAnimeList ID.</summary>
        public uint? MALID { get; set; }

        /// <summary>The AniDB ID.</summary>
        public uint? AniDBID { get; set; }

        /// <summary>The AniList ID.</summary>
        public uint? AniListID { get; set; }

        /// <summary>The Kitsu ID.</summary>
        public uint? KitsuID { get; set; }

        /// <summary>The LiveChart ID.</summary>
        public uint? LiveChartID { get; set; }

        /// <summary>The aniSearch ID.</summary>
        public uint? AniSearchID { get; set; }

        /// <summary>The Anime-Planet slug (e.g. <c>one-piece</c>).</summary>
        public string? AnimePlanetID { get; set; }

        /// <summary>The Anime News Network ID.</summary>
        public uint? AnimeNewsNetworkID { get; set; }

        /// <summary>The Crunchyroll ID: the ID of the series (e.g. <c>GRMG8ZQZR</c>) or of an episode. Simkl does not find the slug of a series.</summary>
        public string? CrunchyrollID { get; set; }

        /// <summary>The Netflix ID. Supported by Simkl in beta.</summary>
        public uint? NetflixID { get; set; }

        /// <summary>The Hulu ID.</summary>
        public uint? HuluID { get; set; }

        /// <summary>The Trakt slug of a TV show or an anime (e.g. <c>dexter</c>). Simkl does not find the slugs of movies.</summary>
        public string? TraktSlug { get; set; }

        /// <summary>The Letterboxd slug (e.g. <c>inception</c>).</summary>
        public string? LetterboxdID { get; set; }

        /// <summary>The MyDramaList ID (e.g. <c>18452</c>), without the slug.</summary>
        public string? MyDramaListID { get; set; }

        /// <summary>The title of the movie, TV show or anime.</summary>
        public string? Title { get; set; }

        /// <summary>The release year, which narrows the <see cref="Title" />.</summary>
        public uint? Year { get; set; }

        /// <summary>Gets, whether an ID or the title is set, which Simkl needs to find the item.</summary>
        internal bool HasItemIdentifier
            => SimklID > 0 || TMDBID > 0 || MALID > 0 || AniDBID > 0 || AniListID > 0 || KitsuID > 0 || LiveChartID > 0
            || AniSearchID > 0 || AnimeNewsNetworkID > 0 || NetflixID > 0 || HuluID > 0
            || !string.IsNullOrWhiteSpace(IMDBID) || !string.IsNullOrWhiteSpace(TVDBID) || !string.IsNullOrWhiteSpace(AnimePlanetID)
            || !string.IsNullOrWhiteSpace(CrunchyrollID) || !string.IsNullOrWhiteSpace(TraktSlug) || !string.IsNullOrWhiteSpace(LetterboxdID)
            || !string.IsNullOrWhiteSpace(MyDramaListID) || !string.IsNullOrWhiteSpace(Title);
    }
}
