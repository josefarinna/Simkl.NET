using System.Net;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET
{
    public static class ModuleTestUtility
    {
        public static SimklClient GetClient(string requestUri, string responseContent)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseURL);
            httpClientProvider.SetupMockResponse(requestUri, responseContent);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static SimklClient GetClient(string requestUri, string responseContent, uint? page, uint? pageCount,
            uint? limit, uint? itemCount)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseURL);
            httpClientProvider.SetupMockResponse(requestUri, responseContent, page, pageCount, limit, itemCount);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static SimklClient GetClient(string requestUri, HttpStatusCode statusCode)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseURL);
            httpClientProvider.SetupMockResponse(requestUri, statusCode);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static SimklClient GetClient(string requestUri, Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseURL);
            httpClientProvider.SetupMockResponse(requestUri, responseFactory);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        /// <summary>Gets a client, which answers a request with the given asynchronous factory, e.g. to simulate a slow request.</summary>
        public static SimklClient GetAsyncClient(string requestUri, Func<HttpRequestMessage, Task<HttpResponseMessage>> responseFactory)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseURL);
            httpClientProvider.SetupAsyncMockResponse(requestUri, responseFactory);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        /// <summary>
        /// Gets a client, whose handler answers every request with the given factory and, unlike the mocks, doesn't set the request of
        /// the response, like a custom handler can do.
        /// </summary>
        public static SimklClient GetClientWithoutRequestMessage(Func<HttpResponseMessage> responseFactory)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            client.HttpClientProvider = new ResponseOnlyHttpClientProvider(responseFactory);
            return client;
        }

        /// <summary>Gets a client, which answers a request for a static file of the data CDN (<c>data.simkl.in</c>).</summary>
        public static SimklClient GetDataClient(string requestUri, string responseContent)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseDataURL);
            httpClientProvider.SetupMockResponse(requestUri, responseContent);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        /// <summary>Gets a client, which answers a request for a static file of the data CDN (<c>data.simkl.in</c>) with the given status code.</summary>
        public static SimklClient GetDataClient(string requestUri, HttpStatusCode statusCode)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseDataURL);
            httpClientProvider.SetupMockResponse(requestUri, statusCode);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        /// <summary>Gets a client, which answers a request for a static file of the data CDN (<c>data.simkl.in</c>) with the given factory.</summary>
        public static SimklClient GetDataClient(string requestUri, Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseDataURL);
            httpClientProvider.SetupMockResponse(requestUri, responseFactory);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static void SetClient(SimklClient client, string requestUri, Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseURL);
            httpClientProvider.SetupMockResponse(requestUri, responseFactory);
            client.HttpClientProvider = httpClientProvider;
        }

        public static void SetClient(SimklClient client, string requestUri, string responseContent, uint? page, uint? pageCount,
            uint? limit, uint? itemCount)
        {
            var httpClientProvider = new TestHttpClientProvider(Constants.Api.BaseURL);
            httpClientProvider.SetupMockResponse(requestUri, responseContent, page, pageCount, limit, itemCount);
            client.HttpClientProvider = httpClientProvider;
        }

        public static SimklClient GetOAuthClient(string requestUri)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            client.Authorization = TestConstants.MockAuthorization;

            string baseUrl = Constants.Api.BaseURL;

            var httpClientProvider = new TestHttpClientProvider(baseUrl);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static SimklClient GetOAuthClient(string requestUri, string responseContent, uint? page = null, uint? pageCount = null,
            uint? limit = null, uint? itemCount = null, bool noOauthHeaders = false)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            client.Authorization = TestConstants.MockAuthorization;

            string baseUrl = Constants.Api.BaseURL;

            var httpClientProvider = new TestHttpClientProvider(baseUrl);
            httpClientProvider.SetupOAuthMockResponse(requestUri, responseContent, page, pageCount, limit, itemCount, noOauthHeaders);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static SimklClient GetOAuthClient(string requestUri, HttpStatusCode statusCode, bool noOauthHeaders = false)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            client.Authorization = TestConstants.MockAuthorization;

            string baseUrl = Constants.Api.BaseURL;

            var httpClientProvider = new TestHttpClientProvider(baseUrl);
            httpClientProvider.SetupOAuthMockResponse(requestUri, statusCode, noOauthHeaders);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static void SetOAuthClient(SimklClient client, string requestUri, string responseContent, uint? page = null, uint? pageCount = null,
            uint? limit = null, uint? itemCount = null)
        {
            string baseUrl = Constants.Api.BaseURL;

            var httpClientProvider = new TestHttpClientProvider(baseUrl);
            httpClientProvider.SetupOAuthMockResponse(requestUri, responseContent, page, pageCount, limit, itemCount);
            client.HttpClientProvider = httpClientProvider;
        }

        /// <summary>
        /// Expects a request with exactly the given content, or without content if it is <see langword="null" />. The <c>Authorization</c> header is required, if the client has an authorization,
        /// unless <paramref name="noOauthHeaders" /> is set, as for the requests of the authentication endpoints.
        /// </summary>
        public static void AddMockExpectationResponse(SimklClient client, string requestUri, string? requestContent, string responseContent,
            bool noOauthHeaders = false)
        {
            if (client.HttpClientProvider is TestHttpClientProvider httpClientProvider)
            {
                httpClientProvider.AddExpectationMockResponse(requestUri, requestContent, responseContent, HttpStatusCode.OK,
                    !noOauthHeaders && client.Authorization != null);
            }
        }

        /// <inheritdoc cref="AddMockExpectationResponse(SimklClient, string, string, string, bool)" />
        public static void AddMockExpectationResponse(SimklClient client, string requestUri, string? requestContent, HttpStatusCode statusCode,
            bool noOauthHeaders = false)
        {
            if (client.HttpClientProvider is TestHttpClientProvider httpClientProvider)
            {
                httpClientProvider.AddExpectationMockResponse(requestUri, requestContent, null, statusCode, !noOauthHeaders && client.Authorization != null);
            }
        }
    }
}
