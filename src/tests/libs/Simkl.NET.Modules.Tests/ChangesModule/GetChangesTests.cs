namespace SimklNET.ChangesModule
{
    public sealed class GetChangesTests
    {
        [Theory]
        [InlineData(null, null, "changes")]
        [InlineData("2026-12-15T00:00:00Z", null, "changes?date_from=2026-12-15T00:00:00.000Z")]
        [InlineData(null, SimklChangesType.Movies | SimklChangesType.Shows, "changes?type=movies,shows")]
        [InlineData("2026-12-15T00:00:00Z", SimklChangesType.Movies | SimklChangesType.Shows | SimklChangesType.Anime,
            "changes?date_from=2026-12-15T00:00:00.000Z&type=movies,shows,anime")]
        public async Task TestGetChanges(string? dateFrom, SimklChangesType? types, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Changes\\changes.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklResponse<SimklChanges> response = await client.Changes.GetChangesAsync(
                dateFrom is not null ? TestUtility.ParseUTCDateTime(dateFrom) : null, types, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Movies.ShouldBe([56145U, 1029384U, 53078U]);
            response.Content.Shows.ShouldBe([17465U, 92834U]);
            response.Content.Anime.ShouldBe([39687U]);
        }

        [Fact]
        public async Task TestGetChangesWithoutChanges()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Changes\\empty.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("changes?date_from=2030-01-01T00:00:00.000Z", responseContent);

            SimklResponse<SimklChanges> response = await client.Changes.GetChangesAsync(TestUtility.ParseUTCDateTime("2030-01-01T00:00:00Z"),
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Movies.ShouldBeNull();
            response.Content.Shows.ShouldBeNull();
            response.Content.Anime.ShouldBeNull();
        }
    }
}
