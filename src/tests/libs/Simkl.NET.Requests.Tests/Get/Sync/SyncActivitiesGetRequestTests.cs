#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Sync
{
    public sealed class SyncActivitiesGetRequestTests
    {
        [Fact]
        public void TestSyncActivitiesGetRequestHasValidURIPath()
        {
            var request = new SyncActivitiesGetRequest();

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("sync/activities", UriKind.Relative));
        }

        [Fact]
        public void TestSyncActivitiesGetRequestHasValidOAuthRequirement()
        {
            var request = new SyncActivitiesGetRequest();
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncActivitiesGetRequestIsGetRequest()
        {
            var request = new SyncActivitiesGetRequest();
            request.Method.ShouldBe(HttpMethod.Get);
        }

        [Fact]
        public void TestSyncActivitiesGetRequestHasCorrectRequestObjectType()
        {
            var request = new SyncActivitiesGetRequest();
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
        }
    }
}
