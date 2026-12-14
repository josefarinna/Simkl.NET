#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Redirect
{
    public sealed class RedirectGetRequestsTests
    {
        [Fact]
        public void TestRedirectGetRequestHasValidURIPath()
        {
            var request = new RedirectGetRequest { To = SimklRedirectTarget.Simkl, IMDBID = "tt0944947" };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri("redirect?to=simkl&imdb=tt0944947", UriKind.Relative));
        }

        [Fact]
        public void TestRedirectGetRequestHasValidURIPathWithAllQueries()
        {
            var request = new RedirectGetRequest
            {
                To = SimklRedirectTarget.Twitter,
                SimklID = 17465,
                IMDBID = "http://www.imdb.com/title/tt0944947/",
                TMDBID = 1399,
                TVDBID = "121361",
                MALID = 11757,
                AniDBID = 8692,
                AniListID = 11757,
                KitsuID = 6589,
                LiveChartID = 321,
                AniSearchID = 7311,
                AnimePlanetID = "sword-art-online",
                CrunchyrollID = "sword-art-online",
                NetflixID = 70210890,
                HuluID = 752375,
                Title = "Game of Thrones",
                Year = 2011,
                Type = SimklRedirectItemType.TV,
                Season = 1,
                Episode = 3,
                EpisodeTitle = "Lord Snow"
            };

            request.BuildUri();

            request.RequestUri.ShouldBe(new Uri("redirect?to=twitter&simkl=17465&imdb=http%3A%2F%2Fwww.imdb.com%2Ftitle%2Ftt0944947%2F&tmdb=1399"
                + "&tvdb=121361&mal=11757&anidb=8692&anilist=11757&kitsu=6589&livechart=321&anisearch=7311&animeplanet=sword-art-online"
                + "&crunchyroll=sword-art-online&netflix=70210890&hulu=752375&title=Game%20of%20Thrones&year=2011&type=tv&season=1&episode=3"
                + "&ep_title=Lord%20Snow", UriKind.Relative));
        }

        [Fact]
        public void TestRedirectGetRequestIsGetRequestWithoutOAuthAndRedirects()
        {
            var request = new RedirectGetRequest { To = SimklRedirectTarget.Simkl, SimklID = 17465 };

            request.Method.ShouldBe(HttpMethod.Get);
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.NotRequired);
            request.IsDataRequest.ShouldBeFalse();
            request.FollowsRedirects.ShouldBeFalse();
        }

        [Fact]
        public void TestRedirectGetRequestThrowsRequestValidationException()
            => Should.Throw<SimklRequestValidationException>(() => new RedirectGetRequest { To = SimklRedirectTarget.Unspecified, SimklID = 17465 }.Validate());
    }
}
