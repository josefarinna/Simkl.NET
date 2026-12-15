namespace SimklNET
{
    // -------------------------------------------------------
    // GET Requests
    // -------------------------------------------------------

    [SimklGetRequest("sync/playback", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class PlaybackGetRequest
    {
        [SimklRequestParameter]
        internal SimklPlaybackItemType? Type { get; set; }

        [SimklRequestQuery("limit")]
        internal uint? Limit { get; set; }

        [SimklRequestQuery("hide_watched")]
        internal bool? HideWatched { get; set; }

        [SimklRequestQuery("date_from")]
        internal DateTime? DateFrom { get; set; }

        [SimklRequestQuery("date_to")]
        internal DateTime? DateTo { get; set; }
    }

    // -------------------------------------------------------
    // DELETE Requests
    // -------------------------------------------------------

    [SimklDeleteRequest("sync/playback", OAuthRequirement = SimklOAuthRequirement.Required)]
    internal sealed partial class PlaybackDeleteRequest
    {
        [SimklRequestParameter]
        internal required uint PlaybackID { get; set; }

        internal override SimklRequestObjectType RequestObjectType => SimklRequestObjectType.Playback;

        internal override string ObjectID => PlaybackID.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
