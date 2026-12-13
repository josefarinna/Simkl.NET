#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Sync
{
    public sealed class SyncPlaybackGetRequestTests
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
        public void TestSyncPlaybackGetRequestHasValidURIPath(SimklPlaybackItemType? type, int? limit, bool? hideWatched, string? dateFrom, string? dateTo,
            string expectedURIPath)
        {
            var request = new SyncPlaybackGetRequest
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
        public void TestSyncPlaybackGetRequestHasValidOAuthRequirement()
        {
            var request = new SyncPlaybackGetRequest();
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncPlaybackGetRequestIsGetRequest()
        {
            var request = new SyncPlaybackGetRequest();
            request.Method.ShouldBe(HttpMethod.Get);
        }
    }
}
