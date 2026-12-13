namespace SimklNET
{
    internal sealed class HttpClientFactoryProvider(IHttpClientFactory httpClientFactory, string httpClientName) : HttpClientProvider
    {
        internal override HttpClient GetHttpClient(SimklContext context) => httpClientFactory.CreateClient(httpClientName);
    }
}
