#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.Json
{
    public sealed class JsonPayloadContentTests
    {
        [Fact]
        public async Task TestCreateSerializesPayloadAsJson()
        {
            var post = new SimklAuthorizationRefreshPost { RefreshToken = "refreshToken", ClientID = "clientID" };

            using HttpContent content = JsonPayloadContent.Create(post);

            content.Headers.ContentType.ShouldNotBeNull().MediaType.ShouldBe("application/json");
#if SIMKL_NET_4XX_FRAMEWORK_TARGET
            string json = await content.ReadAsStringAsync();
#else
            string json = await content.ReadAsStringAsync(TestContext.Current.CancellationToken);
#endif
            json.ShouldBe("""{"grant_type":"refresh_token","refresh_token":"refreshToken","client_id":"clientID"}""");
        }

#if NET6_0_OR_GREATER
        [Fact]
        public void TestGetTypeInfoFromContextOfType()
            => JsonPayloadContent.GetTypeInfo<SimklAuthorizationRefreshPost>(JsonSerializerContextFactory.GetContext<SimklAuthorizationRefreshPost>())
                .Type.ShouldBe(typeof(SimklAuthorizationRefreshPost));

        [Fact]
        public void TestGetTypeInfoThrowsForTypeNotInContext()
            => Should.Throw<NotSupportedException>(
                () => JsonPayloadContent.GetTypeInfo<SimklAuthorizationRefreshPost>(JsonSerializerContextFactory.GetContext<SimklMovie>()))
                .Message.ShouldContain(typeof(SimklAuthorizationRefreshPost).FullName!);
#endif
    }
}
