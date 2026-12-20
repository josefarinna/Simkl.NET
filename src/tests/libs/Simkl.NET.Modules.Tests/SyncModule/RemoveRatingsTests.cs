namespace SimklNET.SyncModule
{
    public sealed class RemoveRatingsTests
    {
        private const string RemoveRatingsUri = "sync/ratings/remove";

        [Fact]
        public async Task TestRemoveRatings()
        {
            // The rating of the items is ignored when removing ratings.
            var post = new SimklSyncRatingsPost
            {
                Shows = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = 2090 } }]
            };

            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\ratingsremoveresponse.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(RemoveRatingsUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RemoveRatingsUri, """{"shows":[{"ids":{"simkl":2090}}]}""", responseContent);
            SimklResponse<SimklSyncDeletedResponse> response = await client.Sync.RemoveRatingsAsync(post, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            response.Content.Deleted.ShouldNotBeNull();
            response.Content.Deleted.Movies.ShouldBe(0U);
            response.Content.Deleted.Shows.ShouldBe(1U);
            response.Content.NotFound.ShouldNotBeNull();
            response.Content.NotFound.Movies.ShouldNotBeNull();
            response.Content.NotFound.Movies.Count.ShouldBe(1);
        }

        [Fact]
        public async Task TestRemoveRatingsThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RemoveRatingsUri);

            Func<Task<SimklResponse<SimklSyncDeletedResponse>>> act = () => client.Sync.RemoveRatingsAsync(null!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            act = () => client.Sync.RemoveRatingsAsync(new SimklSyncRatingsPost(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();
        }
    }
}
