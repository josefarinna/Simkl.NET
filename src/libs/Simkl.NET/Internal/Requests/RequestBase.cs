namespace SimklNET
{
    internal abstract class RequestBase(HttpMethod method, Uri? requestUri) : HttpRequestMessage(method, requestUri)
    {
        internal abstract SimklOAuthRequirement OAuthRequirement { get; }

        internal virtual SimklRequestObjectType RequestObjectType => SimklRequestObjectType.None;

        internal RequestFlags Flags { get; set; }

        internal virtual string ObjectID => string.Empty;

        /// <summary>Whether the request reads a static file from the data CDN (<c>data.simkl.in</c>), instead of the API.</summary>
        internal virtual bool IsDataRequest => false;

        /// <summary>Whether the HTTP client may follow a redirect of the response. Requests, which read the redirect itself, return <see langword="false" />.</summary>
        internal virtual bool FollowsRedirects => true;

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
