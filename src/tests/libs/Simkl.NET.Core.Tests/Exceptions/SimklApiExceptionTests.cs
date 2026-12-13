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
            exception.ReasonPhrase.ShouldBe("Response status code does not indicate success: 451");
            exception.HttpMethod.ShouldBe(HttpMethod.Get);
            exception.RequestMessage.ShouldNotBeNull();
            exception.RequestUri.ShouldBe(new Uri(ExceptionsTestUtility.TestUri, UriKind.Relative));
            exception.ResponseContent.ShouldBe(ExceptionsTestUtility.TestResponseContent);
            exception.Headers.ShouldNotBeNull();
            exception.ContentHeaders.ShouldNotBeNull();
            exception.Message.ShouldBe("Simkl API request failed. Response status code does not indicate success: 451");
        }
    }
}
