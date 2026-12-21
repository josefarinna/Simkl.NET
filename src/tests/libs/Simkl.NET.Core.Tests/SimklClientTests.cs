namespace SimklNET
{
    public class SimklClientTests
    {
        [Fact]
        public void TestSimklClientWithClientIDAndSecret()
        {
            var client = new SimklClient(TestConstants.ClientID, TestConstants.ClientSecret);

            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBe(TestConstants.ClientSecret);
            client.UserAgent.ShouldNotBeNullOrEmpty();
        }

        [Fact]
        public void TestSimklClientDefaultAppVersionAndUserAgentUseLibraryVersion()
        {
            var client = new SimklClient(TestConstants.ClientID);

            // The package version (e.g. "0.1.0") is the start of the assembly version (e.g. "0.1.0.5").
            string packageNumericVersion = TestUtility.GetNumericVersion(client.AppVersion);
            string assemblyNumericVersion = TestUtility.GetLibraryNumericVersion();

            client.AppVersion.ShouldNotBeNullOrWhiteSpace();
            client.AppVersion.ShouldNotContain("+");
            (assemblyNumericVersion == packageNumericVersion || assemblyNumericVersion.StartsWith(packageNumericVersion + ".", StringComparison.Ordinal)).ShouldBeTrue();
            client.AppName.ShouldBe("simkl-net");
            client.UserAgent.ShouldBe($"Simkl.NET/{client.AppVersion}");
        }

        [Fact]
        public void TestSimklClientWithUserAgent()
        {
            const string customUserAgent = "CustomUserAgent/1.0";
            var client = new SimklClient(TestConstants.ClientID, TestConstants.ClientSecret, customUserAgent);

            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBe(TestConstants.ClientSecret);
            client.UserAgent.ShouldBe(customUserAgent);
        }

        [Fact]
        public void TestSimklClientCreate()
        {
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBe(TestConstants.ClientSecret);
            client.UserAgent.ShouldNotBeNullOrEmpty();
        }

        [Fact]
        public void TestSimklClientCreateWithUserAgent()
        {
            const string customUserAgent = "CustomUserAgent/1.0";
            var client = SimklClient.Create(TestConstants.ClientID, TestConstants.ClientSecret, customUserAgent);

            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBe(TestConstants.ClientSecret);
            client.UserAgent.ShouldBe(customUserAgent);
        }

        [Fact]
        public void TestSimklClientThrowsArgumentNullExceptionWhenContextIsNull()
        {
            Action act = () => _ = new SimklClient(null!);
            act.ShouldThrow<ArgumentNullException>();
        }

        [Theory]
        [InlineData("my app/1.0 [beta]")]
        [InlineData("MyApp/1.0 (unclosed")]
        [InlineData("MyApp/1.0\r\nX-Injected: 1")]
        [InlineData("")]
        [InlineData(" ")]
        public void TestSimklClientUserAgentThrowsArgumentException(string userAgent)
        {
            var client = new SimklClient("clientID");

            Should.Throw<ArgumentException>(() => client.UserAgent = userAgent);
            client.UserAgent.ShouldBe($"Simkl.NET/{client.AppVersion}");
        }

        // The constructor rejects the same values as the setter: only null uses the default user agent.
        [Theory]
        [InlineData("MyApp/1.0 (unclosed")]
        [InlineData("")]
        [InlineData("   ")]
        public void TestSimklClientWithInvalidUserAgentThrowsArgumentException(string userAgent)
        {
            Should.Throw<ArgumentException>(() => new SimklClient("clientID", userAgent: userAgent));
            Should.Throw<ArgumentException>(() => SimklClient.Create("clientID", userAgent: userAgent));
        }

        [Fact]
        public void TestSimklClientProperties()
        {
            var client = new SimklClient(TestConstants.ClientID, TestConstants.ClientSecret);

            client.ClientID = "newClientID";
            client.ClientID.ShouldBe("newClientID");

            client.ClientSecret = "newClientSecret";
            client.ClientSecret.ShouldBe("newClientSecret");

            client.AppName.ShouldBe("simkl-net");
            client.AppName = "my-app";
            client.AppName.ShouldBe("my-app");

            client.AppVersion = "1.2";
            client.AppVersion.ShouldBe("1.2");

            client.CodeVerifier = "verifier";
            client.CodeVerifier.ShouldBe("verifier");

            client.OAuthAuthorizationCode = "authCode123";
            client.OAuthAuthorizationCode.ShouldBe("authCode123");

            var authorization = new SimklAuthorization { AccessToken = "accessToken" };
            client.Authorization = authorization;
            client.Authorization.ShouldBe(authorization);

            var device = new SimklDevice { DeviceCode = "deviceCode" };
            client.Device = device;
            client.Device.ShouldBe(device);

            client.AntiForgeryToken.ShouldNotBeNullOrEmpty();

            client.IgnoreOAuthIfOptional = true;
            client.IgnoreOAuthIfOptional.ShouldBeTrue();

            client.UserAgent = "NewUserAgent/2.0";
            client.UserAgent.ShouldBe("NewUserAgent/2.0");

            var customHttpClientProvider = new DefaultHttpClientProvider();
            client.HttpClientProvider = customHttpClientProvider;
            client.HttpClientProvider.ShouldBe(customHttpClientProvider);
        }

        [Fact]
        public void TestSimklClientModules()
        {
            var client = new SimklClient(TestConstants.ClientID, TestConstants.ClientSecret);

            client.Auth.ShouldNotBeNull();
            client.Sync.ShouldNotBeNull();
        }
    }
}
