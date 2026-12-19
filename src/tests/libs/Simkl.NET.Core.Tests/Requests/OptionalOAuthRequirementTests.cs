using System.Net;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Requests
{
    public sealed class OptionalOAuthRequirementTests
    {
        private const string OptionalRequestUri = "optional";

        [Theory]
        [InlineData(false, false, true)]
        [InlineData(false, true, false)]
        [InlineData(true, false, true)]
        [InlineData(true, true, false)]
        public async Task TestAuthorizationHeaderOfOptionalOAuthRequirement(bool mightBeRequired, bool ignoreOAuthIfOptional,
            bool expectAuthorizationHeader)
        {
            bool hasAuthorizationHeader = false;

            SimklClient client = ModuleTestUtility.GetClient(OptionalRequestUri, request =>
            {
                hasAuthorizationHeader = request.Headers.Authorization != null;
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            });

            client.Authorization = TestConstants.MockAuthorization;
            client.IgnoreOAuthIfOptional = ignoreOAuthIfOptional;

            SimklResponse response = await RequestHandler.ExecuteNoContentRequestAsync(client.Context, new OptionalOAuthRequest(mightBeRequired ? SimklOAuthRequirement.OptionalButMightBeRequired : SimklOAuthRequirement.Optional),
                TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            hasAuthorizationHeader.ShouldBe(expectAuthorizationHeader);
        }

        private sealed class OptionalOAuthRequest(SimklOAuthRequirement oauthRequirement) : RequestBase(HttpMethod.Get, null)
        {
            internal override SimklOAuthRequirement OAuthRequirement => oauthRequirement;

            internal override void BuildUri() => RequestUri = new Uri(OptionalRequestUri, UriKind.Relative);
        }
    }
}
