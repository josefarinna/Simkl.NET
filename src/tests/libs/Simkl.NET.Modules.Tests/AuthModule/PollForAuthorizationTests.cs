using System.Net;
using System.Text;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.AuthModule
{
    public sealed class PollForAuthorizationTests
    {
        private const string PollForAuthorizationUri = "oauth2/token";
        private const string RequestContent = """{"grant_type":"urn:ietf:params:oauth:grant-type:device_code","device_code":"mockDeviceCode","client_id":"simklClientID","client_secret":"simklClientSecret"}""";
        private const string AuthorizationPendingJson = """{"error":"authorization_pending","error_description":"The user has not yet approved the request"}""";
        private const string SlowDownJson = """{"error":"slow_down","error_description":"Polling too fast"}""";
        private const string ExpiredTokenJson = """{"error":"expired_token","error_description":"The device code has expired"}""";
        private const string InvalidClientJson = """{"error":"invalid_client","error_description":"Unknown client"}""";

        [Fact]
        public async Task TestPollForAuthorization()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication/authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContent, responseContent, noOauthHeaders: true);
            client.Authorization = null;
            client.Device = TestConstants.MockDevice;

            SimklResponse<SimklAuthorization> response = await client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Fact]
        public async Task TestPollForAuthorizationAfterGenerateDevice()
        {
            string deviceContent = await TestUtility.GetJsonFileContentAsync("Authentication/device.json");
            string authorizationContent = await TestUtility.GetJsonFileContentAsync("Authentication/authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("oauth2/device", deviceContent, noOauthHeaders: true);
            client.Authorization = null;

            SimklResponse<SimklDevice> deviceResponse = await client.Auth.GenerateDeviceAsync(cancellationToken: TestContext.Current.CancellationToken);
            deviceResponse.IsSuccess.ShouldBeTrue();
            client.Device.ShouldNotBeNull();

            ModuleTestUtility.SetClient(client, PollForAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(authorizationContent, Encoding.UTF8, "application/json") });

            SimklResponse<SimklAuthorization> response = await client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Theory]
        [InlineData(AuthorizationPendingJson)]
        [InlineData(SlowDownJson)]
        public async Task TestPollForAuthorizationWithPolling(string pendingContent)
        {
            string authorizationContent = await TestUtility.GetJsonFileContentAsync("Authentication/authorization.json");
            var requestContents = new List<string>();

            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, requestMessage =>
            {
                requestContents.Add(requestMessage.Content!.ReadAsStringAsync().GetAwaiter().GetResult());

                return requestContents.Count == 1
                    ? new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent(pendingContent, Encoding.UTF8, "application/json") }
                    : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(authorizationContent, Encoding.UTF8, "application/json") };
            });

            SimklResponse<SimklAuthorization> response = await client.Auth.PollForAuthorizationAsync(CreateDevice(1, 60),
                TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);

            requestContents.Count.ShouldBe(2);
            requestContents[0].ShouldBe(RequestContent);
            requestContents[1].ShouldBe(RequestContent);
        }

        [Fact]
        public async Task TestPollForAuthorizationWithDevice()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication/authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContent, responseContent, noOauthHeaders: true);
            client.Authorization = null;

            SimklResponse<SimklAuthorization> response = await client.Auth.PollForAuthorizationAsync(TestConstants.MockDevice,
                TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Fact]
        public async Task TestPollForAuthorizationWithAllParameters()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication/authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContent, responseContent, noOauthHeaders: true);
            client.Authorization = null;

            SimklResponse<SimklAuthorization> response = await client.Auth.PollForAuthorizationAsync(TestConstants.MockDevice,
                TestConstants.ClientID, TestConstants.ClientSecret, TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Fact]
        public async Task TestPollForAuthorizationWithoutClientSecret()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication/authorization.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, """{"grant_type":"urn:ietf:params:oauth:grant-type:device_code","device_code":"mockDeviceCode","client_id":"simklClientID"}""", responseContent, noOauthHeaders: true);
            client.Authorization = null;
            client.ClientSecret = null;
            client.Device = TestConstants.MockDevice;

            SimklResponse<SimklAuthorization> response = await client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest, ExpiredTokenJson)]
        [InlineData(HttpStatusCode.BadRequest, InvalidClientJson)]
        [InlineData(HttpStatusCode.BadRequest, "")]
        [InlineData(HttpStatusCode.Unauthorized, "")]
        public async Task TestPollForAuthorizationThrowsApiException(HttpStatusCode statusCode, string responseContent)
        {
            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri,
                _ => new HttpResponseMessage(statusCode) { Content = new StringContent(responseContent, Encoding.UTF8, "application/json") });
            client.Device = TestConstants.MockDevice;

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            SimklApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<SimklApiAuthenticationDeviceException>();
            exception.StatusCode.ShouldBe(statusCode);
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsServerException()
        {
            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, HttpStatusCode.InternalServerError);
            client.Device = TestConstants.MockDevice;

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            SimklApiServerException exception = await act.ShouldThrowAsync<SimklApiServerException>();
            exception.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionWhenPollingTimesOut()
        {
            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent(AuthorizationPendingJson, Encoding.UTF8, "application/json") });

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(CreateDevice(1, 1),
                TestContext.Current.CancellationToken);
            SimklApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<SimklApiAuthenticationDeviceException>();
            exception.Message.ShouldContain("Device authorization polling timed out.");
            exception.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionForUnexpectedSuccessStatusCode()
        {
            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.NoContent) { Content = new StringContent(string.Empty) });
            client.Device = TestConstants.MockDevice;

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            SimklApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<SimklApiAuthenticationDeviceException>();
            exception.StatusCode.ShouldBe(HttpStatusCode.NoContent);
            exception.RequestUri.ShouldNotBeNull().AbsolutePath.ShouldBe("/oauth2/token");
        }

        [Theory]
        [InlineData(HttpStatusCode.OK, null)]
        [InlineData(HttpStatusCode.OK, "null")]
        [InlineData(HttpStatusCode.NoContent, null)]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionForResponseWithoutAuthorization(HttpStatusCode statusCode, string? content)
        {
            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, _ => new HttpResponseMessage(statusCode)
            {
                Content = content != null ? new StringContent(content, Encoding.UTF8, "application/json") : null
            });
            client.Device = TestConstants.MockDevice;

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            SimklApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<SimklApiAuthenticationDeviceException>();
            exception.StatusCode.ShouldBe(statusCode);
        }

        [Theory]
        [InlineData("null")]
        [InlineData("")]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionForStreamedResponseWithoutAuthorization(string content)
        {
            // A content of the network is read only once, and without a Content-Length (chunked) when it is not seekable.
            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, _ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new NonSeekableStream(Encoding.UTF8.GetBytes(content)))
            });
            client.Device = TestConstants.MockDevice;

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            SimklApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<SimklApiAuthenticationDeviceException>();
            exception.StatusCode.ShouldBe(HttpStatusCode.OK);
            exception.ResponseContent.ShouldBe(content);
            exception.Message.ShouldContain("unexpected response");
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionWithoutWaitingWhenDeviceExpiresBeforeNextPoll()
        {
            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent(AuthorizationPendingJson, Encoding.UTF8, "application/json") });

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // The device code expires in 2 seconds, before the next poll in 30 seconds.
            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(CreateDevice(30, 2),
                TestContext.Current.CancellationToken);
            SimklApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<SimklApiAuthenticationDeviceException>();
            exception.Message.ShouldContain("Device authorization polling timed out.");
            stopwatch.Elapsed.ShouldBeLessThan(TimeSpan.FromSeconds(10));
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionWhenDeviceExpiresDuringSlowRequests()
        {
            // Each request takes 0.6 seconds, so the device code expires before the sum of the intervals (1 second each) reaches 3.
            SimklClient client = ModuleTestUtility.GetAsyncClient(PollForAuthorizationUri, async _ =>
            {
                await Task.Delay(600, TestContext.Current.CancellationToken);
                return new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent(AuthorizationPendingJson, Encoding.UTF8, "application/json") };
            });

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(CreateDevice(1, 3),
                TestContext.Current.CancellationToken);
            SimklApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<SimklApiAuthenticationDeviceException>();
            exception.Message.ShouldContain("Device authorization polling timed out.");
        }

        [Fact]
        public async Task TestPollForAuthorizationDisposesPendingResponseAndRequests()
        {
            string authorizationContent = await TestUtility.GetJsonFileContentAsync("Authentication/authorization.json");
            var pendingContent = new TrackingStringContent(AuthorizationPendingJson);
            var requests = new List<HttpRequestMessage>();
            bool pendingContentDisposedBeforeNextPoll = false;

            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, requestMessage =>
            {
                requests.Add(requestMessage);

                if (requests.Count == 1)
                    return new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = pendingContent };

                pendingContentDisposedBeforeNextPoll = pendingContent.IsDisposed;
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(authorizationContent, Encoding.UTF8, "application/json") };
            });

            await client.Auth.PollForAuthorizationAsync(CreateDevice(1, 60), TestContext.Current.CancellationToken);

            // The pending response is released before waiting for the next poll, and every poll request is disposed.
            pendingContentDisposedBeforeNextPoll.ShouldBeTrue();
            requests.Count.ShouldBe(2);

            foreach (HttpRequestMessage request in requests)
                Should.Throw<ObjectDisposedException>(() => request.Content!.ReadAsStringAsync());
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);

            // No device in the client
            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            // Expired unused device
            act = () => client.Auth.PollForAuthorizationAsync(CreateDevice(TestConstants.DeviceInterval, 0), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            // Invalid device
            SimklDevice invalidDevice = CreateDevice(TestConstants.DeviceInterval, TestConstants.DeviceExpiresIn);
            invalidDevice.DeviceCode = string.Empty;

            act = () => client.Auth.PollForAuthorizationAsync(invalidDevice, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            act = () => client.Auth.PollForAuthorizationAsync(TestConstants.MockDevice, "client id", null, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.PollForAuthorizationAsync(TestConstants.MockDevice, TestConstants.ClientID, string.Empty,
                TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task TestPollForAuthorizationDisposesResponseMessageOnError()
        {
            var content = new TrackingStringContent(ExpiredTokenJson);
            SimklClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = content });
            client.Device = TestConstants.MockDevice;

            Func<Task<SimklResponse<SimklAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklApiAuthenticationDeviceException>();

            content.IsDisposed.ShouldBeTrue();
        }

        private static SimklDevice CreateDevice(uint interval, uint expiresIn) => new()
        {
            DeviceCode = TestConstants.MockDeviceCode,
            UserCode = TestConstants.MockUserCode,
            VerificationUri = TestConstants.DeviceVerificationUri,
            ExpiresIn = expiresIn,
            Interval = interval
        };

        private static void ValidateSuccessResponse(SimklResponse<SimklAuthorization> response, SimklClient client)
        {
            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            SimklAuthorization authorization = response.Content;
            authorization.AccessToken.ShouldBe(TestConstants.MockAccessToken);
            authorization.RefreshToken.ShouldBe(TestConstants.MockRefreshToken);
            authorization.Scope.ShouldBe(SimklAccessScope.ReadWrite);
            authorization.TokenType.ShouldBe(SimklAccessTokenType.Bearer);
            authorization.CreatedAtDateTime.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(15));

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

        /// <summary>A stream that can only be read once, as the content of a response read from the network.</summary>
        private sealed class NonSeekableStream(byte[] buffer) : MemoryStream(buffer)
        {
            public override bool CanSeek => false;
        }
    }
}
