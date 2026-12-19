#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace SimklNET.AuthModule
{
    public sealed class RevokeAuthorizationTests
    {
        private const string RevokeAuthorizationUri = "oauth2/revoke";
        private const string AccessTokenWithHintRequestContent = """{"token":"simkl_at_mockAccessToken","token_type_hint":"access_token","client_id":"simklClientID","client_secret":"simklClientSecret"}""";

        [Fact]
        public async Task TestRevokeAuthorization()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RevokeAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RevokeAuthorizationUri, AccessTokenWithHintRequestContent, HttpStatusCode.OK, noOauthHeaders: true);
            client.Authorization = TestConstants.MockAuthorization;

            SimklResponse response = await client.Auth.RevokeAuthorizationAsync(TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            ValidateRevokedState(client);
        }

        [Theory]
        [InlineData(null, """{"token":"simkl_at_mockAccessToken","client_id":"simklClientID","client_secret":"simklClientSecret"}""")]
        [InlineData(SimklTokenTypeHint.AccessToken, AccessTokenWithHintRequestContent)]
        public async Task TestRevokeAuthorizationWithAccessToken(SimklTokenTypeHint? tokenTypeHint, string requestContent)
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RevokeAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RevokeAuthorizationUri, requestContent, HttpStatusCode.OK, noOauthHeaders: true);
            client.Authorization = TestConstants.MockAuthorization;

            SimklResponse response = await client.Auth.RevokeAuthorizationAsync(TestConstants.MockAuthorization.AccessToken!, tokenTypeHint,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            ValidateRevokedState(client);
        }

        [Fact]
        public async Task TestRevokeAuthorizationWithRefreshToken()
        {
            // Revoking the refresh token also invalidates the access token of the same grant.
            SimklClient client = ModuleTestUtility.GetOAuthClient(RevokeAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RevokeAuthorizationUri, """{"token":"simkl_rt_mockRefreshToken","token_type_hint":"refresh_token","client_id":"simklClientID","client_secret":"simklClientSecret"}""", HttpStatusCode.OK, noOauthHeaders: true);
            client.Authorization = TestConstants.MockAuthorization;

            SimklResponse response = await client.Auth.RevokeAuthorizationAsync(TestConstants.MockAuthorization.RefreshToken!,
                SimklTokenTypeHint.RefreshToken, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            ValidateRevokedState(client);
        }

        [Fact]
        public async Task TestRevokeAuthorizationWithOtherTokenKeepsAuthorization()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RevokeAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RevokeAuthorizationUri, """{"token":"otherAccessToken","client_id":"simklClientID","client_secret":"simklClientSecret"}""", HttpStatusCode.OK, noOauthHeaders: true);
            SimklAuthorization authorization = TestConstants.MockAuthorization;
            client.Authorization = authorization;

            SimklResponse response = await client.Auth.RevokeAuthorizationAsync("otherAccessToken", cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            client.Authorization.ShouldBeSameAs(authorization);
            client.Authorization.IsValid.ShouldBeTrue();
        }

        [Fact]
        public async Task TestRevokeAuthorizationWithAllParameters()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RevokeAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RevokeAuthorizationUri, AccessTokenWithHintRequestContent, HttpStatusCode.OK, noOauthHeaders: true);
            client.Authorization = TestConstants.MockAuthorization;

            SimklResponse response = await client.Auth.RevokeAuthorizationAsync(TestConstants.MockAuthorization.AccessToken!,
                SimklTokenTypeHint.AccessToken, TestConstants.ClientID, TestConstants.ClientSecret, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            ValidateRevokedState(client);
        }

        [Fact]
        public async Task TestRevokeAuthorizationDoesNotSendBearerHeaderOnSubsequentRequest()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RevokeAuthorizationUri, HttpStatusCode.OK, true);
            client.Authorization = TestConstants.MockAuthorization;

            SimklResponse revokeResponse = await client.Auth.RevokeAuthorizationAsync(TestContext.Current.CancellationToken);
            revokeResponse.IsSuccess.ShouldBeTrue();
            ValidateRevokedState(client);

            string activitiesJson = await TestUtility.GetJsonFileContentAsync("Sync\\activities.json");
            AuthenticationHeaderValue? capturedAuthHeader = null;

            ModuleTestUtility.SetClient(client, "sync/activities", requestMessage =>
            {
                capturedAuthHeader = requestMessage.Headers.Authorization;
                return new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(activitiesJson, Encoding.UTF8, "application/json")
                };
            });

            SimklResponse<SimklSyncActivities> activitiesResponse = await client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);
            activitiesResponse.IsSuccess.ShouldBeTrue();
            capturedAuthHeader.ShouldBeNull();
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest, typeof(SimklApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.Unauthorized, typeof(SimklApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.NotFound, typeof(SimklApiNotFoundException))]
        public async Task TestRevokeAuthorizationThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RevokeAuthorizationUri, statusCode, true);
            SimklAuthorization authorization = TestConstants.MockAuthorization;
            client.Authorization = authorization;

            Func<Task<SimklResponse>> act = () => client.Auth.RevokeAuthorizationAsync(TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);

            client.Authorization.ShouldBeSameAs(authorization);
        }

        [Fact]
        public async Task TestRevokeAuthorizationThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RevokeAuthorizationUri);
            client.Authorization = null;

            Func<Task<SimklResponse>> act = () => client.Auth.RevokeAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.RevokeAuthorizationAsync("access token", cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.RevokeAuthorizationAsync(TestConstants.MockAccessToken, SimklTokenTypeHint.Unspecified,
                TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            act = () => client.Auth.RevokeAuthorizationAsync(TestConstants.MockAccessToken, null, "client id", null,
                TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();
        }

        private static void ValidateRevokedState(SimklClient client)
        {
            client.Authorization.ShouldNotBeNull();
            client.Authorization.AccessToken.ShouldBeEmpty();
            client.Authorization.RefreshToken.ShouldBeEmpty();
            client.Authorization.IsExpired.ShouldBeTrue();
            client.Authorization.IsValid.ShouldBeFalse();
            client.Authorization.IsRefreshPossible.ShouldBeFalse();
        }
    }
}
