namespace SimklNET
{
    internal abstract class RequestBase(HttpMethod method, Uri? requestUri) : HttpRequestMessage(method, requestUri)
    {
        internal abstract SimklOAuthRequirement OAuthRequirement { get; }

        internal virtual SimklRequestObjectType RequestObjectType => SimklRequestObjectType.None;

        internal RequestFlags Flags { get; set; }

        internal virtual string ObjectID => string.Empty;

        internal abstract void BuildUri();

        internal virtual void Validate() { }
    }

    internal record struct RequestFlags
    {
        internal bool IsDeviceRequest { get; set; }

        internal bool IsAuthorizationRequest { get; set; }

        internal bool IsAuthorizationTokenRequest { get; set; }

        internal bool IsAuthorizationRevokeRequest { get; set; }
    }
}
