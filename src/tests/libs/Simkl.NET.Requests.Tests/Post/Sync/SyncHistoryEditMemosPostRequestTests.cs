#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Sync
{
    public sealed class SyncHistoryEditMemosPostRequestTests
    {
        [Fact]
        public void TestSyncHistoryEditMemosPostRequestHasValidURIPath()
        {
            var request = new SyncHistoryEditMemosPostRequest { SimklSyncMemosPost = new SimklSyncMemosPost() };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("sync/history/edit-memos", UriKind.Relative));
        }

        [Fact]
        public void TestSyncHistoryEditMemosPostRequestHasValidOAuthRequirement()
        {
            var request = new SyncHistoryEditMemosPostRequest { SimklSyncMemosPost = default! };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncHistoryEditMemosPostRequestIsPostRequest()
        {
            var request = new SyncHistoryEditMemosPostRequest { SimklSyncMemosPost = default! };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestSyncHistoryEditMemosPostRequestValidateThrowsWithoutPayload()
        {
            var request = new SyncHistoryEditMemosPostRequest { SimklSyncMemosPost = default! };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSyncHistoryEditMemosPostRequestValidateThrowsWithEmptyPayload()
        {
            var request = new SyncHistoryEditMemosPostRequest { SimklSyncMemosPost = new SimklSyncMemosPost() };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklPostValidationException>();
        }
    }
}
