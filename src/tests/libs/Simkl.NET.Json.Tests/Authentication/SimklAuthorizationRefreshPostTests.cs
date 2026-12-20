namespace SimklNET.Json.Authentication
{
    public sealed class SimklAuthorizationRefreshPostTests
    {
        [Fact]
        public void TestSimklAuthorizationRefreshPostDefaultConstructor()
        {
            var post = new SimklAuthorizationRefreshPost();

            post.RefreshToken.ShouldBeNull();
            post.ClientID.ShouldBeNull();
            post.ClientSecret.ShouldBeNull();
            post.GrantType.ShouldBe(SimklAccessTokenGrantType.RefreshToken);
        }

        [Fact]
        public void TestSimklAuthorizationRefreshPostToStringRedactsSecrets()
        {
            var post = new SimklAuthorizationRefreshPost
            {
                RefreshToken = TestConstants.MockRefreshToken,
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            post.ToString().ShouldBe($"SimklAuthorizationRefreshPost {{ GrantType = {SimklAccessTokenGrantType.RefreshToken}, RefreshToken = ***, "
                + $"ClientID = {TestConstants.ClientID}, ClientSecret = *** }}");
        }

        [Fact]
        public async Task TestSimklAuthorizationRefreshPostSerialization()
        {
            var post = new SimklAuthorizationRefreshPost
            {
                RefreshToken = TestConstants.MockRefreshToken,
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Authentication\\authorizationrefreshpost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklAuthorizationRefreshPostSerializationOmitsNullValues()
        {
            var post = new SimklAuthorizationRefreshPost
            {
                RefreshToken = TestConstants.MockRefreshToken,
                ClientID = TestConstants.ClientID
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Authentication\\authorizationrefreshpost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestSimklAuthorizationRefreshPostValidate()
        {
            var post = new SimklAuthorizationRefreshPost
            {
                RefreshToken = "refreshToken",
                ClientID = "clientID",
                ClientSecret = "clientSecret"
            };

            // Valid post
            Action act = () => post.Validate();
            act.ShouldNotThrow();

            // RefreshToken validation
            post.RefreshToken = null;
            act.ShouldThrow<ArgumentException>();

            post.RefreshToken = string.Empty;
            act.ShouldThrow<ArgumentException>();

            post.RefreshToken = "   ";
            act.ShouldThrow<ArgumentException>();

            post.RefreshToken = "refreshToken with spaces";
            act.ShouldThrow<ArgumentException>();

            post.RefreshToken = "refreshToken";

            // ClientID validation
            post.ClientID = null;
            act.ShouldThrow<ArgumentException>();

            post.ClientID = string.Empty;
            act.ShouldThrow<ArgumentException>();

            post.ClientID = "   ";
            act.ShouldThrow<ArgumentException>();

            post.ClientID = "clientID with spaces";
            act.ShouldThrow<ArgumentException>();

            post.ClientID = "clientID";

            // ClientSecret is optional (valid when null for public clients)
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
        }
    }
}
