namespace SimklNET
{
    // -------------------------------------------------------
    // POST Requests
    // -------------------------------------------------------
    [SimklPostRequest("oauth2/token")]
    internal sealed partial class AuthorizationRequest
    {
        [SimklRequestPayload]
        internal required SimklAuthorizationPost SimklAuthorizationPost { get; set; }
    }

    [SimklPostRequest("oauth2/token")]
    internal sealed partial class AuthorizationRefreshRequest
    {
        [SimklRequestPayload]
        internal required SimklAuthorizationRefreshPost SimklAuthorizationRefreshPost { get; set; }
    }

    [SimklPostRequest("oauth2/token")]
    internal sealed partial class AuthorizationPollRequest
    {
        [SimklRequestPayload]
        internal required SimklAuthorizationPollPost SimklAuthorizationPollPost { get; set; }
    }

    [SimklPostRequest("oauth2/revoke")]
    internal sealed partial class AuthorizationRevokeRequest
    {
        [SimklRequestPayload]
        internal required SimklAuthorizationRevokePost SimklAuthorizationRevokePost { get; set; }
    }

    [SimklPostRequest("oauth2/device")]
    internal sealed partial class DeviceRequest
    {
        [SimklRequestPayload]
        internal required SimklDevicePost SimklDevicePost { get; set; }
    }
}
