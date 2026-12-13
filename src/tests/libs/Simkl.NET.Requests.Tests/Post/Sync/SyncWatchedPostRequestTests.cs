#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Sync
{
    public sealed class SyncWatchedPostRequestTests
    {
        private const string URIPath = "sync/watched";

        [Theory]
        [InlineData(null, URIPath)]
        [InlineData(SimklWatchedExtendedInfo.None, URIPath)]
        [InlineData(SimklWatchedExtendedInfo.Counters, $"{URIPath}?extended=counters")]
        [InlineData(SimklWatchedExtendedInfo.Episodes, $"{URIPath}?extended=episodes")]
        [InlineData(SimklWatchedExtendedInfo.Episodes | SimklWatchedExtendedInfo.Specials, $"{URIPath}?extended=episodes,specials")]
        public void TestSyncWatchedPostRequestHasValidURIPath(SimklWatchedExtendedInfo? extendedInfo, string expectedURIPath)
        {
            var request = new SyncWatchedPostRequest
            {
                SimklSyncWatchedLookupItems = [new SimklSyncWatchedLookupItem()],
                ExtendedInfo = extendedInfo
            };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestSyncWatchedPostRequestHasValidOAuthRequirement()
        {
            var request = new SyncWatchedPostRequest { SimklSyncWatchedLookupItems = default! };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncWatchedPostRequestIsPostRequest()
        {
            var request = new SyncWatchedPostRequest { SimklSyncWatchedLookupItems = default! };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestSyncWatchedPostRequestValidateThrowsWithoutPayload()
        {
            var request = new SyncWatchedPostRequest { SimklSyncWatchedLookupItems = default! };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }
    }
}
