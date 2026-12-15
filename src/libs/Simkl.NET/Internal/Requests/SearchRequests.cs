namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    [SimklGetRequest("search", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SearchTextGetRequest
    {
        [SimklRequestParameter]
        internal required SimklSearchType Type { get; set; }

        [SimklRequestQuery("q")]
        internal required string Query { get; set; }

        [SimklRequestQuery("extended")]
        internal string? Extended { get; set; }

        [SimklRequestQuery]
        internal SimklSearchSortOrder? Sort { get; set; }

        [SimklRequestQuery("page")]
        internal uint? Page { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }
    }

    [SimklGetRequest("search/id", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SearchIDGetRequest
    {
        [SimklRequestQuery("simkl")]
        internal uint? SimklID { get; set; }

        [SimklRequestQuery("imdb")]
        internal string? IMDBID { get; set; }

        [SimklRequestQuery("tmdb")]
        internal uint? TMDBID { get; set; }

        [SimklRequestQuery]
        internal SimklSearchIDType? Type { get; set; }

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

        [SimklRequestQuery("ann")]
        internal uint? AnimeNewsNetworkID { get; set; }

        [SimklRequestQuery("crunchyroll")]
        internal string? CrunchyrollID { get; set; }

        [SimklRequestQuery("netflix")]
        internal uint? NetflixID { get; set; }

        [SimklRequestQuery("hulu")]
        internal uint? HuluID { get; set; }

        [SimklRequestQuery("traktslug")]
        internal string? TraktSlug { get; set; }

        [SimklRequestQuery("letterboxd")]
        internal string? LetterboxdID { get; set; }

        [SimklRequestQuery("mdl")]
        internal string? MyDramaListID { get; set; }

        [SimklRequestQuery("title")]
        internal string? Title { get; set; }

        [SimklRequestQuery("year")]
        internal uint? Year { get; set; }
    }

    // Simkl documents a POST with a JSON body, but it ignores the body and reads the filters from the query, which GET sends as well.
    [SimklGetRequest("search/random", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SearchRandomGetRequest
    {
        [SimklRequestQuery]
        internal SimklRandomService? Service { get; set; }

        [SimklRequestQuery("type")]
        internal string? Type { get; set; }

        [SimklRequestQuery("genre")]
        internal string? Genre { get; set; }

        [SimklRequestQuery("country")]
        internal string? Country { get; set; }

        [SimklRequestQuery("year_from")]
        internal uint? YearFrom { get; set; }

        [SimklRequestQuery("year_to")]
        internal uint? YearTo { get; set; }

        [SimklRequestQuery("rating_from")]
        internal uint? RatingFrom { get; set; }

        [SimklRequestQuery("rating_to")]
        internal uint? RatingTo { get; set; }

        [SimklRequestQuery("rank_limit")]
        internal uint? RankLimit { get; set; }

        [SimklRequestQuery("limit")]
        internal required uint Limit { get; set; }
    }

    // -------------------------------------------------------
    // POST Requests
    // -------------------------------------------------------

    [SimklPostRequest("search/file", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class SearchFilePostRequest
    {
        [SimklRequestPayload]
        internal required SimklSearchFilePost SimklSearchFilePost { get; set; }
    }
}
