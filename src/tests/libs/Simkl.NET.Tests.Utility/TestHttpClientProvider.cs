using RichardSzalay.MockHttp;
using System.Net;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

using System.Net.Http.Headers;
using System.Text;

namespace SimklNET
{
    internal sealed class TestHttpClientProvider : HttpClientProvider, IDisposable
    {
        private const string AcceptMediaType = "application/json";
        private const string SimklApiAuthorizationHeaderKey = "Authorization";
        private const string InvalidRequestUriMessage = "invalid request URI";

        private const uint DefaultPage = 1;
        private const uint DefaultPageCount = 1;
        private const uint DefaultLimit = 10;
        private const uint DefaultItemCount = 10;

        private readonly MockHttpMessageHandler _mockHttpMessageHandler;
        private readonly string _baseUrl;

        public TestHttpClientProvider(string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new ArgumentException("invalid base URL", nameof(baseUrl));
            }

            _mockHttpMessageHandler = new MockHttpMessageHandler();
            _baseUrl = baseUrl;
        }

        public void SetupMockResponse(string requestUri, string responseContent)
        {
            if (string.IsNullOrWhiteSpace(requestUri))
            {
                throw new ArgumentException(InvalidRequestUriMessage, nameof(requestUri));
            }

            if (string.IsNullOrWhiteSpace(responseContent))
            {
                throw new ArgumentException("invalid response content", nameof(responseContent));
            }

            _mockHttpMessageHandler.When(_baseUrl + requestUri)
                .WithRequiredQueryParameters()

                .Respond(_ => new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent, Encoding.UTF8, AcceptMediaType)
                });
        }

        public void SetupMockResponse(string requestUri, string responseContent, uint? page, uint? pageCount, uint? limit, uint? itemCount)
        {
            if (string.IsNullOrWhiteSpace(requestUri))
            {
                throw new ArgumentException(InvalidRequestUriMessage, nameof(requestUri));
            }

            if (string.IsNullOrWhiteSpace(responseContent))
            {
                throw new ArgumentException("invalid response content", nameof(responseContent));
            }

            _mockHttpMessageHandler.When(_baseUrl + requestUri)
                .WithRequiredQueryParameters()

                .Respond(_ =>
                {
                    var resp = new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(responseContent, Encoding.UTF8, AcceptMediaType)
                    };

                    resp.Headers.Add(Constants.ResponseHeaders.HEADER_PAGINATION_PAGE_KEY, $"{page ?? DefaultPage}");
                    resp.Headers.Add(Constants.ResponseHeaders.HEADER_PAGINATION_PAGE_COUNT_KEY, $"{pageCount ?? DefaultPageCount}");
                    resp.Headers.Add(Constants.ResponseHeaders.HEADER_PAGINATION_LIMIT_KEY, $"{limit ?? DefaultLimit}");
                    resp.Headers.Add(Constants.ResponseHeaders.HEADER_PAGINATION_ITEM_COUNT_KEY, $"{itemCount ?? DefaultItemCount}");

                    return resp;
                });
        }

        public void SetupMockResponse(string requestUri, HttpStatusCode statusCode)
        {
            if (string.IsNullOrWhiteSpace(requestUri))
            {
                throw new ArgumentException(InvalidRequestUriMessage, nameof(requestUri));
            }

            _mockHttpMessageHandler.When(_baseUrl + requestUri)
                .WithRequiredQueryParameters()

                .Respond(statusCode);
        }

        public void SetupMockResponse(string requestUri, Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            if (string.IsNullOrWhiteSpace(requestUri))
            {
                throw new ArgumentException(InvalidRequestUriMessage, nameof(requestUri));
            }

            _mockHttpMessageHandler.When(_baseUrl + requestUri)
                .WithRequiredQueryParameters()

                .Respond(responseFactory);
        }

        public void SetupAsyncMockResponse(string requestUri, Func<HttpRequestMessage, Task<HttpResponseMessage>> responseFactory)
        {
            if (string.IsNullOrWhiteSpace(requestUri))
            {
                throw new ArgumentException(InvalidRequestUriMessage, nameof(requestUri));
            }

            _mockHttpMessageHandler.When(_baseUrl + requestUri)
                .WithRequiredQueryParameters()
                .Respond(responseFactory);
        }

        public void SetupOAuthMockResponse(string requestUri, string responseContent, uint? page, uint? pageCount, uint? limit, uint? itemCount, bool noOauthHeaders = false)
        {
            if (string.IsNullOrWhiteSpace(requestUri))
            {
                throw new ArgumentException(InvalidRequestUriMessage, nameof(requestUri));
            }

            if (string.IsNullOrWhiteSpace(responseContent))
            {
                throw new ArgumentException("invalid response content", nameof(responseContent));
            }

            MockedRequest mockedRequest = _mockHttpMessageHandler.When(_baseUrl + requestUri).WithRequiredQueryParameters();

            if (!noOauthHeaders)
                mockedRequest = mockedRequest.WithHeaders(SimklApiAuthorizationHeaderKey, $"Bearer {TestConstants.MockAuthorization.AccessToken}");

            mockedRequest
                .Respond(_ =>
                {
                    var response = new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(responseContent, Encoding.UTF8, AcceptMediaType)
                    };

                    response.Headers.Add(Constants.ResponseHeaders.HEADER_PAGINATION_PAGE_KEY, $"{page ?? DefaultPage}");
                    response.Headers.Add(Constants.ResponseHeaders.HEADER_PAGINATION_PAGE_COUNT_KEY, $"{pageCount ?? DefaultPageCount}");
                    response.Headers.Add(Constants.ResponseHeaders.HEADER_PAGINATION_LIMIT_KEY, $"{limit ?? DefaultLimit}");
                    response.Headers.Add(Constants.ResponseHeaders.HEADER_PAGINATION_ITEM_COUNT_KEY, $"{itemCount ?? DefaultItemCount}");

                    return response;
                });
        }

        public void SetupOAuthMockResponse(string requestUri, HttpStatusCode statusCode, bool noOauthHeaders = false)
        {
            if (string.IsNullOrWhiteSpace(requestUri))
            {
                throw new ArgumentException(InvalidRequestUriMessage, nameof(requestUri));
            }

            MockedRequest mockedRequest = _mockHttpMessageHandler.When(_baseUrl + requestUri).WithRequiredQueryParameters();

            if (!noOauthHeaders)
                mockedRequest = mockedRequest.WithHeaders(SimklApiAuthorizationHeaderKey, $"Bearer {TestConstants.MockAuthorization.AccessToken}");

            mockedRequest
                .Respond(statusCode);
        }

        /// <summary>
        /// Expects a request with exactly the given content, or without content if it is <see langword="null" />.
        /// A request that does not match fails with the sent content.
        /// </summary>
        public void AddExpectationMockResponse(string requestUri, string? requestContent, string? responseContent, HttpStatusCode httpStatusCode,
            bool withOAuthHeader)
        {
            MockedRequest expectation = _mockHttpMessageHandler.Expect(_baseUrl + requestUri).WithRequiredQueryParameters();

            if (requestContent != null)
                expectation = expectation.WithContent(requestContent);
            else
                expectation = expectation.With(request => request.Content == null);

            if (withOAuthHeader)
                expectation = expectation.WithHeaders(SimklApiAuthorizationHeaderKey, $"Bearer {TestConstants.MockAuthorization.AccessToken}");

            // A request whose content does not match fails with the sent content, instead of a generic "not found" error.
            _mockHttpMessageHandler.Fallback.Respond(request => ThrowUnmatchedRequest(request));

            if (responseContent == null)
            {
                expectation.Respond(httpStatusCode);
            }
            else
            {
                expectation.Respond(httpStatusCode, "application/json", responseContent);
            }
        }

        private static HttpResponseMessage ThrowUnmatchedRequest(HttpRequestMessage request)
        {
            string content = request.Content?.ReadAsStringAsync().GetAwaiter().GetResult() ?? string.Empty;
            throw new InvalidOperationException($"No mock matches the request {request.Method} {request.RequestUri} with content: {content}");
        }

        internal override HttpClient GetHttpClient(SimklContext context)
        {
            var httpClient = _mockHttpMessageHandler.ToHttpClient();
            httpClient.BaseAddress = new Uri(_baseUrl);
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(AcceptMediaType));
            return httpClient;
        }

        public void Dispose() => _mockHttpMessageHandler.Dispose();
    }

    internal static class MockedRequestExtensions
    {
        /// <summary>
        /// Matches the client ID, which Simkl requires on every request. <c>app-name</c> and <c>app-version</c> are checked
        /// by the request handler tests, so the values can be changed per client.
        /// </summary>
        internal static MockedRequest WithRequiredQueryParameters(this MockedRequest mockedRequest)
            => mockedRequest.WithQueryString(Constants.Request.QueryParameters.ClientID, TestConstants.ClientID);
    }
}
