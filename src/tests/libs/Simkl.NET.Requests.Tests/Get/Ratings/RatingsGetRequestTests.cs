#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Ratings
{
    public sealed class RatingsGetRequestTests
    {
        [Theory]
        [InlineData(SimklRatingsType.All, "all", null, "ratings/all?user_watchlist=all")]
        [InlineData(SimklRatingsType.Movies, "completed", null, "ratings/movies?user_watchlist=completed")]
        [InlineData(SimklRatingsType.TV, "watching,completed", null, "ratings/tv?user_watchlist=watching%2Ccompleted")]
        [InlineData(SimklRatingsType.Anime, "all", SimklRatingsFields.External, "ratings/anime?user_watchlist=all&fields=ext")]
        [InlineData(SimklRatingsType.All, "plantowatch", SimklRatingsFields.Simkl | SimklRatingsFields.Rank | SimklRatingsFields.Link,
            "ratings/all?user_watchlist=plantowatch&fields=simkl,rank,link")]
        public void TestRatingsGetRequestHasValidURIPath(SimklRatingsType type, string userWatchlist, SimklRatingsFields? fields, string expectedURIPath)
        {
            var request = new RatingsGetRequest { Type = type, UserWatchlist = userWatchlist, Fields = fields };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestRatingsGetRequestIsGetRequestWithOAuth()
        {
            var request = new RatingsGetRequest { Type = SimklRatingsType.All, UserWatchlist = "all" };

            request.Method.ShouldBe(HttpMethod.Get);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
            request.RequestObjectType.ShouldBe(SimklRequestObjectType.None);
        }

        [Fact]
        public void TestRatingsGetRequestValidateThrows()
        {
            Should.Throw<SimklRequestValidationException>(new RatingsGetRequest { Type = SimklRatingsType.Unspecified, UserWatchlist = "all" }.Validate);
            Should.Throw<SimklRequestValidationException>(new RatingsGetRequest { Type = SimklRatingsType.All, UserWatchlist = " " }.Validate);
        }
    }
}
