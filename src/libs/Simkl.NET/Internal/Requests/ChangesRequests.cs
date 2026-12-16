namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    [SimklGetRequest("changes", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class ChangesGetRequest
    {
        [SimklRequestQuery("date_from")]
        internal DateTime? DateFrom { get; set; }

        // Without a query name, the enum builds the query itself, which joins combined flags.
        [SimklRequestQuery]
        internal SimklChangesType? Type { get; set; }
    }
}
