#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.TV
{
    public sealed class TVGetRequestsTests
    {
        [Fact]
        public void TestTVShowGetRequestHasValidURIPath() => AssertUri(new TVShowGetRequest { ShowID = 17465 }, "tv/17465");

        [Fact]
        public void TestTVEpisodesGetRequestHasValidURIPath() => AssertUri(new TVEpisodesGetRequest { ShowID = 17465 }, "tv/episodes/17465");

        [Theory]
        [InlineData(null, null, "tv/airing")]
        [InlineData("16-05-2026", null, "tv/airing?date=16-05-2026")]
        [InlineData(null, SimklAiringSortOrder.Unspecified, "tv/airing")]
        [InlineData(null, SimklAiringSortOrder.Popularity, "tv/airing?sort=popularity")]
        [InlineData("16-05-2026", SimklAiringSortOrder.Rank, "tv/airing?date=16-05-2026&sort=rank")]
        public void TestTVAiringGetRequestHasValidURIPath(string? date, SimklAiringSortOrder? sort, string expectedURIPath)
            => AssertUri(new TVAiringGetRequest { Date = date, Sort = sort }, expectedURIPath);

        [Theory]
        [InlineData(SimklPremieresFilter.New, null, null, null, "tv/premieres/new")]
        [InlineData(SimklPremieresFilter.Soon, null, null, null, "tv/premieres/soon")]
        [InlineData(SimklPremieresFilter.New, SimklPremieresTVType.Documentary, null, null, "tv/premieres/new?type=documentaries")]
        [InlineData(SimklPremieresFilter.New, null, 2U, null, "tv/premieres/new?page=2")]
        [InlineData(SimklPremieresFilter.New, null, null, 10U, "tv/premieres/new?limit=10")]
        [InlineData(SimklPremieresFilter.Soon, SimklPremieresTVType.Series, 2U, 10U, "tv/premieres/soon?type=series&page=2&limit=10")]
        public void TestTVPremieresGetRequestHasValidURIPath(SimklPremieresFilter filter, SimklPremieresTVType? type, uint? page, uint? limit,
            string expectedURIPath)
            => AssertUri(new TVPremieresGetRequest { Filter = filter, Type = type, Page = page, Limit = limit }, expectedURIPath);

        [Theory]
        [InlineData(SimklBestFilter.All, null, "tv/best/all")]
        [InlineData(SimklBestFilter.Year, null, "tv/best/year")]
        [InlineData(SimklBestFilter.Voted, SimklBestTVType.Animation, "tv/best/voted?type=animation")]
        public void TestTVBestGetRequestHasValidURIPath(SimklBestFilter filter, SimklBestTVType? type, string expectedURIPath)
            => AssertUri(new TVBestGetRequest { Filter = filter, Type = type }, expectedURIPath);

        [Theory]
        [InlineData(null, null, "tv/genres/drama/mini-series/us/hbo/2010s/release-date")]
        [InlineData(2U, null, "tv/genres/drama/mini-series/us/hbo/2010s/release-date?page=2")]
        [InlineData(null, 10U, "tv/genres/drama/mini-series/us/hbo/2010s/release-date?limit=10")]
        [InlineData(2U, 10U, "tv/genres/drama/mini-series/us/hbo/2010s/release-date?page=2&limit=10")]
        public void TestTVGenresGetRequestHasValidURIPath(uint? page, uint? limit, string expectedURIPath)
        {
            TVGenresGetRequest request = CreateGenresRequest();
            request.Page = page;
            request.Limit = limit;

            AssertUri(request, expectedURIPath);
        }

        [Fact]
        public void TestTVGenresGetRequestEscapesPathValues()
        {
            TVGenresGetRequest request = CreateGenresRequest(genre: "drama/../../sync/history?x=1#", country: "u%s", network: "a&b\\c", year: "2010,2020");

            request.BuildUri();

            // Commas stay, so that Simkl reads comma-separated lists.
            request.RequestUri.ShouldNotBeNull().OriginalString
                .ShouldBe("tv/genres/drama%2F..%2F..%2Fsync%2Fhistory%3Fx%3D1%23/mini-series/u%25s/a%26b%5Cc/2010,2020/release-date");
        }
        [Fact]
        public void TestTVGetRequestsAreGetRequestsWithOAuthRequirement()
        {
            (RequestBase Request, SimklOAuthRequirement OAuthRequirement)[] requests =
            [
                (new TVShowGetRequest { ShowID = 1 }, SimklOAuthRequirement.NotRequired),
                (new TVEpisodesGetRequest { ShowID = 1 }, SimklOAuthRequirement.NotRequired),
                (new TVAiringGetRequest(), SimklOAuthRequirement.Required),
                (new TVPremieresGetRequest { Filter = SimklPremieresFilter.New }, SimklOAuthRequirement.Required),
                (new TVBestGetRequest { Filter = SimklBestFilter.All }, SimklOAuthRequirement.Required),
                (CreateGenresRequest(), SimklOAuthRequirement.Required)
            ];

            foreach ((RequestBase request, SimklOAuthRequirement oauthRequirement) in requests)
            {
                request.Method.ShouldBe(HttpMethod.Get);
                request.OAuthRequirement.ShouldBe(oauthRequirement);
                Should.NotThrow(request.Validate);
            }
        }

        [Fact]
        public void TestTVGetRequestsThrowRequestValidationException()
        {
            Should.Throw<SimklRequestValidationException>(() => new TVShowGetRequest { ShowID = 0 }.Validate());
            Should.Throw<SimklRequestValidationException>(() => new TVEpisodesGetRequest { ShowID = 0 }.Validate());
            Should.Throw<SimklRequestValidationException>(() => new TVPremieresGetRequest { Filter = SimklPremieresFilter.Unspecified }.Validate());
            Should.Throw<SimklRequestValidationException>(() => new TVBestGetRequest { Filter = SimklBestFilter.Unspecified }.Validate());

            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(genre: "").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(genre: "science fiction").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(genre: "science\tfiction").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(genre: "drama\r\n").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(genre: "..").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(network: ".").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(type: SimklGenresTVType.Unspecified).Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(country: " ").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(network: "").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(year: "").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(sort: SimklGenresSortOrder.Unspecified).Validate());
        }

        private static TVGenresGetRequest CreateGenresRequest(string genre = "drama", SimklGenresTVType type = SimklGenresTVType.MiniSeries,
            string country = "us", string network = "hbo", string year = "2010s", SimklGenresSortOrder sort = SimklGenresSortOrder.ReleaseDate)
            => new()
            {
                Genre = genre,
                Type = type,
                Country = country,
                Network = network,
                Year = year,
                Sort = sort
            };

        private static void AssertUri(RequestBase request, string expectedURIPath)
        {
            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }
    }
}
