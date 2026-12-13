namespace SimklNET.SyncModule
{
    public sealed class GetRatingsTests
    {
        private const string GetRatingsUri = "sync/ratings";

        [Theory]
        [InlineData(null, null, null, GetRatingsUri)]
        [InlineData(SimklItemType.Movie, null, null, $"{GetRatingsUri}/movies/1,2,3,4,5,6,7,8,9,10")]
        [InlineData(SimklItemType.Show, new int[] { 10, 8, 9, 8 }, null, $"{GetRatingsUri}/shows/8,9,10")]
        [InlineData(null, null, "2026-05-14T07:12:20Z", $"{GetRatingsUri}?date_from=2026-05-14T07:12:20.000Z")]
        [InlineData(SimklItemType.Anime, new int[] { 10 }, "2026-05-14T07:12:20Z", $"{GetRatingsUri}/anime/10?date_from=2026-05-14T07:12:20.000Z")]
        public async Task TestGetRatings(SimklItemType? type, int[]? ratings, string? dateFrom, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\ratings.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklResponse<SimklSyncAllItems> response = await client.Sync.GetRatingsAsync(type, ratings,
                dateFrom != null ? TestUtility.ParseUTCDateTime(dateFrom) : null, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            SimklSyncAllItems ratedItems = response.Content;

            ratedItems.Shows.ShouldNotBeNull();
            ratedItems.Shows.Count.ShouldBe(1);
            ratedItems.Shows[0].UserRating.ShouldBe(5);
            ratedItems.Anime.ShouldNotBeNull();
            ratedItems.Anime.Count.ShouldBe(1);
            ratedItems.Anime[0].UserRating.ShouldBe(10);
            ratedItems.Movies.ShouldNotBeNull();
            ratedItems.Movies.Count.ShouldBe(1);
            ratedItems.Movies[0].UserRating.ShouldBe(6);
        }

        [Fact]
        public async Task TestGetRatingsThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetRatingsUri);

            Func<Task<SimklResponse<SimklSyncAllItems>>> act = () => client.Sync.GetRatingsAsync(null, [10],
                cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Sync.GetRatingsAsync(SimklItemType.Movie, [0], cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentOutOfRangeException>();

            act = () => client.Sync.GetRatingsAsync(SimklItemType.Movie, [11], cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentOutOfRangeException>();
        }
    }
}
