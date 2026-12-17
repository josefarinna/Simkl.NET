namespace SimklNET.AnimeModule
{
    public sealed class GetEpisodesTests
    {
        private const uint AnimeID = 39687;
        private const string GetEpisodesUri = "anime/episodes/39687";

        [Fact]
        public async Task TestGetEpisodesWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\episodes.json");

            SimklClient client = ModuleTestUtility.GetClient(GetEpisodesUri, responseContent);

            SimklListResponse<SimklEpisode> response = await client.Anime.GetEpisodesAsync(AnimeID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(3);
            response[0].Title.ShouldBe("To You, 2000 Years in the Future: The Fall of Zhiganshina (1)");
            response[1].TVDB.ShouldNotBeNull();
            response[2].Type.ShouldBe(SimklEpisodeType.Special);
        }

        [Fact]
        public async Task TestGetEpisodesWithIDWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\empty_array.json");

            SimklClient client = ModuleTestUtility.GetClient(GetEpisodesUri, responseContent);

            SimklListResponse<SimklEpisode> response = await client.Anime.GetEpisodesAsync(AnimeID, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Count.ShouldBe(0);
        }

        [Fact]
        public async Task TestGetEpisodesWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetEpisodesUri);

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Anime.GetEpisodesAsync(0, TestContext.Current.CancellationToken));
        }
    }
}
