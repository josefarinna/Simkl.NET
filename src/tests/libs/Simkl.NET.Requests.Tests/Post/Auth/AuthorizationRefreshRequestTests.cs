#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Auth
{
    public sealed class AuthorizationRefreshRequestTests
    {
        private const string URIPath = "oauth2/token";

        [Fact]
        public void TestAuthorizationRefreshRequestHasValidURIPath()
        {
            var authorizationRefreshRequest = new AuthorizationRefreshRequest
            {
                SimklAuthorizationRefreshPost = new SimklAuthorizationRefreshPost()
            };

            authorizationRefreshRequest.BuildUri();
            authorizationRefreshRequest.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
        }

        [Fact]
        public void TestAuthorizationRefreshRequestHasValidOAuthRequirement()
        {
            var authorizationRefreshRequest = new AuthorizationRefreshRequest { SimklAuthorizationRefreshPost = default! };
            authorizationRefreshRequest.OAuthRequirement.ShouldBe(SimklOAuthRequirement.NotRequired);
        }

        [Fact]
        public void TestAuthorizationRefreshRequestIsPostRequest()
        {
            var authorizationRefreshRequest = new AuthorizationRefreshRequest { SimklAuthorizationRefreshPost = default! };
            authorizationRefreshRequest.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestAuthorizationRefreshRequestHasCorrectRequestObjectType()
        {
            var authorizationRefreshRequest = new AuthorizationRefreshRequest { SimklAuthorizationRefreshPost = default! };
            authorizationRefreshRequest.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
        }

        [Fact]
        public void TestAuthorizationRefreshRequestValidate()
        {
            var authorizationRefreshRequest = new AuthorizationRefreshRequest { SimklAuthorizationRefreshPost = default! };
            Action act = () => authorizationRefreshRequest.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }
    }
}

