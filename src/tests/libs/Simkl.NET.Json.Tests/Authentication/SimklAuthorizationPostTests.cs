namespace SimklNET.Json.Authentication
{
    public sealed class SimklAuthorizationPostTests
    {
        private const string CodeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";

        [Fact]
        public void TestSimklAuthorizationPostDefaultConstructor()
        {
            var post = new SimklAuthorizationPost();

            post.Code.ShouldBeNull();
            post.CodeVerifier.ShouldBeNull();
            post.ClientID.ShouldBeNull();
            post.ClientSecret.ShouldBeNull();
            post.RedirectUri.ShouldBeNull();
            post.GrantType.ShouldBe(SimklAccessTokenGrantType.AuthorizationCode);
        }

        [Fact]
        public void TestSimklAuthorizationPostToStringRedactsSecrets()
        {
            var post = new SimklAuthorizationPost
            {
                Code = "authorizationCode",
                CodeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk",
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret,
                RedirectUri = TestConstants.RedirectURI
            };

            post.ToString().ShouldBe($"SimklAuthorizationPost {{ GrantType = {SimklAccessTokenGrantType.AuthorizationCode}, Code = ***, CodeVerifier = ***, "
                + $"ClientID = {TestConstants.ClientID}, ClientSecret = ***, RedirectUri = {TestConstants.RedirectURI} }}");
        }

        [Fact]
        public async Task TestSimklAuthorizationPostSerialization()
        {
            var post = new SimklAuthorizationPost
            {
                Code = "code",
                CodeVerifier = CodeVerifier,
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret,
                RedirectUri = TestConstants.RedirectURI
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Authentication\\authorizationpost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestSimklAuthorizationPostSerializationOmitsNullValues()
        {
            var post = new SimklAuthorizationPost
            {
                Code = "code",
                CodeVerifier = CodeVerifier,
                ClientID = TestConstants.ClientID,
                RedirectUri = TestConstants.RedirectURI
            };

            string expectedJson = await TestUtility.GetCompactJsonFileContentAsync("Authentication\\authorizationpost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestSimklAuthorizationPostValidate()
        {
            var post = new SimklAuthorizationPost
            {
                Code = "code",
                CodeVerifier = CodeVerifier,
                ClientID = "clientID",
                ClientSecret = "clientSecret",
                RedirectUri = "https://example.com/callback"
            };

            // Valid post
            Action act = () => post.Validate();
            act.ShouldNotThrow();

            // Code validation
            post.Code = null;
            act.ShouldThrow<ArgumentException>();

            post.Code = string.Empty;
            act.ShouldThrow<ArgumentException>();

            post.Code = "   ";
            act.ShouldThrow<ArgumentException>();

            post.Code = "code with spaces";
            act.ShouldThrow<ArgumentException>();

            post.Code = "code";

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

            // RedirectUri validation
            post.RedirectUri = null;
            act.ShouldThrow<ArgumentException>();

            post.RedirectUri = string.Empty;
            act.ShouldThrow<ArgumentException>();

            post.RedirectUri = "   ";
            act.ShouldThrow<ArgumentException>();

            post.RedirectUri = "redirectUri with spaces";
            act.ShouldThrow<ArgumentException>();

            post.RedirectUri = "https://example.com/callback";
            act.ShouldNotThrow();
        }

        [Fact]
        public void TestSimklAuthorizationPostValidateCodeVerifier()
        {
            var post = new SimklAuthorizationPost
            {
                Code = "code",
                CodeVerifier = CodeVerifier,
                ClientID = "clientID",
                RedirectUri = "https://example.com/callback"
            };

            Action act = () => post.Validate();
            act.ShouldNotThrow();

            // PKCE is required, so the code verifier is required
            post.CodeVerifier = null;
            act.ShouldThrow<ArgumentException>();

            post.CodeVerifier = string.Empty;
            act.ShouldThrow<ArgumentException>();

            post.CodeVerifier = "   ";
            act.ShouldThrow<ArgumentException>();

            post.CodeVerifier = "invalid verifier with spaces";
            act.ShouldThrow<ArgumentException>();

            // Too short (< 43 chars) or too long (> 128 chars)
            post.CodeVerifier = new string('a', 42);
            act.ShouldThrow<ArgumentException>();

            post.CodeVerifier = new string('a', 129);
            act.ShouldThrow<ArgumentException>();

            // Exact boundaries (43 and 128 chars) are valid
            post.CodeVerifier = new string('a', 43);
            act.ShouldNotThrow();

            post.CodeVerifier = new string('a', 128);
            act.ShouldNotThrow();

            // Characters outside [A-Za-z0-9-._~]
            post.CodeVerifier = new string('a', 42) + "+";
            act.ShouldThrow<ArgumentException>();

            post.CodeVerifier = new string('a', 42) + "/";
            act.ShouldThrow<ArgumentException>();

            post.CodeVerifier = new string('a', 42) + "=";
            act.ShouldThrow<ArgumentException>();

            post.CodeVerifier = new string('a', 40) + "-._~";
            act.ShouldNotThrow();
        }
    }
}
