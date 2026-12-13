#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Exceptions
{
    public class SimklApiBadGatewayExceptionTests
    {
        [Fact]
        public async Task TestSimklApiBadGatewayExceptionCreate()
        {
            ExceptionParameters parameters = await ExceptionsTestUtility.CreateMockExceptionParametersAsync(
                Constants.StatusCodes.ServiceUnavailableBadGateway, HttpMethod.Get);

            var exception = SimklApiException.Create(parameters);

            exception.ShouldNotBeNull();
            exception.StatusCode.ShouldBe(Constants.StatusCodes.ServiceUnavailableBadGateway);
            exception.ReasonPhrase.ShouldBe("Bad Gateway - Simkl is being upgraded or briefly unreachable");
            exception.HttpMethod.ShouldBe(HttpMethod.Get);
            exception.RequestMessage.ShouldNotBeNull();
            exception.RequestUri.ShouldBe(new Uri(ExceptionsTestUtility.TestUri, UriKind.Relative));
            exception.ResponseContent.ShouldBe(ExceptionsTestUtility.TestResponseContent);
            exception.Headers.ShouldNotBeNull();
            exception.ContentHeaders.ShouldNotBeNull();
            exception.Message.ShouldBe("Simkl API request failed. Bad Gateway - Simkl is being upgraded or briefly unreachable");
        }
    }
}
