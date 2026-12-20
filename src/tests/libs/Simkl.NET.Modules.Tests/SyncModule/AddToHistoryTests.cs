namespace SimklNET.SyncModule
{
    public sealed class AddToHistoryTests
    {
        private const string AddToHistoryUri = "sync/history";

        private static readonly SimklSyncHistoryPost s_historyPost = new()
        {
            Movies = [new SimklSyncHistoryItem { IDs = new SimklIDs { Simkl = TestConstants.Movies.SimklMovieID } }]
        };

        [Theory]
        [InlineData(null, null, AddToHistoryUri)]
        [InlineData(true, null, $"{AddToHistoryUri}?allow_rewatch=yes")]
        [InlineData(false, null, $"{AddToHistoryUri}?allow_rewatch=no")]
        [InlineData(null, true, $"{AddToHistoryUri}?skip_auto_watching=yes")]
        [InlineData(true, true, $"{AddToHistoryUri}?allow_rewatch=yes&skip_auto_watching=yes")]
        public async Task TestAddToHistory(bool? allowRewatch, bool? skipAutoWatching, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\historyaddresponse.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri);
            ModuleTestUtility.AddMockExpectationResponse(client, requestUri, """{"movies":[{"ids":{"simkl":1015859}}]}""", responseContent);
            SimklResponse<SimklSyncAddedResponse> response = await client.Sync.AddToHistoryAsync(s_historyPost, allowRewatch, skipAutoWatching,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            response.Content.Added.ShouldNotBeNull();
            response.Content.Added.Movies.ShouldBe(1U);
            response.Content.Added.Shows.ShouldBe(1U);
            response.Content.Added.Episodes.ShouldBe(3U);
            response.Content.Added.Statuses.ShouldNotBeNull();
            response.Content.Added.Statuses.Count.ShouldBe(2);
            response.Content.NotFound.ShouldNotBeNull();
            response.Content.NotFound.Movies.ShouldNotBeNull();
            response.Content.NotFound.Movies.Count.ShouldBe(1);
        }

        [Fact]
        public async Task TestAddToHistoryThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(AddToHistoryUri);

            Func<Task<SimklResponse<SimklSyncAddedResponse>>> act = () => client.Sync.AddToHistoryAsync(null!, cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            act = () => client.Sync.AddToHistoryAsync(new SimklSyncHistoryPost(), cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();
        }
    }
}
