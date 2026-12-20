#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Exceptions
{
    public class SimklApiAuthenticationExceptionTests
    {
        // The exceptions of the authentication can be caught together, as their documentation says.
        [Fact]
        public async Task TestAuthenticationExceptionsDeriveFromSimklApiAuthenticationException()
        {
            ExceptionParameters parameters = await ExceptionsTestUtility.CreateMockExceptionParametersAsync(
                Constants.StatusCodes.BadRequest, HttpMethod.Post);

            typeof(SimklApiAuthenticationException).IsAbstract.ShouldBeTrue();

            SimklApiException oauthException = new SimklApiAuthenticationOAuthException("Invalid grant", parameters);
            SimklApiException deviceException = new SimklApiAuthenticationDeviceException("Expired", parameters);

            oauthException.ShouldBeAssignableTo<SimklApiAuthenticationException>();
            deviceException.ShouldBeAssignableTo<SimklApiAuthenticationException>();
        }
    }
}