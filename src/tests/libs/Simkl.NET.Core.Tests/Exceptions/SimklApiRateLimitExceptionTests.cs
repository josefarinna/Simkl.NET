#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Exceptions
{
    public class SimklApiRateLimitExceptionTests
    {
        private const string DailyLimitResponse = """{"error":"user_limit_exceeded","code":429,"message":"Daily limit reached."}""";

        [Fact]
        public async Task TestSimklApiRateLimitExceptionCreate()
        {
            var simklHeaders = new SimklResponseHeaders
            {
                RetryAfter = 1000,
                RateLimitLimit = 1000,
                RateLimitRemaining = 0
            };

            ExceptionParameters parameters = await ExceptionsTestUtility.CreateMockExceptionParametersAsync(
                Constants.StatusCodes.RateLimitExceeded, HttpMethod.Get, responseContent: DailyLimitResponse, simklHeaders: simklHeaders);

            var exception = SimklApiException.Create(parameters);

            exception.ShouldNotBeNull();
            exception.StatusCode.ShouldBe(Constants.StatusCodes.RateLimitExceeded);
            exception.HttpMethod.ShouldBe(HttpMethod.Get);
            exception.RequestMessage.ShouldNotBeNull();
            exception.RequestUri.ShouldBe(new Uri(ExceptionsTestUtility.TestUri, UriKind.Relative));
            exception.ResponseContent.ShouldBe(DailyLimitResponse);
            exception.Headers.ShouldNotBeNull();
            exception.ContentHeaders.ShouldNotBeNull();
            exception.Error.ShouldBe("user_limit_exceeded");
            exception.ErrorMessage.ShouldBe("Daily limit reached.");
            exception.Message.ShouldBe("Simkl API request failed. Rate Limit Exceeded - Error: user_limit_exceeded (Daily limit reached.)");

            var rateLimitException = exception as SimklApiRateLimitException;

            rateLimitException.ShouldNotBeNull();
            rateLimitException.RetryAfter.ShouldBe(1000U);
            rateLimitException.RateLimitLimit.ShouldBe(1000U);
            rateLimitException.RateLimitRemaining.ShouldBe(0U);
            rateLimitException.IsPerSecondLimit.ShouldBeFalse();
        }
    }
}
