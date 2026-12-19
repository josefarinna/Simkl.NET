using System.Net;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.AuthModule
{
    public sealed class GetAuthorizationTests
    {
        private const string GetAuthorizationUri = "oauth2/token";
        private const string RequestContent = """{"grant_type":"authorization_code","code":"mockAuthCode","code_verifier":"dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk","client_id":"simklClientID","client_secret":"simklClientSecret","redirect_uri":"urn:ietf:wg:oauth:2.0:oob"}""";
        private const string MockAuthCode = "mockAuthCode";

        // RFC 7636, Appendix B
        private const string CodeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";

        [Fact]
        public async Task TestGetAuthorization()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, GetAuthorizationUri, RequestContent, responseContent, noOauthHeaders: true);
            client.OAuthAuthorizationCode = MockAuthCode;
            client.CodeVerifier = CodeVerifier;

            SimklResponse<SimklAuthorization> response = await client.Auth.GetAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateResponse(response, client);

            // The code verifier is single-use.
            client.CodeVerifier.ShouldBeNull();
        }

        [Fact]
        public async Task TestGetAuthorizationAfterCreateAuthorizationUrl()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri, responseContent, noOauthHeaders: true);
            client.Auth.CreateAuthorizationUrl(SimklPkce.Create());
            client.CodeVerifier.ShouldNotBeNull();
            client.OAuthAuthorizationCode = MockAuthCode;

            SimklResponse<SimklAuthorization> response = await client.Auth.GetAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
            client.CodeVerifier.ShouldBeNull();
        }

        [Fact]
        public async Task TestGetAuthorizationWithCodeAndCodeVerifier()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, GetAuthorizationUri, RequestContent, responseContent, noOauthHeaders: true);
            client.Authorization = null;

            SimklResponse<SimklAuthorization> response = await client.Auth.GetAuthorizationAsync(MockAuthCode, CodeVerifier,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationWithAllParameters()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, GetAuthorizationUri, RequestContent, responseContent, noOauthHeaders: true);

            // The explicitly given client secret is used, not the (missing) one of the client.
            client.ClientSecret = null;

            SimklResponse<SimklAuthorization> response = await client.Auth.GetAuthorizationAsync(MockAuthCode, CodeVerifier,
                TestConstants.ClientID, TestConstants.ClientSecret, TestConstants.RedirectURI, TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationWithoutClientSecret()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, GetAuthorizationUri, """{"grant_type":"authorization_code","code":"mockAuthCode","code_verifier":"dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk","client_id":"simklClientID","redirect_uri":"urn:ietf:wg:oauth:2.0:oob"}""", responseContent, noOauthHeaders: true);

            SimklResponse<SimklAuthorization> response = await client.Auth.GetAuthorizationAsync(MockAuthCode, CodeVerifier,
                TestConstants.ClientID, null, TestConstants.RedirectURI, TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationFailureKeepsCodeVerifier()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri, HttpStatusCode.BadRequest, true);
            client.OAuthAuthorizationCode = MockAuthCode;
            client.CodeVerifier = CodeVerifier;

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.GetAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklApiAuthenticationOAuthException>();

            client.CodeVerifier.ShouldBe(CodeVerifier);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest, typeof(SimklApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.Unauthorized, typeof(SimklApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.NotFound, typeof(SimklApiNotFoundException))]
        public async Task TestGetAuthorizationThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri, statusCode, true);

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.GetAuthorizationAsync(MockAuthCode, CodeVerifier,
                TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);
        }

        [Fact]
        public async Task TestGetAuthorizationThrowsApiExceptionWithErrorResponse()
        {
            string errorContent = await TestUtility.GetJsonFileContentAsync("Authentication\\authorizationerror.json");

            SimklClient client = ModuleTestUtility.GetClient(GetAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent(errorContent) });

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.GetAuthorizationAsync(MockAuthCode, CodeVerifier,
                TestContext.Current.CancellationToken);
            SimklApiAuthenticationOAuthException exception = await act.ShouldThrowAsync<SimklApiAuthenticationOAuthException>();

            exception.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            exception.ResponseContent.ShouldBe(errorContent);
            exception.Error.ShouldBe("invalid_grant");
        }

        [Fact]
        public async Task TestGetAuthorizationDisposesResponseMessageOnError()
        {
            var content = new TrackingStringContent("error");
            SimklClient client = ModuleTestUtility.GetClient(GetAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = content });

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.GetAuthorizationAsync(MockAuthCode, CodeVerifier,
                TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklApiAuthenticationOAuthException>();

            content.IsDisposed.ShouldBeTrue();
        }

        [Fact]
        public async Task TestGetAuthorizationThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri);

            // Neither an authorization code nor a code verifier in the client
            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.GetAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.GetAuthorizationAsync("auth code", CodeVerifier, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.GetAuthorizationAsync(MockAuthCode, null!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.GetAuthorizationAsync(MockAuthCode, new string('a', 42), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.GetAuthorizationAsync(MockAuthCode, CodeVerifier, "client id", null, TestConstants.RedirectURI,
                TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.GetAuthorizationAsync(MockAuthCode, CodeVerifier, TestConstants.ClientID, string.Empty, TestConstants.RedirectURI,
                TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.GetAuthorizationAsync(MockAuthCode, CodeVerifier, TestConstants.ClientID, null, "redirect uri",
                TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();
        }

        private static void ValidateResponse(SimklResponse<SimklAuthorization> response, SimklClient client)
        {
            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            SimklAuthorization authorization = response.Content;
            authorization.AccessToken.ShouldBe(TestConstants.MockAccessToken);
            authorization.RefreshToken.ShouldBe(TestConstants.MockRefreshToken);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.Scope.ShouldBe(SimklAccessScope.ReadWrite);
            authorization.ExpiresInSeconds.ShouldBe(SimklAuthorization.DefaultExpiresInSeconds);
            authorization.CreatedAtDateTime.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(10));
            authorization.IsExpired.ShouldBeFalse();

            client.Authorization.ShouldBeSameAs(authorization);
        }

        private sealed class TrackingStringContent(string content) : StringContent(content)
        {
            public bool IsDisposed { get; private set; }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    IsDisposed = true;

                base.Dispose(disposing);
            }
        }
    }
}
