#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Sync
{
    public sealed class SyncRatingsRemovePostRequestTests
    {
        [Fact]
        public void TestSyncRatingsRemovePostRequestHasValidURIPath()
        {
            var request = new SyncRatingsRemovePostRequest { SimklSyncRatingsPost = new SimklSyncRatingsPost() };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("sync/ratings/remove", UriKind.Relative));
        }

        [Fact]
        public void TestSyncRatingsRemovePostRequestHasValidOAuthRequirement()
        {
            var request = new SyncRatingsRemovePostRequest { SimklSyncRatingsPost = default! };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncRatingsRemovePostRequestIsPostRequest()
        {
            var request = new SyncRatingsRemovePostRequest { SimklSyncRatingsPost = default! };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestSyncRatingsRemovePostRequestValidateThrowsWithoutPayload()
        {
            var request = new SyncRatingsRemovePostRequest { SimklSyncRatingsPost = default! };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSyncRatingsRemovePostRequestValidateThrowsWithEmptyPayload()
        {
            var request = new SyncRatingsRemovePostRequest { SimklSyncRatingsPost = new SimklSyncRatingsPost() };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklPostValidationException>();
        }
    }
}
