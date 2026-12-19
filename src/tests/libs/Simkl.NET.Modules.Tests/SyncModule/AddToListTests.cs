namespace SimklNET.SyncModule
{
    public sealed class AddToListTests
    {
        private const string AddToListUri = "sync/add-to-list";

        [Fact]
        public async Task TestAddToList()
        {
            var post = new SimklSyncAddToListPost
            {
                Movies = [new SimklSyncListItem { To = SimklWatchlistStatus.PlanToWatch, IDs = new SimklIDs { Simkl = 752138 } }]
            };

            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\addtolistresponse.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(AddToListUri);
            ModuleTestUtility.AddMockExpectationResponse(client, AddToListUri, """{"movies":[{"to":"plantowatch","ids":{"simkl":752138}}]}""", responseContent);
            SimklResponse<SimklSyncAddToListResponse> response = await client.Sync.AddToListAsync(post, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            response.Content.Added.ShouldNotBeNull();
            response.Content.Added.Movies.ShouldNotBeNull();
            response.Content.Added.Movies.Count.ShouldBe(1);
            response.Content.Added.Movies[0].To.ShouldBe(SimklWatchlistStatus.PlanToWatch);
            response.Content.Added.Shows.ShouldNotBeNull();
            response.Content.Added.Shows.Count.ShouldBe(2);
            response.Content.NotFound.ShouldNotBeNull();
            response.Content.NotFound.Movies.ShouldNotBeNull();
            response.Content.NotFound.Movies.Count.ShouldBe(1);
        }

        [Fact]
        public async Task TestAddToListThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(AddToListUri);

            Func<Task<SimklResponse<SimklSyncAddToListResponse>>> act = () => client.Sync.AddToListAsync(null!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            act = () => client.Sync.AddToListAsync(new SimklSyncAddToListPost(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();

            act = () => client.Sync.AddToListAsync(new SimklSyncAddToListPost
            {
                To = SimklWatchlistStatus.Unspecified,
                Movies = [new SimklSyncListItem { IDs = new SimklIDs { Simkl = 752138 } }]
            }, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();
        }
    }
}
