#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.DeleteRequests.Sync
{
    public sealed class SyncPlaybackDeleteRequestTests
    {
        [Fact]
        public void TestSyncPlaybackDeleteRequestHasValidURIPath()
        {
            var request = new SyncPlaybackDeleteRequest { PlaybackID = 7234 };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("sync/playback/7234", UriKind.Relative));
        }

        [Fact]
        public void TestSyncPlaybackDeleteRequestHasValidOAuthRequirement()
        {
            var request = new SyncPlaybackDeleteRequest { PlaybackID = 7234 };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncPlaybackDeleteRequestIsDeleteRequest()
        {
            var request = new SyncPlaybackDeleteRequest { PlaybackID = 7234 };
            request.Method.ShouldBe(HttpMethod.Delete);
        }

        [Fact]
        public void TestSyncPlaybackDeleteRequestHasCorrectRequestObjectType()
        {
            var request = new SyncPlaybackDeleteRequest { PlaybackID = 7234 };
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.Playback);
            request.ObjectID.ShouldBe("7234");
        }

        [Fact]
        public void TestSyncPlaybackDeleteRequestValidateThrowsWithZeroID()
        {
            var request = new SyncPlaybackDeleteRequest { PlaybackID = 0 };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }
    }
}
