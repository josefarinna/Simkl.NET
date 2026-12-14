namespace SimklNET.TrendingModule
{
    public sealed class GetGenresTests
    {
        [Theory]
        [InlineData(SimklMediaType.TV, "discover/trending/tv/genre/index.json")]
        public async Task TestGetGenres(SimklMediaType type, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Trending\\genres.json");

            SimklClient client = ModuleTestUtility.GetDataClient(requestUri, responseContent);

            SimklListResponse<SimklTrendingGenre> response = await client.Trending.GetGenresAsync(type, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(3);
            response[0].Name.ShouldBe("Action");
            response[0].Slug.ShouldBe("action");
            response[0].Count.ShouldBe(500U);
        }

        [Fact]
        public async Task TestGetGenresThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetDataClient("discover/trending/tv/genre/index.json", "[]");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Trending.GetGenresAsync(SimklMediaType.Unspecified, TestContext.Current.CancellationToken));
        }
    }
}
