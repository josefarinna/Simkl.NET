namespace SimklNET.SyncModule
{
    public sealed class RemoveFromHistoryTests
    {
        private const string RemoveFromHistoryUri = "sync/history/remove";

        [Fact]
        public async Task TestRemoveFromHistory()
        {
            var post = new SimklSyncHistoryPost
            {
                Movies = [new SimklSyncHistoryItem { IDs = new SimklIDs { Simkl = TestConstants.Movies.SimklMovieID } }]
            };

            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\historyremoveresponse.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(RemoveFromHistoryUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RemoveFromHistoryUri, """{"movies":[{"ids":{"simkl":1015859}}]}""", responseContent);
            SimklResponse<SimklSyncDeletedResponse> response = await client.Sync.RemoveFromHistoryAsync(post, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            response.Content.Deleted.ShouldNotBeNull();
            response.Content.Deleted.Movies.ShouldBe(1U);
            response.Content.Deleted.Episodes.ShouldBe(1U);
            response.Content.Deleted.Rewatches.ShouldBe(2U);
            response.Content.Deleted.RewatchEpisodes.ShouldBe(3U);
            response.Content.NotFound.ShouldNotBeNull();
            response.Content.NotFound.Episodes.ShouldNotBeNull();
            response.Content.NotFound.Episodes.Count.ShouldBe(1);
        }

        [Fact]
        public async Task TestRemoveFromHistoryThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RemoveFromHistoryUri);

            Func<Task<SimklResponse<SimklSyncDeletedResponse>>> act = () => client.Sync.RemoveFromHistoryAsync(null!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            act = () => client.Sync.RemoveFromHistoryAsync(new SimklSyncHistoryPost(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();
        }
    }
}
