namespace SimklNET.AnimeModule
{
    public sealed class GetBestTests
    {
        [Theory]
        [InlineData(SimklBestFilter.All, null, "anime/best/all")]
        [InlineData(SimklBestFilter.Voted, null, "anime/best/voted")]
        [InlineData(SimklBestFilter.All, SimklBestAnimeType.TV, "anime/best/all?type=tv")]
        [InlineData(SimklBestFilter.Watched, SimklBestAnimeType.ONAs, "anime/best/watched?type=onas")]
        public async Task TestGetBest(SimklBestFilter filter, SimklBestAnimeType? type, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\best.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklListResponse<SimklBrowseItem> response = await client.Anime.GetBestAsync(filter, type, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(3);
            response[0].Votes.ShouldBe(3136955U);
            response[1].Watched.ShouldBe(3326U);
        }

        [Fact]
        public async Task TestGetBestWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\null.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("anime/best/all?type=ovas", responseContent);

            SimklListResponse<SimklBrowseItem> response = await client.Anime.GetBestAsync(type: SimklBestAnimeType.OVAs,
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(0);
        }

        [Fact]
        public async Task TestGetBestThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("anime/best/all");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Anime.GetBestAsync(SimklBestFilter.Unspecified, cancellationToken: TestContext.Current.CancellationToken));
        }
    }
}
