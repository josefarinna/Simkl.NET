namespace SimklNET.AuthModule
{
    public sealed class CreateAuthorizationUrlTests
    {
        private const string CustomClientID = "custom_client_id";
        private const string CustomRedirectUri = "https://example.com/redirect";
        private const string CustomState = "custom_state";
        private const string RequestUri = "request_uri";

        // RFC 7636, Appendix B
        private const string CodeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";
        private const string CodeChallenge = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM";

        private static readonly SimklPkceChallenge s_pkce = new(CodeVerifier, CodeChallenge);

        [Theory]
        [InlineData(null, null, null)]
        [InlineData(SimklAccessScope.Read, null, "media:read")]
        [InlineData(SimklAccessScope.ReadWrite, null, "media:read media:write")]
        [InlineData(SimklAccessScope.Unspecified, null, null)]
        [InlineData(null, CustomState, null)]
        [InlineData(SimklAccessScope.ReadWrite, CustomState, "media:read media:write")]
        public void TestCreateAuthorizationUrl(SimklAccessScope? scope, string? state, string? expectedScope)
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string expectedUrl = TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, TestConstants.RedirectURI, CodeChallenge, expectedScope, state);

            string createdUrl = client.Auth.CreateAuthorizationUrl(s_pkce, scope, state);

            createdUrl.ShouldBe(expectedUrl);
            client.CodeVerifier.ShouldBe(CodeVerifier);
        }

        [Fact]
        public void TestCreateAuthorizationUrlWithRedirectUri()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            client.Auth.RedirectUri = CustomRedirectUri;
            string expectedUrl = TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, CustomRedirectUri, CodeChallenge, null, null);

            client.Auth.RedirectUri.ShouldBe(CustomRedirectUri);
            client.Auth.CreateAuthorizationUrl(s_pkce).ShouldBe(expectedUrl);
        }

        [Fact]
        public void TestCreateAuthorizationUrlEncodesParameters()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");

            string createdUrl = client.Auth.CreateAuthorizationUrl(s_pkce, SimklAccessScope.ReadWrite, CustomState);

            createdUrl.ShouldBe("https://simkl.com/oauth2/authorize?response_type=code&client_id=simklClientID&redirect_uri=urn%3Aietf%3Awg%3Aoauth%3A2.0%3Aoob" +
                $"&code_challenge={CodeChallenge}&code_challenge_method=S256&scope=media%3Aread%20media%3Awrite&state={CustomState}");
        }

        [Fact]
        public void TestCreateAuthorizationUrlWithClientIDAndRedirectUri()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string expectedUrl = TestUtility.BuildEncodedAuthorizeUrl(CustomClientID, CustomRedirectUri, CodeChallenge, "media:read", CustomState);

            string createdUrl = client.Auth.CreateAuthorizationUrl(CustomClientID, CustomRedirectUri, s_pkce, SimklAccessScope.Read, CustomState);

            createdUrl.ShouldBe(expectedUrl);
            client.CodeVerifier.ShouldBe(CodeVerifier);
        }

        [Fact]
        public void TestCreateAuthorizationUrlWithCreatedPkce()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            SimklPkceChallenge pkce = SimklPkce.Create();

            string createdUrl = client.Auth.CreateAuthorizationUrl(pkce);

            createdUrl.ShouldBe(TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, TestConstants.RedirectURI, pkce.CodeChallenge));
            client.CodeVerifier.ShouldBe(pkce.CodeVerifier);
        }

        [Fact]
        public void TestCreateAuthorizationUrlThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");

            Action act = () => client.Auth.CreateAuthorizationUrl(null!);
            act.ShouldThrow<ArgumentNullException>();

            act = () => client.Auth.CreateAuthorizationUrl(new SimklPkceChallenge(CodeVerifier, string.Empty));
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("codeChallenge");

            act = () => client.Auth.CreateAuthorizationUrl(new SimklPkceChallenge(CodeVerifier, "invalid challenge"));
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("codeChallenge");

            act = () => client.Auth.CreateAuthorizationUrl(null!, CustomRedirectUri, s_pkce);
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("clientID");

            act = () => client.Auth.CreateAuthorizationUrl(string.Empty, CustomRedirectUri, s_pkce);
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("clientID");

            act = () => client.Auth.CreateAuthorizationUrl("client id", CustomRedirectUri, s_pkce);
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("clientID");

            act = () => client.Auth.CreateAuthorizationUrl(CustomClientID, string.Empty, s_pkce);
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("redirectUri");

            act = () => client.Auth.CreateAuthorizationUrl(CustomClientID, "redirect uri", s_pkce);
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("redirectUri");

            act = () => client.Auth.CreateAuthorizationUrl(s_pkce, state: string.Empty);
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("state");

            act = () => client.Auth.CreateAuthorizationUrl(s_pkce, state: "custom state");
            act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("state");
        }

        [Fact]
        public void TestCreateAuthorizationUrlDoesNotStoreCodeVerifierOnValidationFailure()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");

            Action act = () => client.Auth.CreateAuthorizationUrl("client id", CustomRedirectUri, s_pkce);
            act.ShouldThrow<ArgumentException>();

            client.CodeVerifier.ShouldBeNull();
        }
    }
}
