namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    // The details and the episodes are public and cached by Simkl ID, so they don't need the user's token, unlike the lists below.
    [SimklGetRequest("anime/{animeID:uint!!}")]
    internal sealed partial class AnimeDetailsGetRequest
    {
    }

    [SimklGetRequest("anime/episodes/{animeID:uint!!}")]
    internal sealed partial class AnimeEpisodesGetRequest
    {
    }

    [SimklGetRequest("anime/airing", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class AnimeAiringGetRequest
    {
        [SimklRequestQuery("date")]
        internal string? Date { get; set; }

        [SimklRequestQuery]
        internal SimklAiringSortOrder? Sort { get; set; }
    }

    [SimklGetRequest("anime/premieres/{filter:SimklPremieresFilter!!}", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class AnimePremieresGetRequest
    {
        [SimklRequestQuery]
        internal SimklPremieresAnimeType? Type { get; set; }

        [SimklRequestQuery("page")]
        internal uint? Page { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }
    }

    [SimklGetRequest("anime/best/{filter:SimklBestFilter!!}", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class AnimeBestGetRequest
    {
        [SimklRequestQuery]
        internal SimklBestAnimeType? Type { get; set; }
    }

    [SimklGetRequest("anime/genres/{genre!!}/{type:SimklGenresAnimeType!!}/{network!!}/{year!!}/{sort:SimklGenresSortOrder!!}",
        OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class AnimeGenresGetRequest
    {
        [SimklRequestQuery("page")]
        internal uint? Page { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }
    }
}
