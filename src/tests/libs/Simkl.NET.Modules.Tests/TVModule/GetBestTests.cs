namespace SimklNET.TVModule
{
    public sealed class GetBestTests
    {
        [Theory]
        [InlineData(SimklBestFilter.All, null, "tv/best/all")]
        [InlineData(SimklBestFilter.Voted, null, "tv/best/voted")]
        [InlineData(SimklBestFilter.All, SimklBestTVType.Series, "tv/best/all?type=series")]
        [InlineData(SimklBestFilter.Watched, SimklBestTVType.Entertainment, "tv/best/watched?type=entertainment")]
        public async Task TestGetBest(SimklBestFilter filter, SimklBestTVType? type, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\best.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklListResponse<SimklBrowseItem> response = await client.TV.GetBestAsync(filter, type, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);
            response[0].Votes.ShouldBe(2615298U);
            response[1].Watched.ShouldBe(6412U);
        }

        [Fact]
        public async Task TestGetBestWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\null.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("tv/best/all?type=documentary", responseContent);

            SimklListResponse<SimklBrowseItem> response = await client.TV.GetBestAsync(type: SimklBestTVType.Documentary,
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(0);
        }

        [Fact]
        public async Task TestGetBestThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("tv/best/all");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.TV.GetBestAsync(SimklBestFilter.Unspecified, cancellationToken: TestContext.Current.CancellationToken));
        }
    }
}
