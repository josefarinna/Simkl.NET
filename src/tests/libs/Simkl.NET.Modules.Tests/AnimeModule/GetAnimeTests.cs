namespace SimklNET.AnimeModule
{
    public sealed class GetAnimeTests
    {
        private const uint AnimeID = 39687;
        private const string GetAnimeUri = "anime/39687";

        [Fact]
        public async Task TestGetAnimeWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\anime.json");

            SimklClient client = ModuleTestUtility.GetClient(GetAnimeUri, responseContent);

            SimklResponse<SimklAnimeDetails> response = await client.Anime.GetAnimeAsync(AnimeID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.EnglishTitle.ShouldBe("Attack on Titan");
            response.Content.IDs.ShouldNotBeNull();
            response.Content.IDs.Simkl.ShouldBe(AnimeID);
            response.Content.Trailers.ShouldNotBeNull();
            response.Content.Trailers.Count.ShouldBe(2);
        }

        [Fact]
        public async Task TestGetAnimeWithIDWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\empty_array.json");

            SimklClient client = ModuleTestUtility.GetClient(GetAnimeUri, responseContent);

            SimklResponse<SimklAnimeDetails> response = await client.Anime.GetAnimeAsync(AnimeID, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeFalse();
            response.Content.ShouldBeNull();
        }

        [Fact]
        public async Task TestGetAnimeWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAnimeUri);

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Anime.GetAnimeAsync(0, TestContext.Current.CancellationToken));
        }
    }
}
