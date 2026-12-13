#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Sync
{
    public sealed class SyncAddToListPostRequestTests
    {
        [Fact]
        public void TestSyncAddToListPostRequestHasValidURIPath()
        {
            var request = new SyncAddToListPostRequest { SimklSyncAddToListPost = new SimklSyncAddToListPost() };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("sync/add-to-list", UriKind.Relative));
        }

        [Fact]
        public void TestSyncAddToListPostRequestHasValidOAuthRequirement()
        {
            var request = new SyncAddToListPostRequest { SimklSyncAddToListPost = default! };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncAddToListPostRequestIsPostRequest()
        {
            var request = new SyncAddToListPostRequest { SimklSyncAddToListPost = default! };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestSyncAddToListPostRequestValidateThrowsWithoutPayload()
        {
            var request = new SyncAddToListPostRequest { SimklSyncAddToListPost = default! };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }

        [Fact]
        public void TestSyncAddToListPostRequestValidateThrowsWithEmptyPayload()
        {
            var request = new SyncAddToListPostRequest { SimklSyncAddToListPost = new SimklSyncAddToListPost() };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklPostValidationException>();
        }
    }
}
