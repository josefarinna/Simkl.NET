#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET
{
    /// <summary>Provides a client, whose handler returns the response of a factory without setting its request.</summary>
    internal sealed class ResponseOnlyHttpClientProvider(Func<HttpResponseMessage> responseFactory) : HttpClientProvider, IDisposable
    {
        private readonly HttpClient _httpClient = new(new ResponseOnlyHandler(responseFactory)) { BaseAddress = new Uri(Constants.Api.BaseURL) };

        internal override HttpClient GetHttpClient(SimklContext context) => _httpClient;

        public void Dispose() => _httpClient.Dispose();

        private sealed class ResponseOnlyHandler(Func<HttpResponseMessage> responseFactory) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(responseFactory());
        }
    }
}
