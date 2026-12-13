#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Sync
{
    public sealed class SyncHistoryAddPostRequestTests
    {
        private const string URIPath = "sync/history";

        [Theory]
        [InlineData(null, null, URIPath)]
        [InlineData("yes", null, $"{URIPath}?allow_rewatch=yes")]
        [InlineData(null, "yes", $"{URIPath}?skip_auto_watching=yes")]
        [InlineData("yes", "yes", $"{URIPath}?allow_rewatch=yes&skip_auto_watching=yes")]
        public void TestSyncHistoryAddPostRequestHasValidURIPath(string? allowRewatch, string? skipAutoWatching, string expectedURIPath)
        {
            var request = new SyncHistoryAddPostRequest
            {
                SimklSyncHistoryPost = new SimklSyncHistoryPost(),
                AllowRewatch = allowRewatch,
                SkipAutoWatching = skipAutoWatching
            };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestSyncHistoryAddPostRequestHasValidOAuthRequirement()
        {
            var request = new SyncHistoryAddPostRequest { SimklSyncHistoryPost = default! };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncHistoryAddPostRequestIsPostRequest()
        {
            var request = new SyncHistoryAddPostRequest { SimklSyncHistoryPost = default! };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestSyncHistoryAddPostRequestValidateThrowsWithoutPayload()
        {
            var request = new SyncHistoryAddPostRequest { SimklSyncHistoryPost = default! };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSyncHistoryAddPostRequestValidateThrowsWithEmptyPayload()
        {
            var request = new SyncHistoryAddPostRequest { SimklSyncHistoryPost = new SimklSyncHistoryPost() };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklPostValidationException>();
        }
    }
}
