namespace SimklNET.AuthModule
{
    public sealed class CreateAuthorizationUrlWithDefaultStateTests
    {
        private const string CustomClientID = "custom_client_id";
        private const string CustomRedirectUri = "https://example.com/redirect";
        private const string RequestUri = "request_uri";

        // RFC 7636, Appendix B
        private const string CodeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";
        private const string CodeChallenge = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM";

        private static readonly SimklPkceChallenge s_pkce = new(CodeVerifier, CodeChallenge);

        [Theory]
        [InlineData(null, null)]
        [InlineData(SimklAccessScope.ReadWrite, "media:read media:write")]
        public void TestCreateAuthorizationUrlWithDefaultState(SimklAccessScope? scope, string? expectedScope)
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string expectedUrl = TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, TestConstants.RedirectURI, CodeChallenge,
                expectedScope, client.AntiForgeryToken);

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(s_pkce, scope);

            client.AntiForgeryToken.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(expectedUrl);
            client.CodeVerifier.ShouldBe(CodeVerifier);
        }

        [Fact]
        public void TestCreateAuthorizationUrlWithDefaultStateWithClientIDAndRedirectUri()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string expectedUrl = TestUtility.BuildEncodedAuthorizeUrl(CustomClientID, CustomRedirectUri, CodeChallenge, "media:read", client.AntiForgeryToken);

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID, CustomRedirectUri, s_pkce, SimklAccessScope.Read);

            createdUrl.ShouldBe(expectedUrl);
            client.CodeVerifier.ShouldBe(CodeVerifier);
        }

        [Fact]
        public void TestCreateAuthorizationUrlWithDefaultStateThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");

            Action act = () => client.Auth.CreateAuthorizationUrlWithDefaultState(null!);
            act.ShouldThrow<ArgumentNullException>();

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultState("client id", CustomRedirectUri, s_pkce);
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("clientID");

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID, "redirect uri", s_pkce);
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("redirectUri");
        }
    }
}
