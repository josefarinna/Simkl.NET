namespace SimklNET.TrendingModule
{
    public sealed class GetTrendingItemsTests
    {
        [Theory]
        [InlineData(SimklMediaType.Movie, SimklTrendingPeriod.Today, null, "discover/trending/movies/today_100.json")]
        [InlineData(SimklMediaType.Movie, SimklTrendingPeriod.Month, SimklTrendingSize.Top500, "discover/trending/movies/month_500.json")]
        public async Task TestGetTrendingItems(SimklMediaType type, SimklTrendingPeriod period, SimklTrendingSize? size, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Trending\\movies.json");

            SimklClient client = ModuleTestUtility.GetDataClient(requestUri, responseContent);

            SimklListResponse<SimklCatalogItem> response = size.HasValue
                ? await client.Trending.GetTrendingItemsAsync(type, period, size.Value, TestContext.Current.CancellationToken)
                : await client.Trending.GetTrendingItemsAsync(type, period, cancellationToken: TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);
            response[0].Title.ShouldBe("Queen at Sea");
            response[0].IDs!.SimklID.ShouldBe(1990043U);
            response[1].Title.ShouldBe("Bad Day");
        }

        [Fact]
        public async Task TestGetTrendingItemsThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetDataClient("discover/trending/movies/today_100.json", "[]");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Trending.GetTrendingItemsAsync(SimklMediaType.Unspecified, SimklTrendingPeriod.Today, cancellationToken: TestContext.Current.CancellationToken));

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Trending.GetTrendingItemsAsync(SimklMediaType.Movie, SimklTrendingPeriod.Unspecified, cancellationToken: TestContext.Current.CancellationToken));

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Trending.GetTrendingItemsAsync(SimklMediaType.Movie, SimklTrendingPeriod.Today, SimklTrendingSize.Unspecified, TestContext.Current.CancellationToken));
        }
    }
}
