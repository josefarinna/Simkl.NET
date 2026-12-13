#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Auth
{
    public sealed class AuthorizationRevokeRequestTests
    {
        private const string URIPath = "oauth2/revoke";

        [Fact]
        public void TestAuthorizationRevokeRequestHasValidURIPath()
        {
            var authorizationRevokeRequest = new AuthorizationRevokeRequest
            {
                SimklAuthorizationRevokePost = new SimklAuthorizationRevokePost()
            };

            authorizationRevokeRequest.BuildUri();
            authorizationRevokeRequest.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
        }

        [Fact]
        public void TestAuthorizationRevokeRequestHasValidOAuthRequirement()
        {
            var authorizationRevokeRequest = new AuthorizationRevokeRequest { SimklAuthorizationRevokePost = default! };
            authorizationRevokeRequest.OAuthRequirement.ShouldBe(SimklOAuthRequirement.NotRequired);
        }

        [Fact]
        public void TestAuthorizationRevokeRequestIsPostRequest()
        {
            var authorizationRevokeRequest = new AuthorizationRevokeRequest { SimklAuthorizationRevokePost = default! };
            authorizationRevokeRequest.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestAuthorizationRevokeRequestHasCorrectRequestObjectType()
        {
            var authorizationRevokeRequest = new AuthorizationRevokeRequest { SimklAuthorizationRevokePost = default! };
            authorizationRevokeRequest.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
        }

        [Fact]
        public void TestAuthorizationRevokeRequestValidate()
        {
            var authorizationRevokeRequest = new AuthorizationRevokeRequest { SimklAuthorizationRevokePost = default! };
            Action act = () => authorizationRevokeRequest.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }
    }
}

