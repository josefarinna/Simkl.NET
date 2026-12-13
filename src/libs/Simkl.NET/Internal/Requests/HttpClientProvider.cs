using System.Net.Http.Headers;

#if !NETSTANDARD2_0
using System.Net.Mime;
#endif

namespace SimklNET
{
    internal abstract class HttpClientProvider
    {
        internal abstract HttpClient GetHttpClient(SimklContext context);

        internal static void ConfigureHttpClient(HttpClient httpClient, Uri baseAddress)
        {
            httpClient.BaseAddress = baseAddress;

#if NETSTANDARD2_0
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(Constants.MediaTypeNames.ApplicationJson));
#else
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
#endif
        }

        protected static HttpClient CreateHttpClient(HttpMessageHandler handler, SimklContext context)
        {
            var httpClient = new HttpClient(handler, disposeHandler: false);
            ConfigureHttpClient(httpClient, context.BaseUri);
            return httpClient;
        }
    }

    /// <summary>
    /// Default provider, owned by a single <see cref="SimklContext" />.
    /// <para>
    /// All instances share one static <see cref="HttpMessageHandler" />, which holds the connection pool, so sockets are reused
    /// across clients. The <see cref="HttpClient" /> instance itself is cached per provider instance and is collected
    /// together with its context.
    /// </para>
    /// </summary>
    internal sealed class DefaultHttpClientProvider : HttpClientProvider
    {
#if NET5_0_OR_GREATER
        // Recycle pooled connections periodically, so DNS changes are picked up by the long-lived shared handler.
        private static readonly SocketsHttpHandler s_sharedHandler = new() { PooledConnectionLifetime = TimeSpan.FromMinutes(2) };
#else
        private static readonly HttpClientHandler s_sharedHandler = new();
#endif

        private HttpClient? _httpClient;

        internal override HttpClient GetHttpClient(SimklContext context)
            => LazyInitializer.EnsureInitialized(ref _httpClient, () => CreateHttpClient(s_sharedHandler, context))!;
    }
}
