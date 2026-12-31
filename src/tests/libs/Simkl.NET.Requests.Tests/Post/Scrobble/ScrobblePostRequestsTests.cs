#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.PostRequests.Scrobble
{
    public sealed class ScrobblePostRequestsTests
    {
        private static SimklScrobblePost CreatePost() => new() { Progress = 10, Movie = new SimklMovie { IDs = new SimklIDs { Simkl = 472214 } } };

        [Theory]
        [InlineData(null, "scrobble/start")]
        [InlineData(90U, "scrobble/start?min_progress=90")]
        public void TestScrobbleStartPostRequestHasValidURIPath(uint? minProgress, string expectedURIPath)
        {
            var request = new ScrobbleStartPostRequest { SimklScrobblePost = CreatePost(), MinProgress = minProgress };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestScrobblePausePostRequestHasValidURIPath()
        {
            var request = new ScrobblePausePostRequest { SimklScrobblePost = CreatePost() };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("scrobble/pause", UriKind.Relative));
        }

        [Theory]
        [InlineData(null, null, "scrobble/stop")]
        [InlineData("yes", null, "scrobble/stop?allow_rewatch=yes")]
        [InlineData(null, 70U, "scrobble/stop?min_progress=70")]
        [InlineData("no", 70U, "scrobble/stop?allow_rewatch=no&min_progress=70")]
        public void TestScrobbleStopPostRequestHasValidURIPath(string? allowRewatch, uint? minProgress, string expectedURIPath)
        {
            var request = new ScrobbleStopPostRequest { SimklScrobblePost = CreatePost(), AllowRewatch = allowRewatch, MinProgress = minProgress };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Theory]
        [InlineData(null, null, "scrobble/checkin")]
        [InlineData("yes", null, "scrobble/checkin?allow_rewatch=yes")]
        [InlineData(null, 70U, "scrobble/checkin?min_progress=70")]
        [InlineData("yes", 70U, "scrobble/checkin?allow_rewatch=yes&min_progress=70")]
        public void TestScrobbleCheckinPostRequestHasValidURIPath(string? allowRewatch, uint? minProgress, string expectedURIPath)
        {
            var request = new ScrobbleCheckinPostRequest { SimklScrobblePost = CreatePost(), AllowRewatch = allowRewatch, MinProgress = minProgress };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestScrobbleCancelPostRequestHasValidURIPath()
        {
            var request = new ScrobbleCancelPostRequest { SimklScrobblePost = CreatePost() };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("scrobble/cancel", UriKind.Relative));
        }

        [Fact]
        public void TestScrobblePostRequestsArePostRequestsWithOAuth()
        {
            foreach (RequestBase request in CreateRequests(CreatePost()))
            {
                request.Method.ShouldBe(HttpMethod.Post);
                request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
                request.RequestObjectType.ShouldBe(SimklRequestObjectType.Scrobble);
                request.IsDataRequest.ShouldBeFalse();
                request.FollowsRedirects.ShouldBeTrue();
            }
        }

        [Fact]
        public void TestScrobblePostRequestsValidateThrowsWithoutPayload()
        {
            foreach (RequestBase request in CreateRequests(default!))
                Should.Throw<SimklRequestValidationException>(request.Validate);
        }

        [Fact]
        public void TestScrobblePostRequestsValidateThrowsWithInvalidPayload()
        {
            foreach (RequestBase request in CreateRequests(new SimklScrobblePost { Progress = 10 }))
                Should.Throw<SimklPostValidationException>(request.Validate);
        }

        private static RequestBase[] CreateRequests(SimklScrobblePost post) =>
        [
            new ScrobbleStartPostRequest { SimklScrobblePost = post },
            new ScrobblePausePostRequest { SimklScrobblePost = post },
            new ScrobbleStopPostRequest { SimklScrobblePost = post },
            new ScrobbleCheckinPostRequest { SimklScrobblePost = post },
            new ScrobbleCancelPostRequest { SimklScrobblePost = post }
        ];
    }
}
