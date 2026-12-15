#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Search
{
    public sealed class SearchGetRequestsTests
    {
        [Theory]
        [InlineData(SimklSearchType.All, "naruto", null, null, null, null, "search/all?q=naruto")]
        [InlineData(SimklSearchType.Movie, "the office", null, null, null, null, "search/movie?q=the%20office")]
        [InlineData(SimklSearchType.TV, "dexter", "full", null, null, null, "search/tv?q=dexter&extended=full")]
        [InlineData(SimklSearchType.Anime, "naruto", null, SimklSearchSortOrder.ReleaseDate, null, null, "search/anime?q=naruto&sort=release-date")]
        [InlineData(SimklSearchType.All, "naruto", null, null, 2U, null, "search/all?q=naruto&page=2")]
        [InlineData(SimklSearchType.All, "naruto", null, null, null, 50U, "search/all?q=naruto&limit=50")]
        [InlineData(SimklSearchType.TV, "dexter", "full", SimklSearchSortOrder.LastAirDate, 3U, 20U,
                    "search/tv?q=dexter&extended=full&sort=last-air-date&page=3&limit=20")]
        public void TestSearchTextGetRequestHasValidURIPath(SimklSearchType type, string query, string? extended, SimklSearchSortOrder? sort,
            uint? page, uint? limit, string expectedURIPath)
        {
            var request = new SearchTextGetRequest { Type = type, Query = query, Extended = extended, Sort = sort, Page = page, Limit = limit };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestSearchTextGetRequestValidateThrows()
        {
            Should.Throw<SimklRequestValidationException>(new SearchTextGetRequest { Type = SimklSearchType.All, Query = " " }.Validate);
            Should.Throw<SimklRequestValidationException>(new SearchTextGetRequest { Type = SimklSearchType.Unspecified, Query = "naruto" }.Validate);
        }

        [Fact]
        public void TestSearchIDGetRequestHasValidURIPath()
        {
            new SearchIDGetRequest { IMDBID = "tt1375666" }.ShouldBuildUri("search/id?imdb=tt1375666");
            new SearchIDGetRequest { TMDBID = 1405, Type = SimklSearchIDType.Show }.ShouldBuildUri("search/id?tmdb=1405&type=show");
            new SearchIDGetRequest { Title = "Inception", Year = 2010 }.ShouldBuildUri("search/id?title=Inception&year=2010");

            var request = new SearchIDGetRequest
            {
                SimklID = 1,
                IMDBID = "tt2",
                TMDBID = 3,
                Type = SimklSearchIDType.Movie,
                TVDBID = "4",
                MALID = 5,
                AniDBID = 6,
                AniListID = 7,
                KitsuID = 8,
                LiveChartID = 9,
                AniSearchID = 10,
                AnimePlanetID = "one-piece",
                AnimeNewsNetworkID = 11,
                CrunchyrollID = "GYQ4MW246",
                NetflixID = 12,
                HuluID = 13,
                TraktSlug = "inception-2010",
                LetterboxdID = "inception",
                MyDramaListID = "mdl-1",
                Title = "The Office",
                Year = 2005
            };

            request.ShouldBuildUri("search/id?simkl=1&imdb=tt2&tmdb=3&type=movie&tvdb=4&mal=5&anidb=6&anilist=7&kitsu=8&livechart=9&anisearch=10"
                + "&animeplanet=one-piece&ann=11&crunchyroll=GYQ4MW246&netflix=12&hulu=13&traktslug=inception-2010&letterboxd=inception&mdl=mdl-1"
                + "&title=The%20Office&year=2005");
        }

        [Fact]
        public void TestSearchRandomGetRequestHasValidURIPath()
        {
            new SearchRandomGetRequest { Limit = 1 }.ShouldBuildUri("search/random?limit=1");

            var request = new SearchRandomGetRequest
            {
                Service = SimklRandomService.Crunchyroll,
                Type = "anime",
                Genre = "action,comedy",
                Country = "jp",
                YearFrom = 2000,
                YearTo = 2020,
                RatingFrom = 7,
                RatingTo = 10,
                RankLimit = 500,
                Limit = 5
            };

            request.ShouldBuildUri("search/random?service=crunchy&type=anime&genre=action%2Ccomedy&country=jp&year_from=2000&year_to=2020"
                + "&rating_from=7&rating_to=10&rank_limit=500&limit=5");
        }

        [Fact]
        public void TestSearchGetRequestsAreGetRequestsWithOAuth()
        {
            RequestBase[] requests =
            [
                new SearchTextGetRequest { Type = SimklSearchType.All, Query = "naruto" },
                new SearchIDGetRequest(),
                new SearchRandomGetRequest { Limit = 1 }
            ];

            foreach (RequestBase request in requests)
            {
                request.Method.ShouldBe(HttpMethod.Get);
                request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
                request.IsDataRequest.ShouldBeFalse();
            }
        }
    }

    internal static class SearchRequestTestExtensions
    {
        internal static void ShouldBuildUri(this RequestBase request, string expectedURIPath)
        {
            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }
    }
}
