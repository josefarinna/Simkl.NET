namespace SimklNET.TVModule
{
    public sealed class GetEpisodesTests
    {
        private const uint ShowID = 2090;
        private const string GetEpisodesUri = "tv/episodes/2090";

        [Fact]
        public async Task TestGetEpisodesWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\episodes.json");

            SimklClient client = ModuleTestUtility.GetClient(GetEpisodesUri, responseContent);

            SimklListResponse<SimklEpisode> response = await client.TV.GetEpisodesAsync(ShowID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(3);
            response[0].Title.ShouldBe("Days Gone Bye");
            response[1].FinaleType.ShouldBe(SimklFinaleType.SeriesFinale);
            response[2].Type.ShouldBe(SimklEpisodeType.Special);
        }

        [Fact]
        public async Task TestGetEpisodesWithIDWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\empty_array.json");

            SimklClient client = ModuleTestUtility.GetClient(GetEpisodesUri, responseContent);

            SimklListResponse<SimklEpisode> response = await client.TV.GetEpisodesAsync(ShowID, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Count.ShouldBe(0);
        }

        [Fact]
        public async Task TestGetEpisodesWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetEpisodesUri);

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.TV.GetEpisodesAsync(0, TestContext.Current.CancellationToken));
        }
    }
}
