#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Anime
{
    public sealed class AnimeGetRequestsTests
    {
        [Fact]
        public void TestAnimeDetailsGetRequestHasValidURIPath() => AssertUri(new AnimeDetailsGetRequest { AnimeID = 17465 }, "anime/17465");

        [Fact]
        public void TestAnimeEpisodesGetRequestHasValidURIPath() => AssertUri(new AnimeEpisodesGetRequest { AnimeID = 17465 }, "anime/episodes/17465");

        [Theory]
        [InlineData(null, null, "anime/airing")]
        [InlineData("16-05-2026", null, "anime/airing?date=16-05-2026")]
        [InlineData(null, SimklAiringSortOrder.Unspecified, "anime/airing")]
        [InlineData(null, SimklAiringSortOrder.Popularity, "anime/airing?sort=popularity")]
        [InlineData("16-05-2026", SimklAiringSortOrder.Rank, "anime/airing?date=16-05-2026&sort=rank")]
        public void TestAnimeAiringGetRequestHasValidURIPath(string? date, SimklAiringSortOrder? sort, string expectedURIPath)
            => AssertUri(new AnimeAiringGetRequest { Date = date, Sort = sort }, expectedURIPath);

        [Theory]
        [InlineData(SimklPremieresFilter.New, null, null, null, "anime/premieres/new")]
        [InlineData(SimklPremieresFilter.Soon, null, null, null, "anime/premieres/soon")]
        [InlineData(SimklPremieresFilter.New, SimklPremieresAnimeType.Movies, null, null, "anime/premieres/new?type=movies")]
        [InlineData(SimklPremieresFilter.New, null, 2U, null, "anime/premieres/new?page=2")]
        [InlineData(SimklPremieresFilter.New, null, null, 10U, "anime/premieres/new?limit=10")]
        [InlineData(SimklPremieresFilter.Soon, SimklPremieresAnimeType.TV, 2U, 10U, "anime/premieres/soon?type=series&page=2&limit=10")]
        public void TestAnimePremieresGetRequestHasValidURIPath(SimklPremieresFilter filter, SimklPremieresAnimeType? type, uint? page, uint? limit,
            string expectedURIPath)
            => AssertUri(new AnimePremieresGetRequest { Filter = filter, Type = type, Page = page, Limit = limit }, expectedURIPath);

        [Theory]
        [InlineData(SimklBestFilter.All, null, "anime/best/all")]
        [InlineData(SimklBestFilter.Year, null, "anime/best/year")]
        [InlineData(SimklBestFilter.Voted, SimklBestAnimeType.Music, "anime/best/voted?type=music")]
        public void TestAnimeBestGetRequestHasValidURIPath(SimklBestFilter filter, SimklBestAnimeType? type, string expectedURIPath)
            => AssertUri(new AnimeBestGetRequest { Filter = filter, Type = type }, expectedURIPath);

        [Theory]
        [InlineData(null, null, "anime/genres/drama/movies/nhk/2010s/release-date")]
        [InlineData(2U, null, "anime/genres/drama/movies/nhk/2010s/release-date?page=2")]
        [InlineData(null, 10U, "anime/genres/drama/movies/nhk/2010s/release-date?limit=10")]
        [InlineData(2U, 10U, "anime/genres/drama/movies/nhk/2010s/release-date?page=2&limit=10")]
        public void TestAnimeGenresGetRequestHasValidURIPath(uint? page, uint? limit, string expectedURIPath)
        {
            AnimeGenresGetRequest request = CreateGenresRequest();
            request.Page = page;
            request.Limit = limit;

            AssertUri(request, expectedURIPath);
        }

        [Fact]
        public void TestAnimeGetRequestsAreGetRequestsWithOAuthRequirement()
        {
            (RequestBase Request, SimklOAuthRequirement OAuthRequirement)[] requests =
            [
                (new AnimeDetailsGetRequest { AnimeID = 1 }, SimklOAuthRequirement.NotRequired),
                (new AnimeEpisodesGetRequest { AnimeID = 1 }, SimklOAuthRequirement.NotRequired),
                (new AnimeAiringGetRequest(), SimklOAuthRequirement.Required),
                (new AnimePremieresGetRequest { Filter = SimklPremieresFilter.New }, SimklOAuthRequirement.Required),
                (new AnimeBestGetRequest { Filter = SimklBestFilter.All }, SimklOAuthRequirement.Required),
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
        public void TestAnimeGetRequestsThrowRequestValidationException()
        {
            Should.Throw<SimklRequestValidationException>(() => new AnimeDetailsGetRequest { AnimeID = 0 }.Validate());
            Should.Throw<SimklRequestValidationException>(() => new AnimeEpisodesGetRequest { AnimeID = 0 }.Validate());
            Should.Throw<SimklRequestValidationException>(() => new AnimePremieresGetRequest { Filter = SimklPremieresFilter.Unspecified }.Validate());
            Should.Throw<SimklRequestValidationException>(() => new AnimeBestGetRequest { Filter = SimklBestFilter.Unspecified }.Validate());

            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(genre: "").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(genre: "science fiction").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(type: SimklGenresAnimeType.Unspecified).Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(network: "").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(year: "").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(sort: SimklGenresSortOrder.Unspecified).Validate());
        }

        private static AnimeGenresGetRequest CreateGenresRequest(string genre = "drama", SimklGenresAnimeType type = SimklGenresAnimeType.Movies,
            string network = "nhk", string year = "2010s", SimklGenresSortOrder sort = SimklGenresSortOrder.ReleaseDate)
            => new()
            {
                Genre = genre,
                Type = type,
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
