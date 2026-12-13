using System.Net;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET
{
    public static class ModuleTestUtility
    {
        // All requests, including the OAuth requests, are sent to the API host.
        private static string GetBaseUrl(string _) => Constants.Api.BaseURL;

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
            var httpClientProvider = new TestHttpClientProvider(GetBaseUrl(requestUri));
            httpClientProvider.SetupMockResponse(requestUri, responseFactory);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static void SetClient(SimklClient client, string requestUri, Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            var httpClientProvider = new TestHttpClientProvider(GetBaseUrl(requestUri));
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

            string baseUrl = GetBaseUrl(requestUri);

            var httpClientProvider = new TestHttpClientProvider(baseUrl);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static SimklClient GetOAuthClient(string requestUri, string responseContent, uint? page = null, uint? pageCount = null,
            uint? limit = null, uint? itemCount = null, bool noOauthHeaders = false)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            client.Authorization = TestConstants.MockAuthorization;

            string baseUrl = GetBaseUrl(requestUri);

            var httpClientProvider = new TestHttpClientProvider(baseUrl);
            httpClientProvider.SetupOAuthMockResponse(requestUri, responseContent, page, pageCount, limit, itemCount, noOauthHeaders);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static SimklClient GetOAuthClient(string requestUri, HttpStatusCode statusCode, bool noOauthHeaders = false)
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            client.Authorization = TestConstants.MockAuthorization;

            string baseUrl = GetBaseUrl(requestUri);

            var httpClientProvider = new TestHttpClientProvider(baseUrl);
            httpClientProvider.SetupOAuthMockResponse(requestUri, statusCode, noOauthHeaders);
            client.HttpClientProvider = httpClientProvider;
            return client;
        }

        public static void SetOAuthClient(SimklClient client, string requestUri, string responseContent, uint? page = null, uint? pageCount = null,
            uint? limit = null, uint? itemCount = null)
        {
            string baseUrl = GetBaseUrl(requestUri);

            var httpClientProvider = new TestHttpClientProvider(baseUrl);
            httpClientProvider.SetupOAuthMockResponse(requestUri, responseContent, page, pageCount, limit, itemCount);
            client.HttpClientProvider = httpClientProvider;
        }

        public static void AddMockExpectationResponse(SimklClient client, string requestUri, string requestContent, string responseContent)
        {
            if (client.HttpClientProvider is TestHttpClientProvider httpClientProvider)
            {
                httpClientProvider.AddExpectationMockResponse(requestUri, requestContent, responseContent, HttpStatusCode.OK);
            }
        }

        public static void AddMockExpectationResponse(SimklClient client, string requestUri, string requestContent, HttpStatusCode statusCode)
        {
            if (client.HttpClientProvider is TestHttpClientProvider httpClientProvider)
            {
                httpClientProvider.AddExpectationMockResponse(requestUri, requestContent, null, statusCode);
            }
        }
    }
}
