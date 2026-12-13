#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Sync
{
    public sealed class SyncHistoryRemovePostRequestTests
    {
        [Fact]
        public void TestSyncHistoryRemovePostRequestHasValidURIPath()
        {
            var request = new SyncHistoryRemovePostRequest { SimklSyncHistoryPost = new SimklSyncHistoryPost() };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("sync/history/remove", UriKind.Relative));
        }

        [Fact]
        public void TestSyncHistoryRemovePostRequestHasValidOAuthRequirement()
        {
            var request = new SyncHistoryRemovePostRequest { SimklSyncHistoryPost = default! };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncHistoryRemovePostRequestIsPostRequest()
        {
            var request = new SyncHistoryRemovePostRequest { SimklSyncHistoryPost = default! };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestSyncHistoryRemovePostRequestValidateThrowsWithoutPayload()
        {
            var request = new SyncHistoryRemovePostRequest { SimklSyncHistoryPost = default! };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSyncHistoryRemovePostRequestValidateThrowsWithEmptyPayload()
        {
            var request = new SyncHistoryRemovePostRequest { SimklSyncHistoryPost = new SimklSyncHistoryPost() };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklPostValidationException>();
        }
    }
}
