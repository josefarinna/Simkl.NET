namespace SimklNET.TVModule
{
    public sealed class GetShowTests
    {
        private const uint ShowID = 17465;
        private const string GetShowUri = "tv/17465";

        [Fact]
        public async Task TestGetShowWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\show.json");

            SimklClient client = ModuleTestUtility.GetClient(GetShowUri, responseContent);

            SimklResponse<SimklShowDetails> response = await client.TV.GetShowAsync(ShowID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Title.ShouldBe("Game of Thrones");
            response.Content.IDs.ShouldNotBeNull();
            response.Content.IDs.Simkl.ShouldBe(ShowID);
            response.Content.Trailers.ShouldNotBeNull();
            response.Content.Trailers.Count.ShouldBe(7);
        }

        [Fact]
        public async Task TestGetShowWithIDWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\empty_array.json");

            SimklClient client = ModuleTestUtility.GetClient(GetShowUri, responseContent);

            SimklResponse<SimklShowDetails> response = await client.TV.GetShowAsync(ShowID, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeFalse();
            response.Content.ShouldBeNull();
        }

        [Fact]
        public async Task TestGetShowWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetShowUri);

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.TV.GetShowAsync(0, TestContext.Current.CancellationToken));
        }
    }
}
