namespace SimklNET.SyncModule
{
    public sealed class EditHistoryMemosTests
    {
        private const string EditHistoryMemosUri = "sync/history/edit-memos";

        [Fact]
        public async Task TestEditHistoryMemos()
        {
            var post = new SimklSyncMemosPost
            {
                Shows = [new SimklSyncMemoItem { IDs = new SimklIDs { IMDB = "tt5687612" }, Memo = new SimklMemo { Text = "Rewatch with subtitles" } }]
            };

            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\historyeditmemosresponse.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(EditHistoryMemosUri);
            ModuleTestUtility.AddMockExpectationResponse(client, EditHistoryMemosUri, """{"shows":[{"ids":{"imdb":"tt5687612"},"memo":{"text":"Rewatch with subtitles"}}]}""", responseContent);
            SimklResponse<SimklSyncEditMemosResponse> response = await client.Sync.EditHistoryMemosAsync(post, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            response.Content.Updated.ShouldNotBeNull();
            response.Content.Updated.Shows.ShouldBe(1U);
            response.Content.NotFound.ShouldNotBeNull();
            response.Content.Errors.ShouldNotBeNull();
            response.Content.Errors.Count.ShouldBe(1);
            response.Content.Errors[0].Error!.Code.ShouldBe(SimklEditMemosErrorCode.MemoNewlineRun);
        }

        [Fact]
        public async Task TestEditHistoryMemosThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(EditHistoryMemosUri);

            Func<Task<SimklResponse<SimklSyncEditMemosResponse>>> act = () => client.Sync.EditHistoryMemosAsync(null!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            act = () => client.Sync.EditHistoryMemosAsync(new SimklSyncMemosPost(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();
        }
    }
}
