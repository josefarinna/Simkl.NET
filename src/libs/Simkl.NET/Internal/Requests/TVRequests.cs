namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    // The details and the episodes are public and cached by Simkl ID, so they don't need the user's token, unlike the lists below.
    [SimklGetRequest("tv/{showID:uint!!}")]
    internal sealed partial class TVShowGetRequest
    {
    }

    [SimklGetRequest("tv/episodes/{showID:uint!!}")]
    internal sealed partial class TVEpisodesGetRequest
    {
    }

    [SimklGetRequest("tv/airing", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class TVAiringGetRequest
    {
        [SimklRequestQuery("date")]
        internal string? Date { get; set; }

        [SimklRequestQuery]
        internal SimklAiringSortOrder? Sort { get; set; }
    }

    [SimklGetRequest("tv/premieres/{filter:SimklPremieresFilter!!}", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class TVPremieresGetRequest
    {
        [SimklRequestQuery]
        internal SimklPremieresTVType? Type { get; set; }

        [SimklRequestQuery("page")]
        internal uint? Page { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }
    }

    [SimklGetRequest("tv/best/{filter:SimklBestFilter!!}", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class TVBestGetRequest
    {
        [SimklRequestQuery]
        internal SimklBestTVType? Type { get; set; }
    }

    [SimklGetRequest("tv/genres/{genre!!}/{type:SimklGenresTVType!!}/{country!!}/{network!!}/{year!!}/{sort:SimklGenresSortOrder!!}",
        OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class TVGenresGetRequest
    {
        [SimklRequestQuery("page")]
        internal uint? Page { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }
    }
}
