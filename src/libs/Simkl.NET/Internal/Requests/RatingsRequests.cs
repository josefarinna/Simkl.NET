namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    [SimklGetRequest("ratings", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class RatingsGetRequest
    {
        [SimklRequestParameter]
        internal required SimklRatingsType Type { get; set; }

        // "all" or the comma-separated list statuses. Without it, Simkl answers null.
        [SimklRequestQuery("user_watchlist")]
        internal required string UserWatchlist { get; set; }

        // Without a query name, the enum builds the query itself, which joins combined flags.
        [SimklRequestQuery]
        internal SimklRatingsFields? Fields { get; set; }
    }
}
