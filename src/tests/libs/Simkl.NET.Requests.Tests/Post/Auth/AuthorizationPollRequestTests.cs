#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Auth
{
    public sealed class AuthorizationPollRequestTests
    {
        private const string URIPath = "oauth2/token";

        [Fact]
        public void TestAuthorizationPollRequestHasValidURIPath()
        {
            var authorizationPollRequest = new AuthorizationPollRequest
            {
                SimklAuthorizationPollPost = new SimklAuthorizationPollPost()
            };

            authorizationPollRequest.BuildUri();
            authorizationPollRequest.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
        }

        [Fact]
        public void TestAuthorizationPollRequestHasValidOAuthRequirement()
        {
            var authorizationPollRequest = new AuthorizationPollRequest { SimklAuthorizationPollPost = default! };
            authorizationPollRequest.OAuthRequirement.ShouldBe(SimklOAuthRequirement.NotRequired);
        }

        [Fact]
        public void TestAuthorizationPollRequestIsPostRequest()
        {
            var authorizationPollRequest = new AuthorizationPollRequest { SimklAuthorizationPollPost = default! };
            authorizationPollRequest.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestAuthorizationPollRequestHasCorrectRequestObjectType()
        {
            var authorizationPollRequest = new AuthorizationPollRequest { SimklAuthorizationPollPost = default! };
            authorizationPollRequest.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
        }

        [Fact]
        public void TestAuthorizationPollRequestValidate()
        {
            var authorizationPollRequest = new AuthorizationPollRequest { SimklAuthorizationPollPost = default! };
            Action act = () => authorizationPollRequest.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }
    }
}

