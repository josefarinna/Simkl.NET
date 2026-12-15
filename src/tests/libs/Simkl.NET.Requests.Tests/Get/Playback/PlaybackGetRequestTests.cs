#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Playback
{
    public sealed class PlaybackGetRequestTests
    {
        private const string URIPath = "sync/playback";

        [Theory]
        [InlineData(null, null, null, null, null, URIPath)]
        [InlineData(SimklPlaybackItemType.Movie, null, null, null, null, $"{URIPath}/movies")]
        [InlineData(SimklPlaybackItemType.Episode, null, null, null, null, $"{URIPath}/episodes")]
        [InlineData(null, 5, null, null, null, $"{URIPath}?limit=5")]
        [InlineData(null, null, false, null, null, $"{URIPath}?hide_watched=false")]
        [InlineData(null, null, null, "2026-10-01T00:00:00Z", null, $"{URIPath}?date_from=2026-10-01T00:00:00.000Z")]
        [InlineData(null, null, null, null, "2026-10-31T00:00:00Z", $"{URIPath}?date_to=2026-10-31T00:00:00.000Z")]
        [InlineData(SimklPlaybackItemType.Episode, 5, true, "2026-10-01T00:00:00Z", "2026-10-31T00:00:00Z",
                    $"{URIPath}/episodes?limit=5&hide_watched=true&date_from=2026-10-01T00:00:00.000Z&date_to=2026-10-31T00:00:00.000Z")]
        public void TestPlaybackGetRequestHasValidURIPath(SimklPlaybackItemType? type, int? limit, bool? hideWatched, string? dateFrom, string? dateTo,
            string expectedURIPath)
        {
            var request = new PlaybackGetRequest
            {
                Type = type,
                Limit = (uint?)limit,
                HideWatched = hideWatched,
                DateFrom = dateFrom != null ? TestUtility.ParseUTCDateTime(dateFrom) : null,
                DateTo = dateTo != null ? TestUtility.ParseUTCDateTime(dateTo) : null
            };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestPlaybackGetRequestHasValidOAuthRequirement()
        {
            var request = new PlaybackGetRequest();
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestPlaybackGetRequestIsGetRequest()
        {
            var request = new PlaybackGetRequest();
            request.Method.ShouldBe(HttpMethod.Get);
        }
    }
}
