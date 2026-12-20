namespace SimklNET.SyncModule
{
    public sealed class AddRatingsTests
    {
        private const string AddRatingsUri = "sync/ratings";

        [Fact]
        public async Task TestAddRatings()
        {
            var post = new SimklSyncRatingsPost
            {
                Movies = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = 752138 }, Rating = 7 }],
                Shows = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = 2090 }, Rating = 9 }]
            };

            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\ratingsaddresponse.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(AddRatingsUri);
            ModuleTestUtility.AddMockExpectationResponse(client, AddRatingsUri, """{"movies":[{"ids":{"simkl":752138},"rating":7}],"shows":[{"ids":{"simkl":2090},"rating":9}]}""", responseContent);
            SimklResponse<SimklSyncAddedResponse> response = await client.Sync.AddRatingsAsync(post, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            response.Content.Added.ShouldNotBeNull();
            response.Content.Added.Movies.ShouldBe(1U);
            response.Content.Added.Shows.ShouldBe(2U);
            response.Content.Added.Statuses.ShouldNotBeNull();
            response.Content.Added.Statuses.Count.ShouldBe(2);
            response.Content.NotFound.ShouldNotBeNull();
            response.Content.NotFound.Shows.ShouldNotBeNull();
            response.Content.NotFound.Shows.Count.ShouldBe(1);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        [InlineData(11)]
        public async Task TestAddRatingsThrowsArgumentExceptionWithInvalidRating(int? rating)
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(AddRatingsUri);

            var post = new SimklSyncRatingsPost
            {
                Anime = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = TestConstants.Anime.SimklAnimeID }, Rating = rating }]
            };

            Func<Task<SimklResponse<SimklSyncAddedResponse>>> act = () => client.Sync.AddRatingsAsync(post, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();
        }

        [Fact]
        public async Task TestAddRatingsThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(AddRatingsUri);

            Func<Task<SimklResponse<SimklSyncAddedResponse>>> act = () => client.Sync.AddRatingsAsync(null!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();

            act = () => client.Sync.AddRatingsAsync(new SimklSyncRatingsPost(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();

            var postWithNullItem = new SimklSyncRatingsPost
            {
                Movies = [new SimklSyncRatingItem { IDs = new SimklIDs { Simkl = TestConstants.Anime.SimklAnimeID }, Rating = 8 }, null!]
            };

            act = () => client.Sync.AddRatingsAsync(postWithNullItem, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklPostValidationException>();
        }
    }
}
