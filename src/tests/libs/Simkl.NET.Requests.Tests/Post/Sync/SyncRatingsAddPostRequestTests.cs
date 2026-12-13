#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Sync
{
    public sealed class SyncRatingsAddPostRequestTests
    {
        [Fact]
        public void TestSyncRatingsAddPostRequestHasValidURIPath()
        {
            var request = new SyncRatingsAddPostRequest { SimklSyncRatingsPost = new SimklSyncRatingsPost() };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("sync/ratings", UriKind.Relative));
        }

        [Fact]
        public void TestSyncRatingsAddPostRequestHasValidOAuthRequirement()
        {
            var request = new SyncRatingsAddPostRequest { SimklSyncRatingsPost = default! };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncRatingsAddPostRequestIsPostRequest()
        {
            var request = new SyncRatingsAddPostRequest { SimklSyncRatingsPost = default! };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestSyncRatingsAddPostRequestValidateThrowsWithoutPayload()
        {
            var request = new SyncRatingsAddPostRequest { SimklSyncRatingsPost = default! };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSyncRatingsAddPostRequestValidateThrowsWithEmptyPayload()
        {
            var request = new SyncRatingsAddPostRequest { SimklSyncRatingsPost = new SimklSyncRatingsPost() };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklPostValidationException>();
        }
    }
}
