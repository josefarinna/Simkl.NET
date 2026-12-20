namespace SimklNET.SyncModule
{
    public sealed class EditHistoryDatesTests
    {
        private const string EditHistoryDatesUri = "sync/history/edit-dates";

        [Fact]
        public async Task TestEditHistoryDates()
        {
            var post = new SimklSyncHistoryPost
            {
                Movies =
                [
                    new SimklSyncHistoryItem
                    {
                        IDs = new SimklIDs { IMDB = "tt0390384" },
                        WatchedAt = TestUtility.ParseUTCDateTime("2024-04-04T10:00:00Z")
                    }
                ]
            };

            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\historyeditdatesresponse.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(EditHistoryDatesUri);
            ModuleTestUtility.AddMockExpectationResponse(client, EditHistoryDatesUri, """{"movies":[{"ids":{"imdb":"tt0390384"},"watched_at":"2024-04-04T10:00:00Z"}]}""", responseContent);
            SimklResponse<SimklSyncEditDatesResponse> response = await client.Sync.EditHistoryDatesAsync(post, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            response.Content.Updated.ShouldNotBeNull();
            response.Content.Updated.Movies.ShouldBe(1U);
            response.Content.NotFound.ShouldNotBeNull();
            response.Content.Errors.ShouldNotBeNull();
            response.Content.Errors.Count.ShouldBe(1);
            response.Content.Errors[0].Error!.Code.ShouldBe(SimklEditDatesErrorCode.TooSoon);
        }

        [Fact]
        public async Task TestEditHistoryDatesThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(EditHistoryDatesUri);

            Func<Task<SimklResponse<SimklSyncEditDatesResponse>>> act = () => client.Sync.EditHistoryDatesAsync(null!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            act = () => client.Sync.EditHistoryDatesAsync(new SimklSyncHistoryPost(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();
        }
    }
}
