namespace SimklNET
{
    // -------------------------------------------------------
    // POST Requests
    // -------------------------------------------------------

    [SimklPostRequest("scrobble/start", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class ScrobbleStartPostRequest
    {
        [SimklRequestPayload]
        internal required SimklScrobblePost SimklScrobblePost { get; set; }

        [SimklRequestQuery("min_progress")]
        internal uint? MinProgress { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.Scrobble;
    }

    [SimklPostRequest("scrobble/pause", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class ScrobblePausePostRequest
    {
        [SimklRequestPayload]
        internal required SimklScrobblePost SimklScrobblePost { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.Scrobble;
    }

    [SimklPostRequest("scrobble/stop", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class ScrobbleStopPostRequest
    {
        [SimklRequestPayload]
        internal required SimklScrobblePost SimklScrobblePost { get; set; }

        [SimklRequestQuery("allow_rewatch")]
        internal string? AllowRewatch { get; set; }

        [SimklRequestQuery("min_progress")]
        internal uint? MinProgress { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.Scrobble;
    }

    [SimklPostRequest("scrobble/checkin", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class ScrobbleCheckinPostRequest
    {
        [SimklRequestPayload]
        internal required SimklScrobblePost SimklScrobblePost { get; set; }

        [SimklRequestQuery("allow_rewatch")]
        internal string? AllowRewatch { get; set; }

        [SimklRequestQuery("min_progress")]
        internal uint? MinProgress { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.Scrobble;
    }

    [SimklPostRequest("scrobble/cancel", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class ScrobbleCancelPostRequest
    {
        [SimklRequestPayload]
        internal required SimklScrobblePost SimklScrobblePost { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.Scrobble;
    }
}
