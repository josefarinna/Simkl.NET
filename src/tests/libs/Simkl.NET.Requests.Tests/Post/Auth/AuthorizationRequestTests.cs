#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Auth
{
    public sealed class AuthorizationRequestTests
    {
        private const string URIPath = "oauth2/token";

        [Fact]
        public void TestAuthorizationRequestHasValidURIPath()
        {
            var authorizationRequest = new AuthorizationRequest
            {
                SimklAuthorizationPost = new SimklAuthorizationPost()
            };

            authorizationRequest.BuildUri();
            authorizationRequest.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
        }

        [Fact]
        public void TestAuthorizationRequestHasValidOAuthRequirement()
        {
            var authorizationRequest = new AuthorizationRequest { SimklAuthorizationPost = default! };
            authorizationRequest.OAuthRequirement.ShouldBe(SimklOAuthRequirement.NotRequired);
        }

        [Fact]
        public void TestAuthorizationRequestIsPostRequest()
        {
            var authorizationRequest = new AuthorizationRequest { SimklAuthorizationPost = default! };
            authorizationRequest.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestAuthorizationRequestHasCorrectRequestObjectType()
        {
            var authorizationRequest = new AuthorizationRequest { SimklAuthorizationPost = default! };
            authorizationRequest.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
        }

        [Fact]
        public void TestAuthorizationRequestValidate()
        {
            var authorizationRequest = new AuthorizationRequest { SimklAuthorizationPost = default! };
            Action act = () => authorizationRequest.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }
    }
}

