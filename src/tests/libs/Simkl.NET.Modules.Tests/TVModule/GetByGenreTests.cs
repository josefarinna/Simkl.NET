namespace SimklNET.TVModule
{
    public sealed class GetByGenreTests
    {
        [Theory]
        [InlineData(null, SimklGenresTVType.All, null, null, null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "tv/genres/all/all/all/all/all/popular-this-month")]
        [InlineData("drama", SimklGenresTVType.All, null, null, null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "tv/genres/drama/all/all/all/all/popular-this-month")]
        [InlineData(null, SimklGenresTVType.MiniSeries, null, null, null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "tv/genres/all/mini-series/all/all/all/popular-this-month")]
        [InlineData(null, SimklGenresTVType.All, "kr", null, null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "tv/genres/all/all/kr/all/all/popular-this-month")]
        [InlineData(null, SimklGenresTVType.All, null, "hbo", null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "tv/genres/all/all/all/hbo/all/popular-this-month")]
        [InlineData(null, SimklGenresTVType.All, null, null, "2010s", SimklGenresSortOrder.PopularThisMonth, null, null,
            "tv/genres/all/all/all/all/2010s/popular-this-month")]
        [InlineData(null, SimklGenresTVType.All, null, null, null, SimklGenresSortOrder.Rank, null, null,
            "tv/genres/all/all/all/all/all/rank")]
        [InlineData(null, SimklGenresTVType.All, null, null, null, SimklGenresSortOrder.PopularThisMonth, 2U, null,
            "tv/genres/all/all/all/all/all/popular-this-month?page=2")]
        [InlineData(null, SimklGenresTVType.All, null, null, null, SimklGenresSortOrder.PopularThisMonth, null, 10U,
            "tv/genres/all/all/all/all/all/popular-this-month?limit=10")]
        [InlineData("drama", SimklGenresTVType.Series, "us", "hbo", "2011", SimklGenresSortOrder.ReleaseDate, 2U, 10U,
            "tv/genres/drama/series/us/hbo/2011/release-date?page=2&limit=10")]
        public async Task TestGetByGenre(string? genre, SimklGenresTVType type, string? country, string? network, string? year,
            SimklGenresSortOrder sort, uint? page, uint? limit, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\genres.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent, page ?? 1, 3, limit ?? 60, 150);

            var parameters = new SimklTVGenresParameters
            {
                Genre = genre,
                Type = type,
                Country = country,
                Network = network,
                Year = year,
                Sort = sort
            };

            SimklPagedResponse<SimklBrowseItem> response = await client.TV.GetByGenreAsync(parameters, page, limit,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(1);
            response.Page.ShouldBe(page ?? 1);
            response.PageCount.ShouldBe(3U);
            response[0].Title.ShouldBe("Game of Thrones");
        }

        [Fact]
        public async Task TestGetByGenreWithoutParametersGetNextPage()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\genres.json");
            const string Uri = "tv/genres/all/all/all/all/all/popular-this-month";

            SimklClient client = ModuleTestUtility.GetOAuthClient(Uri, responseContent, 1, 2, 60, 61);

            SimklPagedResponse<SimklBrowseItem> response = await client.TV.GetByGenreAsync(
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
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\null.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("tv/genres/all/all/all/all/1801/popular-this-month", responseContent);

            SimklPagedResponse<SimklBrowseItem> response = await client.TV.GetByGenreAsync(new SimklTVGenresParameters { Year = "1801" },
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(0);
            response.HasNextPage.ShouldBeFalse();
        }

        [Fact]
        public async Task TestGetByGenreThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("tv/genres/all/all/all/all/all/popular-this-month");

            SimklTVGenresParameters[] invalidParameters =
            [
                new() { Genre = "" },
                new() { Genre = "science fiction" },
                new() { Type = SimklGenresTVType.Unspecified },
                new() { Country = " " },
                new() { Network = "" },
                new() { Year = "" },
                new() { Sort = SimklGenresSortOrder.Unspecified }
            ];

            foreach (SimklTVGenresParameters parameters in invalidParameters)
            {
                await Should.ThrowAsync<SimklRequestValidationException>(()
                    => client.TV.GetByGenreAsync(parameters, cancellationToken: TestContext.Current.CancellationToken));
            }
        }
    }
}
