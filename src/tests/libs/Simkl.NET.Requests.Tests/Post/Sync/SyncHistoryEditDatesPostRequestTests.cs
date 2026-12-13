#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Sync
{
    public sealed class SyncHistoryEditDatesPostRequestTests
    {
        [Fact]
        public void TestSyncHistoryEditDatesPostRequestHasValidURIPath()
        {
            var request = new SyncHistoryEditDatesPostRequest { SimklSyncHistoryPost = new SimklSyncHistoryPost() };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("sync/history/edit-dates", UriKind.Relative));
        }

        [Fact]
        public void TestSyncHistoryEditDatesPostRequestHasValidOAuthRequirement()
        {
            var request = new SyncHistoryEditDatesPostRequest { SimklSyncHistoryPost = default! };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncHistoryEditDatesPostRequestIsPostRequest()
        {
            var request = new SyncHistoryEditDatesPostRequest { SimklSyncHistoryPost = default! };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestSyncHistoryEditDatesPostRequestValidateThrowsWithoutPayload()
        {
            var request = new SyncHistoryEditDatesPostRequest { SimklSyncHistoryPost = default! };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSyncHistoryEditDatesPostRequestValidateThrowsWithEmptyPayload()
        {
            var request = new SyncHistoryEditDatesPostRequest { SimklSyncHistoryPost = new SimklSyncHistoryPost() };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklPostValidationException>();
        }
    }
}
