namespace SimklNET
{
    /// <summary>
    /// The item of a Simkl redirect: any combination of IDs, or a title, optionally narrowed by type and year.
    /// <para>The more values are set, the more accurate is the match. At least one ID or the title is required.</para>
    /// </summary>
    /// <remarks>
    /// <see href="https://api.simkl.org/api-reference/simkl/redirect">Simkl API Documentation: Resolve any ID and redirect to Simkl</see>
    /// </remarks>
    public record class SimklRedirectParameters
    {
        /// <summary>The Simkl ID.</summary>
        public uint? SimklID { get; set; }

        /// <summary>The IMDB ID (e.g. <c>tt1520211</c>) or the full IMDB URL.</summary>
        public string? IMDBID { get; set; }

        /// <summary>
        /// The TMDB ID. Set <see cref="Type" /> too, because TMDB uses the same IDs for movies and TV shows.
        /// A TMDB show of the <see cref="SimklExternalIDs.TMDB" /> of a title redirects to that title, and <see cref="Season" /> and <see cref="Episode" />
        /// are that TMDB show's numbers: TMDB show <c>74321</c> season 3 episode 18 is Will &amp; Grace season 11 episode 18.
        /// </summary>
        public uint? TMDBID { get; set; }

        /// <summary>The TVDB ID or slug (e.g. <c>153021</c> or <c>the-walking-dead</c>).</summary>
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

        /// <summary>The Crunchyroll ID: the ID of the series (e.g. <c>GRMG8ZQZR</c>) or of an episode. Simkl does not find the slug of a series.</summary>
        public string? CrunchyrollID { get; set; }

        /// <summary>The Netflix ID (<c>movieid</c>). Supported by Simkl in beta.</summary>
        public uint? NetflixID { get; set; }

        /// <summary>The Hulu ID.</summary>
        public uint? HuluID { get; set; }

        /// <summary>The title of the TV show, anime or movie. Without a match, Simkl redirects to its search page.</summary>
        public string? Title { get; set; }

        /// <summary>The release year.</summary>
        public uint? Year { get; set; }

        /// <summary>The type of the item.</summary>
        public SimklRedirectItemType? Type { get; set; }

        /// <summary>
        /// The season number, for the page of an episode. Simkl's default is 1. Movies are ignored, if it is set; anime have no seasons.
        /// <para>Season 0 (the specials) is not supported: Simkl reads it as season 1, so the redirect methods reject it.</para>
        /// </summary>
        public uint? Season { get; set; }

        /// <summary>The episode number, for the page of an episode. Movies are ignored, if it is set.</summary>
        public uint? Episode { get; set; }

        /// <summary>The title of the episode. Only used in the text of <see cref="SimklRedirectTarget.Twitter" />.</summary>
        public string? EpisodeTitle { get; set; }

        /// <summary>Gets, whether an ID or the title is set, which Simkl needs to find the item.</summary>
        internal bool HasItemIdentifier
            => SimklID > 0 || TMDBID > 0 || MALID > 0 || AniDBID > 0 || AniListID > 0 || KitsuID > 0 || LiveChartID > 0
            || AniSearchID > 0 || NetflixID > 0 || HuluID > 0
            || !string.IsNullOrWhiteSpace(IMDBID) || !string.IsNullOrWhiteSpace(TVDBID) || !string.IsNullOrWhiteSpace(AnimePlanetID)
            || !string.IsNullOrWhiteSpace(CrunchyrollID) || !string.IsNullOrWhiteSpace(Title);
    }
}
