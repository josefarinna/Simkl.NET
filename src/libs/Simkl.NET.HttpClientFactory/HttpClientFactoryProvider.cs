namespace SimklNET
{
    internal sealed class HttpClientFactoryProvider(IHttpClientFactory httpClientFactory, string httpClientName) : HttpClientProvider
    {
        /// <summary>The suffix of the name of the HTTP client, which doesn't follow redirects.</summary>
        internal const string NonRedirectingNameSuffix = ".NonRedirecting";

        internal override HttpClient GetHttpClient(SimklContext context) => httpClientFactory.CreateClient(httpClientName);

        internal override HttpClient GetNonRedirectingHttpClient(SimklContext context)
            => httpClientFactory.CreateClient(httpClientName + NonRedirectingNameSuffix);
    }
}
