#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Sync
{
    public sealed class SyncRatingsGetRequestTests
    {
        private const string URIPath = "sync/ratings";

        [Theory]
        [InlineData(null, null, null, URIPath)]
        [InlineData(SimklItemType.Movie, null, null, $"{URIPath}/movies")]
        [InlineData(SimklItemType.Show, "8,9,10", null, $"{URIPath}/shows/8,9,10")]
        [InlineData(null, null, "2026-05-14T07:12:20Z", $"{URIPath}?date_from=2026-05-14T07:12:20.000Z")]
        [InlineData(SimklItemType.Anime, "10", "2026-05-14T07:12:20Z", $"{URIPath}/anime/10?date_from=2026-05-14T07:12:20.000Z")]
        public void TestSyncRatingsGetRequestHasValidURIPath(SimklItemType? type, string? ratings, string? dateFrom, string expectedURIPath)
        {
            var request = new SyncRatingsGetRequest
            {
                Type = type,
                Ratings = ratings,
                DateFrom = dateFrom != null ? TestUtility.ParseUTCDateTime(dateFrom) : null
            };

            request.BuildUri();

            // Compared as text: Simkl reads the ratings filter only with literal commas, not escaped ones (%2C).
            request.RequestUri.ShouldNotBeNull().OriginalString.ShouldBe(expectedURIPath);
        }

        [Theory]
        [InlineData(".")]
        [InlineData("..")]
        public void TestSyncRatingsGetRequestThrowsRequestValidationException(string ratings)
            => Should.Throw<SimklRequestValidationException>(() => new SyncRatingsGetRequest { Ratings = ratings }.Validate());

        [Fact]
        public void TestSyncRatingsGetRequestHasValidOAuthRequirement()
        {
            var request = new SyncRatingsGetRequest();
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncRatingsGetRequestIsGetRequest()
        {
            var request = new SyncRatingsGetRequest();
            request.Method.ShouldBe(HttpMethod.Get);
        }
    }
}
