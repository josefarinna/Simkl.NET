using System.Net;

namespace SimklNET.AuthModule
{
    public sealed class GenerateDeviceTests
    {
        private const string GenerateDeviceUri = "oauth2/device";

        [Theory]
        [InlineData(null, """{"client_id":"simklClientID"}""")]
        [InlineData(SimklAccessScope.ReadWrite, """{"client_id":"simklClientID","scope":"media:read media:write"}""")]
        public async Task TestGenerateDevice(SimklAccessScope? scope, string requestContent)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\device.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GenerateDeviceUri);
            ModuleTestUtility.AddMockExpectationResponse(client, GenerateDeviceUri, requestContent, responseContent, noOauthHeaders: true);
            SimklResponse<SimklDevice> response = await client.Auth.GenerateDeviceAsync(scope, TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGenerateDeviceWithClientID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Authentication\\device.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GenerateDeviceUri);
            ModuleTestUtility.AddMockExpectationResponse(client, GenerateDeviceUri, """{"client_id":"simklClientID","scope":"media:read"}""", responseContent, noOauthHeaders: true);
            SimklResponse<SimklDevice> response = await client.Auth.GenerateDeviceAsync(TestConstants.ClientID, SimklAccessScope.Read,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized, typeof(SimklApiAuthenticationDeviceException))]
        [InlineData(HttpStatusCode.NotFound, typeof(SimklApiNotFoundException))]
        public async Task TestGenerateDeviceThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GenerateDeviceUri, statusCode, true);

            Func<Task<SimklResponse<SimklDevice>>> act = () => client.Auth.GenerateDeviceAsync(cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);

            client.Device.ShouldBeNull();
        }

        [Fact]
        public async Task TestGenerateDeviceThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GenerateDeviceUri);

            Func<Task<SimklResponse<SimklDevice>>> act = () => client.Auth.GenerateDeviceAsync("client id", cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Auth.GenerateDeviceAsync(SimklAccessScope.Unspecified, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();
        }

        private static void ValidateResponse(SimklResponse<SimklDevice> response, SimklClient client)
        {
            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            SimklDevice device = response.Content;
            device.DeviceCode.ShouldBe(TestConstants.MockDeviceCode);
            device.UserCode.ShouldBe(TestConstants.MockUserCode);
            device.VerificationUri.ShouldBe(TestConstants.DeviceVerificationUri);
            device.VerificationUriComplete.ShouldBe(TestConstants.DeviceVerificationUriComplete);
            device.ExpiresInSeconds.ShouldBe(TestConstants.DeviceExpiresIn);
            device.IntervalInSeconds.ShouldBe(TestConstants.DeviceInterval);
            device.CreatedAt.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(10));
            device.IsExpiredUnused.ShouldBeFalse();
            device.IsValid.ShouldBeTrue();

            client.Device.ShouldBe(device);
        }
    }
}
