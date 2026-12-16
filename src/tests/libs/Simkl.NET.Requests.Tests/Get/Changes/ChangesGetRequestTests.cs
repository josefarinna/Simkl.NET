#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Changes
{
    public sealed class ChangesGetRequestTests
    {
        private const string URIPath = "changes";

        [Theory]
        [InlineData(null, null, URIPath)]
        [InlineData("2026-12-15T10:30:00Z", null, $"{URIPath}?date_from=2026-12-15T10:30:00.000Z")]
        [InlineData(null, SimklChangesType.None, URIPath)]
        [InlineData(null, SimklChangesType.Movies, $"{URIPath}?type=movies")]
        [InlineData(null, SimklChangesType.Shows | SimklChangesType.Anime, $"{URIPath}?type=shows,anime")]
        [InlineData("2026-12-15T10:30:00Z", SimklChangesType.Movies | SimklChangesType.Shows | SimklChangesType.Anime,
            $"{URIPath}?date_from=2026-12-15T10:30:00.000Z&type=movies,shows,anime")]
        public void TestChangesGetRequestHasValidURIPath(string? dateFrom, SimklChangesType? type, string expectedURIPath)
        {
            var request = new ChangesGetRequest
            {
                DateFrom = dateFrom is not null ? TestUtility.ParseUTCDateTime(dateFrom) : null,
                Type = type
            };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestChangesGetRequestIsGetRequestWithOAuth()
        {
            var request = new ChangesGetRequest();

            request.Method.ShouldBe(HttpMethod.Get);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
            Should.NotThrow(request.Validate);
        }
    }
}
