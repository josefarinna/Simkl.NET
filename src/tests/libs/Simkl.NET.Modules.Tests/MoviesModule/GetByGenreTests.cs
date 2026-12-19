namespace SimklNET.MoviesModule
{
    public sealed class GetByGenreTests
    {
        [Theory]
        [InlineData(null, null, null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "movies/genres/all/movies/all/all/popular-this-month")]
        [InlineData("action", null, null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "movies/genres/action/movies/all/all/popular-this-month")]
        [InlineData(null, "gb", null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "movies/genres/all/movies/gb/all/popular-this-month")]
        [InlineData(null, null, "2000s", SimklGenresSortOrder.PopularThisMonth, null, null,
            "movies/genres/all/movies/all/2000s/popular-this-month")]
        [InlineData(null, null, null, SimklGenresSortOrder.Rank, null, null,
            "movies/genres/all/movies/all/all/rank")]
        [InlineData(null, null, null, SimklGenresSortOrder.PopularThisMonth, 2U, null,
            "movies/genres/all/movies/all/all/popular-this-month?page=2")]
        [InlineData(null, null, null, SimklGenresSortOrder.PopularThisMonth, null, 10U,
            "movies/genres/all/movies/all/all/popular-this-month?limit=10")]
        [InlineData("action", "gb", "2019", SimklGenresSortOrder.ReleaseDate, 2U, 10U,
            "movies/genres/action/movies/gb/2019/release-date?page=2&limit=10")]
        public async Task TestGetByGenre(string? genre, string? country, string? year, SimklGenresSortOrder sort, uint? page, uint? limit,
            string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Movies\\genres.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent, page ?? 1, 3, limit ?? 60, 150);

            var parameters = new SimklMovieGenresParameters
            {
                Genre = genre,
                Country = country,
                Year = year,
                Sort = sort
            };

            SimklPagedResponse<SimklBrowseItem> response = await client.Movies.GetByGenreAsync(parameters, page, limit,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);
            response.Page.ShouldBe(page ?? 1);
            response.PageCount.ShouldBe(3U);
            response[0].Title.ShouldBe("The Hunger Games");
        }

        [Fact]
        public async Task TestGetByGenreWithoutParametersGetNextPage()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Movies\\genres.json");
            const string Uri = "movies/genres/all/movies/all/all/popular-this-month";

            SimklClient client = ModuleTestUtility.GetOAuthClient(Uri, responseContent, 1, 2, 60, 61);

            SimklPagedResponse<SimklBrowseItem> response = await client.Movies.GetByGenreAsync(
                cancellationToken: TestContext.Current.CancellationToken);

            response.HasNextPage.ShouldBeTrue();

            ModuleTestUtility.SetOAuthClient(client, $"{Uri}?page=2&limit=60", responseContent, 2, 2, 60, 61);

            SimklPagedResponse<SimklBrowseItem> nextResponse = await response.GetNextPageAsync(TestContext.Current.CancellationToken);

            nextResponse.IsSuccess.ShouldBeTrue();
            nextResponse.Page.ShouldBe(2U);
            nextResponse.HasNextPage.ShouldBeFalse();
        }

        [Fact]
        public async Task TestGetByGenreWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Movies\\null.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("movies/genres/unknown/movies/all/all/popular-this-month", responseContent);

            SimklPagedResponse<SimklBrowseItem> response = await client.Movies.GetByGenreAsync(new SimklMovieGenresParameters { Genre = "unknown" },
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(0);
            response.HasNextPage.ShouldBeFalse();
        }

        [Fact]
        public async Task TestGetByGenreThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("movies/genres/all/movies/all/all/popular-this-month");

            SimklMovieGenresParameters[] invalidParameters =
            [
                new() { Genre = "" },
                new() { Genre = "science fiction" },
                new() { Country = "" },
                new() { Year = "" },
                new() { Sort = SimklGenresSortOrder.Unspecified }
            ];

            foreach (SimklMovieGenresParameters parameters in invalidParameters)
            {
                await Should.ThrowAsync<SimklRequestValidationException>(()
                    => client.Movies.GetByGenreAsync(parameters, cancellationToken: TestContext.Current.CancellationToken));
            }
        }
    }
}
