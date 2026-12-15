#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.DeleteRequests.Playback
{
    public sealed class PlaybackDeleteRequestTests
    {
        [Fact]
        public void TestPlaybackDeleteRequestHasValidURIPath()
        {
            var request = new PlaybackDeleteRequest { PlaybackID = 7234 };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("sync/playback/7234", UriKind.Relative));
        }

        [Fact]
        public void TestPlaybackDeleteRequestHasValidOAuthRequirement()
        {
            var request = new PlaybackDeleteRequest { PlaybackID = 7234 };
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestPlaybackDeleteRequestIsDeleteRequest()
        {
            var request = new PlaybackDeleteRequest { PlaybackID = 7234 };
            request.Method.ShouldBe(HttpMethod.Delete);
        }

        [Fact]
        public void TestPlaybackDeleteRequestHasCorrectRequestObjectType()
        {
            var request = new PlaybackDeleteRequest { PlaybackID = 7234 };
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.Playback);
            request.ObjectID.ShouldBe("7234");
        }

        [Fact]
        public void TestPlaybackDeleteRequestValidateThrowsWithZeroID()
        {
            var request = new PlaybackDeleteRequest { PlaybackID = 0 };
            Action act = () => request.Validate();
            act.ShouldThrow<SimklRequestValidationException>();
        }
    }
}
