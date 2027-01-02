using System.Net;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Exceptions
{
    public class SimklApiExceptionTests
    {
        [Fact]
        public async Task TestSimklApiExceptionCreate()
        {
#if SIMKL_NET_4XX_FRAMEWORK_TARGET
            var httpStatusCode = (HttpStatusCode)451;
#else
            HttpStatusCode httpStatusCode = HttpStatusCode.UnavailableForLegalReasons;
#endif

            // Test with a random unused status code
            ExceptionParameters parameters = await ExceptionsTestUtility.CreateMockExceptionParametersAsync(
                httpStatusCode, HttpMethod.Get);

            var exception = SimklApiException.Create(parameters);

            exception.ShouldNotBeNull();
            exception.StatusCode.ShouldBe(httpStatusCode);
            exception.ReasonPhrase.ShouldBe(new HttpResponseMessage((HttpStatusCode)451).ReasonPhrase ?? string.Empty);
            exception.HttpMethod.ShouldBe(HttpMethod.Get);
            exception.RequestUri.ShouldBe(new Uri(ExceptionsTestUtility.TestUri, UriKind.Relative));
            exception.ResponseContent.ShouldBe(ExceptionsTestUtility.TestResponseContent);
            exception.Headers.ShouldNotBeNull();
            exception.ContentHeaders.ShouldNotBeNull();
            exception.Message.ShouldBe("Simkl API request failed. Response status code does not indicate success: 451");
        }

        [Theory]
        [InlineData(304)]
        [InlineData(402)]
        [InlineData(418)]
        [InlineData(501)]
        [InlineData(505)]
        [InlineData(599)]
        public async Task TestSimklApiExceptionCreateWithOtherStatusCodes(int statusCode)
        {
            ExceptionParameters parameters = await ExceptionsTestUtility.CreateMockExceptionParametersAsync((HttpStatusCode)statusCode, HttpMethod.Get);

            SimklApiException exception = SimklApiException.Create(parameters).ShouldBeOfType<SimklApiException>();

            exception.StatusCode.ShouldBe((HttpStatusCode)statusCode);
            exception.Message.ShouldBe($"Simkl API request failed. Response status code does not indicate success: {statusCode}");
        }

        [Fact]
        public async Task TestSimklApiExceptionCreateWithoutContent()
        {
            var requestMessage = new MockRequest(HttpMethod.Get, new Uri(ExceptionsTestUtility.TestUri, UriKind.Relative), string.Empty);

            // The content is null on .NET Framework and an empty content on .NET.
            using var responseMessage = new HttpResponseMessage(HttpStatusCode.InternalServerError);

            ExceptionParameters parameters = await ExceptionParameters.CreateAsync(requestMessage, responseMessage, new SimklResponseHeaders(), false,
                                                                                   TestContext.Current.CancellationToken);

            var exception = SimklApiException.Create(parameters);

            exception.ResponseContent.ShouldBeEmpty();
            exception.ContentHeaders.ShouldNotBeNull();
            exception.ContentHeaders.ContentLength.ShouldBe(0);
            exception.ContentHeaders.ContentType.ShouldBeNull();
        }
    }
}
