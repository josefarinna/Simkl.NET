using System.Net;

namespace SimklNET.AuthModule
{
    public sealed class RefreshAuthorizationTests
    {
        private const string RefreshAuthorizationUri = "oauth2/token";
        private const string RequestContent = """{"grant_type":"refresh_token","refresh_token":"simkl_rt_mockRefreshToken","client_id":"simklClientID","client_secret":"simklClientSecret"}""";

        [Fact]
        public async Task TestRefreshAuthorization()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RefreshAuthorizationUri, RequestContent, responseContent, noOauthHeaders: true);
            SimklResponse<SimklAuthorization> response = await client.Auth.RefreshAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestRefreshAuthorizationWithRefreshToken()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RefreshAuthorizationUri, RequestContent, responseContent, noOauthHeaders: true);
            SimklResponse<SimklAuthorization> response = await client.Auth.RefreshAuthorizationAsync(TestConstants.MockRefreshToken,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestRefreshAuthorizationWithAllParameters()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RefreshAuthorizationUri, """{"grant_type":"refresh_token","refresh_token":"simkl_rt_mockRefreshToken","client_id":"simklClientID"}""", responseContent, noOauthHeaders: true);
            SimklResponse<SimklAuthorization> response = await client.Auth.RefreshAuthorizationAsync(TestConstants.MockRefreshToken,
                TestConstants.ClientID, null, TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest, typeof(SimklApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.Unauthorized, typeof(SimklApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.NotFound, typeof(SimklApiNotFoundException))]
        public async Task TestRefreshAuthorizationThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri, statusCode, true);

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.RefreshAuthorizationAsync(TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);
        }

        [Fact]
        public async Task TestRefreshAuthorizationThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri);
            client.Authorization = null;

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.RefreshAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.RefreshAuthorizationAsync("refresh token", TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.RefreshAuthorizationAsync(TestConstants.MockRefreshToken, "client id", null, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.RefreshAuthorizationAsync(TestConstants.MockRefreshToken, TestConstants.ClientID, string.Empty,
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

            client.Authorization.ShouldBe(authorization);
        }
    }
}
