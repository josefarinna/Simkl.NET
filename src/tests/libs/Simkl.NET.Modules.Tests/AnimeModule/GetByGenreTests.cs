namespace SimklNET.AnimeModule
{
    public sealed class GetByGenreTests
    {
        [Theory]
        [InlineData(null, SimklGenresAnimeType.All, null, null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "anime/genres/all/all/all/all/popular-this-month")]
        [InlineData("drama", SimklGenresAnimeType.All, null, null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "anime/genres/drama/all/all/all/popular-this-month")]
        [InlineData(null, SimklGenresAnimeType.Movies, null, null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "anime/genres/all/movies/all/all/popular-this-month")]
        [InlineData(null, SimklGenresAnimeType.All, "nhk", null, SimklGenresSortOrder.PopularThisMonth, null, null,
            "anime/genres/all/all/nhk/all/popular-this-month")]
        [InlineData(null, SimklGenresAnimeType.All, null, "2010s", SimklGenresSortOrder.PopularThisMonth, null, null,
            "anime/genres/all/all/all/2010s/popular-this-month")]
        [InlineData(null, SimklGenresAnimeType.All, null, null, SimklGenresSortOrder.Rank, null, null,
            "anime/genres/all/all/all/all/rank")]
        [InlineData(null, SimklGenresAnimeType.All, null, null, SimklGenresSortOrder.PopularThisMonth, 2U, null,
            "anime/genres/all/all/all/all/popular-this-month?page=2")]
        [InlineData(null, SimklGenresAnimeType.All, null, null, SimklGenresSortOrder.PopularThisMonth, null, 10U,
            "anime/genres/all/all/all/all/popular-this-month?limit=10")]
        [InlineData("drama", SimklGenresAnimeType.TV, "nhk", "2011", SimklGenresSortOrder.ReleaseDate, 2U, 10U,
            "anime/genres/drama/series/nhk/2011/release-date?page=2&limit=10")]
        public async Task TestGetByGenre(string? genre, SimklGenresAnimeType type, string? network, string? year,
            SimklGenresSortOrder sort, uint? page, uint? limit, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\genres.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent, page ?? 1, 3, limit ?? 60, 150);

            var parameters = new SimklAnimeGenresParameters
            {
                Genre = genre,
                Type = type,
                Network = network,
                Year = year,
                Sort = sort
            };

            SimklPagedResponse<SimklBrowseItem> response = await client.Anime.GetByGenreAsync(parameters, page, limit,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(1);
            response.Page.ShouldBe(page ?? 1);
            response.PageCount.ShouldBe(3U);
            response[0].Title.ShouldBe("Shingeki no Kyojin");
        }

        [Fact]
        public async Task TestGetByGenreWithoutParametersGetNextPage()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\genres.json");
            const string Uri = "anime/genres/all/all/all/all/popular-this-month";

            SimklClient client = ModuleTestUtility.GetOAuthClient(Uri, responseContent, 1, 2, 60, 61);

            SimklPagedResponse<SimklBrowseItem> response = await client.Anime.GetByGenreAsync(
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
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\null.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("anime/genres/all/all/all/1801/popular-this-month", responseContent);

            SimklPagedResponse<SimklBrowseItem> response = await client.Anime.GetByGenreAsync(new SimklAnimeGenresParameters { Year = "1801" },
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(0);
            response.HasNextPage.ShouldBeFalse();
        }

        [Fact]
        public async Task TestGetByGenreThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("anime/genres/all/all/all/all/popular-this-month");

            SimklAnimeGenresParameters[] invalidParameters =
            [
                new() { Genre = "" },
                new() { Genre = "science fiction" },
                new() { Type = SimklGenresAnimeType.Unspecified },
                new() { Network = "" },
                new() { Year = "" },
                new() { Sort = SimklGenresSortOrder.Unspecified }
            ];

            foreach (SimklAnimeGenresParameters parameters in invalidParameters)
            {
                await Should.ThrowAsync<SimklRequestValidationException>(()
                    => client.Anime.GetByGenreAsync(parameters, cancellationToken: TestContext.Current.CancellationToken));
            }
        }
    }
}
