namespace SimklNET.TrendingModule
{
    public sealed class GetDVDReleasesTests
    {
        [Theory]
        [InlineData(null, "discover/dvd/releases_100.json")]
        [InlineData(SimklTrendingSize.Top500, "discover/dvd/releases_500.json")]
        public async Task TestGetDVDReleases(SimklTrendingSize? size, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Trending\\movies.json");

            SimklClient client = ModuleTestUtility.GetDataClient(requestUri, responseContent);

            SimklListResponse<SimklCatalogItem> response = size.HasValue
                ? await client.Trending.GetDVDReleasesAsync(size.Value, TestContext.Current.CancellationToken)
                : await client.Trending.GetDVDReleasesAsync(cancellationToken: TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);
            response[0].Title.ShouldBe("Queen at Sea");
            response[0].DVDDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-11T00:00:00Z"));
        }

        [Fact]
        public async Task TestGetDVDReleasesThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetDataClient("discover/dvd/releases_100.json", "[]");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Trending.GetDVDReleasesAsync(SimklTrendingSize.Unspecified, TestContext.Current.CancellationToken));
        }
    }
}
