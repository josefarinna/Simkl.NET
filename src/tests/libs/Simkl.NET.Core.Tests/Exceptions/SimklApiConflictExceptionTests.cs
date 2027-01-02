#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Exceptions
{
    public class SimklApiConflictExceptionTests
    {
        [Fact]
        public async Task TestSimklApiConflictExceptionCreate()
        {
            ExceptionParameters parameters = await ExceptionsTestUtility.CreateMockExceptionParametersAsync(
                Constants.StatusCodes.Conflict, HttpMethod.Get);

            var exception = SimklApiException.Create(parameters);

            exception.ShouldNotBeNull();
            exception.StatusCode.ShouldBe(Constants.StatusCodes.Conflict);
            exception.ReasonPhrase.ShouldBe("Conflict");
            exception.HttpMethod.ShouldBe(HttpMethod.Get);
            exception.RequestUri.ShouldBe(new Uri(ExceptionsTestUtility.TestUri, UriKind.Relative));
            exception.ResponseContent.ShouldBe(ExceptionsTestUtility.TestResponseContent);
            exception.Headers.ShouldNotBeNull();
            exception.ContentHeaders.ShouldNotBeNull();
            exception.Message.ShouldBe("Simkl API request failed. Conflict - the resource state conflicts with the request");

            SimklApiConflictException conflictException = exception.ShouldBeOfType<SimklApiConflictException>();
            conflictException.WatchedAt.ShouldBeNull();
            conflictException.ExpiresAt.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklApiConflictExceptionCreateWithDates()
        {
            ExceptionParameters parameters = await ExceptionsTestUtility.CreateMockExceptionParametersAsync(
                Constants.StatusCodes.Conflict, HttpMethod.Post,
                responseContent: """{"watched_at":"2026-12-01T20:00:00Z","expires_at":"2026-12-01T21:00:00Z"}""");

            SimklApiConflictException exception = SimklApiException.Create(parameters).ShouldBeOfType<SimklApiConflictException>();

            exception.WatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-01T20:00:00Z"));
            exception.ExpiresAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-01T21:00:00Z"));
        }
    }
}
