#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Movies
{
    public sealed class MoviesGetRequestsTests
    {
        [Fact]
        public void TestMovieDetailsGetRequestHasValidURIPath() => AssertUri(new MovieDetailsGetRequest { MovieID = 53536 }, "movies/53536");

        [Theory]
        [InlineData(null, null, "movies/genres/action/movies/gb/2000s/release-date")]
        [InlineData(2U, null, "movies/genres/action/movies/gb/2000s/release-date?page=2")]
        [InlineData(null, 10U, "movies/genres/action/movies/gb/2000s/release-date?limit=10")]
        [InlineData(2U, 10U, "movies/genres/action/movies/gb/2000s/release-date?page=2&limit=10")]
        public void TestMoviesGenresGetRequestHasValidURIPath(uint? page, uint? limit, string expectedURIPath)
        {
            MoviesGenresGetRequest request = CreateGenresRequest();
            request.Page = page;
            request.Limit = limit;

            AssertUri(request, expectedURIPath);
        }

        [Theory]
        [InlineData(SimklGenresSortOrder.PopularThisWeek, "movies/genres/all/movies/all/all/popular-this-week")]
        [InlineData(SimklGenresSortOrder.PopularThisMonth, "movies/genres/all/movies/all/all/popular-this-month")]
        [InlineData(SimklGenresSortOrder.PopularAllTime, "movies/genres/all/movies/all/all/popular-all-time")]
        [InlineData(SimklGenresSortOrder.Rank, "movies/genres/all/movies/all/all/rank")]
        [InlineData(SimklGenresSortOrder.ReleaseDate, "movies/genres/all/movies/all/all/release-date")]
        [InlineData(SimklGenresSortOrder.Voted, "movies/genres/all/movies/all/all/voted")]
        [InlineData(SimklGenresSortOrder.Watched, "movies/genres/all/movies/all/all/watched")]
        public void TestMoviesGenresGetRequestWithSortHasValidURIPath(SimklGenresSortOrder sort, string expectedURIPath)
            => AssertUri(CreateGenresRequest("all", "all", "all", sort), expectedURIPath);

        [Fact]
        public void TestMoviesGetRequestsAreGetRequestsWithOAuthRequirement()
        {
            (RequestBase Request, SimklOAuthRequirement OAuthRequirement)[] requests =
            [
                (new MovieDetailsGetRequest { MovieID = 1 }, SimklOAuthRequirement.NotRequired),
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
        public void TestMoviesGetRequestsThrowRequestValidationException()
        {
            Should.Throw<SimklRequestValidationException>(() => new MovieDetailsGetRequest { MovieID = 0 }.Validate());

            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(genre: "").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(genre: "science fiction").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(country: "").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(year: "").Validate());
            Should.Throw<SimklRequestValidationException>(() => CreateGenresRequest(sort: SimklGenresSortOrder.Unspecified).Validate());
        }

        private static MoviesGenresGetRequest CreateGenresRequest(string genre = "action", string country = "gb", string year = "2000s",
            SimklGenresSortOrder sort = SimklGenresSortOrder.ReleaseDate)
            => new()
            {
                Genre = genre,
                Country = country,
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
