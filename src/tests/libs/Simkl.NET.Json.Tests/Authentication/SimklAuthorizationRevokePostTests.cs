namespace SimklNET.Json.Authentication
{
    public sealed class SimklAuthorizationRevokePostTests
    {
        [Fact]
        public void TestSimklAuthorizationRevokePostDefaultConstructor()
        {
            var post = new SimklAuthorizationRevokePost();

            post.Token.ShouldBeNull();
            post.ClientID.ShouldBeNull();
            post.ClientSecret.ShouldBeNull();
        }

        [Fact]
        public void TestSimklAuthorizationRevokePostValidate()
        {
            var post = new SimklAuthorizationRevokePost
            {
                Token = "accessToken",
                ClientID = "clientId",
                ClientSecret = "clientSecret"
            };

            // Valid post
            Action act = () => post.Validate();
            act.ShouldNotThrow();

            // Token validation
            post.Token = null;
            act.ShouldThrow<ArgumentException>();

            post.Token = string.Empty;
            act.ShouldThrow<ArgumentException>();

            post.Token = "   ";
            act.ShouldThrow<ArgumentException>();

            post.Token = "token with spaces";
            act.ShouldThrow<ArgumentException>();

            post.Token = "accessToken";

            // ClientID validation
            post.ClientID = null;
            act.ShouldThrow<ArgumentException>();

            post.ClientID = string.Empty;
            act.ShouldThrow<ArgumentException>();

            post.ClientID = "   ";
            act.ShouldThrow<ArgumentException>();

            post.ClientID = "clientId with spaces";
            act.ShouldThrow<ArgumentException>();

            post.ClientID = "clientId";

            // ClientSecret is optional (valid when null for public/PKCE clients)
            post.ClientSecret = null;
            act.ShouldNotThrow();

            post.ClientSecret = string.Empty;
            act.ShouldThrow<ArgumentException>();

            post.ClientSecret = "   ";
            act.ShouldThrow<ArgumentException>();

            post.ClientSecret = "clientSecret with spaces";
            act.ShouldThrow<ArgumentException>();

            post.ClientSecret = "clientSecret";
            act.ShouldNotThrow();

            // TokenTypeHint is optional, but must not be unspecified
            post.TokenTypeHint = SimklTokenTypeHint.RefreshToken;
            act.ShouldNotThrow();

            post.TokenTypeHint = SimklTokenTypeHint.Unspecified;
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSimklAuthorizationRevokePostToStringRedactsSecrets()
        {
            var post = new SimklAuthorizationRevokePost
            {
                Token = TestConstants.MockAccessToken,
                TokenTypeHint = SimklTokenTypeHint.AccessToken,
                ClientID = TestConstants.ClientID
            };

            post.ToString().ShouldBe($"SimklAuthorizationRevokePost {{ Token = ***, TokenTypeHint = {SimklTokenTypeHint.AccessToken}, "
                + $"ClientID = {TestConstants.ClientID}, ClientSecret =  }}");
        }

        [Fact]
        public async Task TestSimklAuthorizationRevokePostSerialization()
        {
            var post = new SimklAuthorizationRevokePost
            {
                Token = TestConstants.MockAccessToken,
                TokenTypeHint = SimklTokenTypeHint.AccessToken,
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Authentication\\authorizationrevokepost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklAuthorizationRevokePostSerializationOmitsNullValues()
        {
            var post = new SimklAuthorizationRevokePost
            {
                Token = TestConstants.MockAccessToken,
                ClientID = TestConstants.ClientID
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Authentication\\authorizationrevokepost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
