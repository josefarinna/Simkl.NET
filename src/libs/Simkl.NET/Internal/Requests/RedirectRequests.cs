namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    [SimklGetRequest("redirect")]
    internal sealed partial class RedirectGetRequest
    {
        [SimklRequestQuery("to")]
        internal SimklRedirectTarget To { get; set; }

        [SimklRequestQuery("simkl")]
        internal uint? SimklID { get; set; }

        [SimklRequestQuery("imdb")]
        internal string? IMDBID { get; set; }

        [SimklRequestQuery("tmdb")]
        internal uint? TMDBID { get; set; }

        [SimklRequestQuery("tvdb")]
        internal string? TVDBID { get; set; }

        [SimklRequestQuery("mal")]
        internal uint? MALID { get; set; }

        [SimklRequestQuery("anidb")]
        internal uint? AniDBID { get; set; }

        [SimklRequestQuery("anilist")]
        internal uint? AniListID { get; set; }

        [SimklRequestQuery("kitsu")]
        internal uint? KitsuID { get; set; }

        [SimklRequestQuery("livechart")]
        internal uint? LiveChartID { get; set; }

        [SimklRequestQuery("anisearch")]
        internal uint? AniSearchID { get; set; }

        [SimklRequestQuery("animeplanet")]
        internal string? AnimePlanetID { get; set; }

        [SimklRequestQuery("crunchyroll")]
        internal string? CrunchyrollID { get; set; }

        [SimklRequestQuery("netflix")]
        internal uint? NetflixID { get; set; }

        [SimklRequestQuery("hulu")]
        internal uint? HuluID { get; set; }

        [SimklRequestQuery("title")]
        internal string? Title { get; set; }

        [SimklRequestQuery("year")]
        internal uint? Year { get; set; }

        [SimklRequestQuery("type")]
        internal SimklRedirectItemType? Type { get; set; }

        [SimklRequestQuery("season")]
        internal uint? Season { get; set; }

        [SimklRequestQuery("episode")]
        internal uint? Episode { get; set; }

        [SimklRequestQuery("ep_title")]
        internal string? EpisodeTitle { get; set; }

        /// <summary>The redirect is read from the response, so the HTTP client must not follow it.</summary>
        internal override bool FollowsRedirects => false;
    }
}
