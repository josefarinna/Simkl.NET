namespace SimklNET.TrendingModule
{
    public sealed class GetTrendingTests
    {
        [Theory]
        [InlineData(SimklTrendingPeriod.Today, null, "discover/trending/today_100.json")]
        [InlineData(SimklTrendingPeriod.Week, SimklTrendingSize.Top500, "discover/trending/week_500.json")]
        public async Task TestGetTrending(SimklTrendingPeriod period, SimklTrendingSize? size, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Trending\\trending.json");

            SimklClient client = ModuleTestUtility.GetDataClient(requestUri, responseContent);

            SimklResponse<SimklTrending> response = size.HasValue
                ? await client.Trending.GetTrendingAsync(period, size.Value, TestContext.Current.CancellationToken)
                : await client.Trending.GetTrendingAsync(period, cancellationToken: TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Movies.ShouldNotBeNull();
            response.Content.Movies.Count.ShouldBe(1);
            response.Content.Movies[0].Title.ShouldBe("Bad Day");
            response.Content.Shows.ShouldNotBeNull();
            response.Content.Shows.Count.ShouldBe(1);
            response.Content.Shows[0].Title.ShouldBe("Dexter: Resurrection");
            response.Content.Anime.ShouldNotBeNull();
            response.Content.Anime.Count.ShouldBe(1);
            response.Content.Anime[0].Title.ShouldBe("Overgeared");
        }

        [Fact]
        public async Task TestGetTrendingThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetDataClient("discover/trending/today_100.json", "{}");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Trending.GetTrendingAsync(SimklTrendingPeriod.Unspecified, cancellationToken: TestContext.Current.CancellationToken));

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Trending.GetTrendingAsync(SimklTrendingPeriod.Today, SimklTrendingSize.Unspecified, TestContext.Current.CancellationToken));
        }
    }
}
