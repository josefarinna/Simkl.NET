using System.Globalization;
using System.Net;
using System.Text;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET
{
    public sealed class RequestHandlerTests
    {
        private const string BaseUrl = "https://api.simkl.com/";
        private const string DefaultAppName = "simkl-net";
        private static readonly string DefaultAppVersion = Uri.EscapeDataString(new SimklClient(TestConstants.ClientID).AppVersion);
        private const string RetryAfterHeader = "Retry-After";
        private const string RateLimitLimitHeader = "X-RateLimit-Limit";
        private const string RateLimitRemainingHeader = "X-RateLimit-Remaining";
        private const string PaginationPageHeader = "X-Pagination-Page";
        private const string ActivitiesUri = "sync/activities";
        private const string InvalidJson = "not valid json";
        private const string ErrorJson = """{"error":"user_token_failed","code":401,"message":"The access token is invalid."}""";
        private const string RateLimitJson = """{"error":"user_limit_exceeded","code":429,"message":"Daily limit reached."}""";
        private const string PerSecondRateLimitJson = """{"error":"rate_limit","code":429}""";

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(SimklApiNotFoundException))]
        [InlineData(HttpStatusCode.BadRequest, typeof(SimklApiBadRequestException))]
        [InlineData(HttpStatusCode.Unauthorized, typeof(SimklApiAuthorizationException))]
        [InlineData(HttpStatusCode.Forbidden, typeof(SimklApiForbiddenException))]
        [InlineData(HttpStatusCode.MethodNotAllowed, typeof(SimklApiMethodNotAllowedException))]
        [InlineData(HttpStatusCode.Conflict, typeof(SimklApiConflictException))]
        [InlineData(HttpStatusCode.Gone, typeof(SimklApiException))]
        [InlineData(HttpStatusCode.PreconditionFailed, typeof(SimklApiClientIDFailedException))]
        [InlineData((HttpStatusCode)429, typeof(SimklApiRateLimitException))]
        [InlineData(HttpStatusCode.InternalServerError, typeof(SimklApiServerException))]
        [InlineData(HttpStatusCode.BadGateway, typeof(SimklApiBadGatewayException))]
        [InlineData(HttpStatusCode.ServiceUnavailable, typeof(SimklApiServerUnavailableException))]
        [InlineData(HttpStatusCode.GatewayTimeout, typeof(SimklApiGatewayTimeoutException))]
        [InlineData((HttpStatusCode)520, typeof(SimklApiCloudflareException))]
        [InlineData((HttpStatusCode)521, typeof(SimklApiCloudflareException))]
        [InlineData((HttpStatusCode)522, typeof(SimklApiCloudflareException))]
        public async Task TestThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, statusCode);

            Func<Task<SimklResponse<SimklSyncActivities>>> act = () => client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);
        }

        [Fact]
        public async Task TestApiExceptionContainsErrorResponse()
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ => CreateResponse(HttpStatusCode.Unauthorized, ErrorJson));

            Func<Task<SimklResponse<SimklSyncActivities>>> act = () => client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);
            SimklApiAuthorizationException exception = await act.ShouldThrowAsync<SimklApiAuthorizationException>();

            exception.Error.ShouldBe("user_token_failed");
            exception.ErrorMessage.ShouldBe("The access token is invalid.");
            exception.ResponseContent.ShouldBe(ErrorJson);
            exception.Message.ShouldContain("user_token_failed");
            exception.Message.ShouldContain("The access token is invalid.");
        }

        [Fact]
        public async Task TestApiExceptionIgnoresInvalidErrorResponse()
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ => CreateResponse(HttpStatusCode.Unauthorized, InvalidJson));

            Func<Task<SimklResponse<SimklSyncActivities>>> act = () => client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);
            SimklApiAuthorizationException exception = await act.ShouldThrowAsync<SimklApiAuthorizationException>();

            exception.Error.ShouldBeNull();
            exception.ErrorMessage.ShouldBeNull();
            exception.ResponseContent.ShouldBe(InvalidJson);
        }

        [Fact]
        public async Task TestRateLimitExceptionContainsRateLimitInfo()
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ =>
            {
                HttpResponseMessage response = CreateResponse((HttpStatusCode)429, RateLimitJson);
                response.Headers.Add(RetryAfterHeader, "3600");
                response.Headers.Add(RateLimitLimitHeader, "1000");
                response.Headers.Add(RateLimitRemainingHeader, "0");
                return response;
            });

            Func<Task<SimklResponse<SimklSyncActivities>>> act = () => client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);
            SimklApiRateLimitException exception = await act.ShouldThrowAsync<SimklApiRateLimitException>();

            exception.Error.ShouldBe("user_limit_exceeded");
            exception.RetryAfter.ShouldBe(3600U);
            exception.RateLimitLimit.ShouldBe(1000U);
            exception.RateLimitRemaining.ShouldBe(0U);
            exception.IsPerSecondLimit.ShouldBeFalse();
        }

        [Fact]
        public async Task TestRateLimitExceptionPerSecondLimit()
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ => CreateResponse((HttpStatusCode)429, PerSecondRateLimitJson));

            Func<Task<SimklResponse<SimklSyncActivities>>> act = () => client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);
            SimklApiRateLimitException exception = await act.ShouldThrowAsync<SimklApiRateLimitException>();

            exception.IsPerSecondLimit.ShouldBeTrue();
            exception.RetryAfter.ShouldBe(0U);
            exception.RateLimitLimit.ShouldBeNull();
            exception.RateLimitRemaining.ShouldBeNull();
        }

        [Theory]
        [InlineData("Not Found", "Resource not found - Reason Phrase: Not Found")]
        [InlineData("", "Resource not found")]
        public async Task TestNotFoundExceptionMessage(string reasonPhrase, string expectedMessage)
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.NotFound, string.Empty);
                response.ReasonPhrase = reasonPhrase;
                return response;
            });

            Func<Task<SimklResponse<SimklSyncActivities>>> act = () => client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.Message.ShouldContain(expectedMessage);
            exception.ReasonPhrase.ShouldBe(reasonPhrase);
        }

        [Fact]
        public async Task TestResponseContainsParsedHeaders()
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "{}");
                response.Headers.TryAddWithoutValidation(RateLimitLimitHeader, "1000");
                response.Headers.TryAddWithoutValidation(RateLimitRemainingHeader, "998");
                response.Headers.TryAddWithoutValidation(PaginationPageHeader, "2");
                return response;
            });

            SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.RateLimitLimit.ShouldBe(1000U);
            response.RateLimitRemaining.ShouldBe(998U);
            response.Page.ShouldBe(2U);
            response.RetryAfter.ShouldBeNull();
        }

        [Fact]
        public async Task TestResponseIgnoresInvalidHeaderValues()
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "{}");
                response.Headers.TryAddWithoutValidation(RateLimitLimitHeader, InvalidJson);
                response.Headers.TryAddWithoutValidation(PaginationPageHeader, InvalidJson);
                response.Headers.TryAddWithoutValidation(RetryAfterHeader, InvalidJson);
                return response;
            });

            SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);

            response.RateLimitLimit.ShouldBeNull();
            response.Page.ShouldBeNull();
            response.RetryAfter.ShouldBeNull();
        }

        // Retry-After can also be an HTTP date: the seconds until then, rounded up, or zero for a date in the past.
        [Theory]
        [InlineData(3600, 3590U, 3600U)]
        [InlineData(-60, 0U, 0U)]
        public async Task TestRetryAfterWithDate(int secondsFromNow, uint minimumSeconds, uint maximumSeconds)
        {
            string retryAfterDate = DateTimeOffset.UtcNow.AddSeconds(secondsFromNow).ToString("r", CultureInfo.InvariantCulture);

            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ =>
            {
                HttpResponseMessage response = CreateResponse((HttpStatusCode)429, RateLimitJson);
                response.Headers.TryAddWithoutValidation(RetryAfterHeader, retryAfterDate);
                return response;
            });

            Func<Task<SimklResponse<SimklSyncActivities>>> act = () => client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);
            SimklApiRateLimitException exception = await act.ShouldThrowAsync<SimklApiRateLimitException>();

            exception.RetryAfter.ShouldBeInRange(minimumSeconds, maximumSeconds);
        }

        // A date beyond the range of the seconds (about 136 years) is the longest wait, instead of overflowing.
        [Fact]
        public async Task TestRetryAfterWithDistantDate()
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ =>
            {
                HttpResponseMessage response = CreateResponse((HttpStatusCode)429, RateLimitJson);
                response.Headers.TryAddWithoutValidation(RetryAfterHeader, "Fri, 31 Dec 9999 23:59:59 GMT");
                return response;
            });

            Func<Task<SimklResponse<SimklSyncActivities>>> act = () => client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);
            SimklApiRateLimitException exception = await act.ShouldThrowAsync<SimklApiRateLimitException>();

            exception.RetryAfter.ShouldBe(uint.MaxValue);
        }

        [Fact]
        public async Task TestResponseIgnoresHeadersWithoutValues()
        {
            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "{}");
                response.Headers.TryAddWithoutValidation(RateLimitLimitHeader, Array.Empty<string>());
                return response;
            });

            SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);

            response.RateLimitLimit.ShouldBeNull();
        }

        [Fact]
        public async Task TestRequestContainsRequiredQueryParametersAndUserAgent()
        {
            string? requestUri = null;
            string? userAgent = null;

            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, request =>
            {
                requestUri = request.RequestUri?.ToString();
                userAgent = request.Headers.UserAgent.ToString();
                return CreateResponse(HttpStatusCode.OK, "{}");
            });

            client.AppName = "my-app";
            client.AppVersion = "1.2";
            client.UserAgent = "MyApp/1.2 (https://example.com)";

            SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            requestUri.ShouldBe($"{BaseUrl}{ActivitiesUri}?client_id={TestConstants.ClientID}&app-name=my-app&app-version=1.2");
            userAgent.ShouldBe("MyApp/1.2 (https://example.com)");
        }

        [Fact]
        public async Task TestRequiredQueryParametersAreAppendedToExistingQuery()
        {
            string? requestUri = null;

            SimklClient client = ModuleTestUtility.GetClient("sync/playback", request =>
            {
                requestUri = request.RequestUri?.ToString();
                return CreateResponse(HttpStatusCode.OK, "[]");
            });

            SimklListResponse<SimklPlaybackSession> response = await client.Playback.GetSessionsAsync(limit: 5, cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            requestUri.ShouldBe($"{BaseUrl}sync/playback?limit=5&client_id={TestConstants.ClientID}&app-name={DefaultAppName}&app-version={DefaultAppVersion}");
        }

        [Fact]
        public async Task TestDataRequestUsesDataHostWithRequiredQueryParametersAndNoAuthorization()
        {
            const string CalendarUri = "calendar/v2/tv.json";

            string? requestUri = null;
            string? userAgent = null;
            bool hasAuthorizationHeader = true;

            SimklClient client = ModuleTestUtility.GetDataClient(CalendarUri, request =>
            {
                requestUri = request.RequestUri?.ToString();
                userAgent = request.Headers.UserAgent.ToString();
                hasAuthorizationHeader = request.Headers.Authorization != null;
                return CreateResponse(HttpStatusCode.OK, "{}");
            });

            client.Authorization = TestConstants.MockAuthorization;
            client.AppName = "my-app";
            client.AppVersion = "1.2";
            client.UserAgent = "MyApp/1.2";

            SimklResponse<SimklCalendar> response = await client.Calendar.GetCalendarAsync(SimklCalendarType.TV, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            requestUri.ShouldBe($"https://data.simkl.in/{CalendarUri}?client_id={TestConstants.ClientID}&app-name=my-app&app-version=1.2");
            userAgent.ShouldBe("MyApp/1.2");
            hasAuthorizationHeader.ShouldBeFalse();
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(false, true)]
        public async Task TestRequiredOAuthAuthorizationHeader(bool ignoreOAuthIfOptional, bool expectAuthorizationHeader)
        {
            string? authorizationHeader = null;

            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, request =>
            {
                authorizationHeader = request.Headers.Authorization?.ToString();
                return CreateResponse(HttpStatusCode.OK, "{}");
            });

            client.Authorization = TestConstants.MockAuthorization;
            client.IgnoreOAuthIfOptional = ignoreOAuthIfOptional;

            SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            (authorizationHeader != null).ShouldBe(expectAuthorizationHeader);
            authorizationHeader.ShouldBe($"Bearer {TestConstants.MockAccessToken}");
        }

        [Fact]
        public async Task TestNoAuthorizationHeaderWithoutValidAuthorization()
        {
            bool hasAuthorizationHeader = true;

            SimklClient client = ModuleTestUtility.GetClient(ActivitiesUri, request =>
            {
                hasAuthorizationHeader = request.Headers.Authorization != null;
                return CreateResponse(HttpStatusCode.OK, "{}");
            });

            SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            hasAuthorizationHeader.ShouldBeFalse();
        }

        private static HttpResponseMessage CreateResponse(HttpStatusCode statusCode, string content)
            => new()
            {
                StatusCode = statusCode,
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            };
    }
}
