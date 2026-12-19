namespace SimklNET.SyncModule
{
    public sealed class GetWatchedTests
    {
        private const string GetWatchedUri = "sync/watched";

        private static readonly List<SimklSyncWatchedLookupItem> s_lookupItems =
        [
            new() { IDs = new SimklIDs { Simkl = 53536 } },
            new() { IDs = new SimklIDs { Simkl = 99999992 } },
            new() { Title = "Inception", Year = 2010 },
            new() { IDs = new SimklIDs { Simkl = 2090 }, Type = SimklItemType.Show, Season = 1, Episode = 1 }
        ];

        [Theory]
        [InlineData(null, GetWatchedUri)]
        [InlineData(SimklWatchedExtendedInfo.Counters, $"{GetWatchedUri}?extended=counters")]
        [InlineData(SimklWatchedExtendedInfo.Episodes | SimklWatchedExtendedInfo.Specials, $"{GetWatchedUri}?extended=episodes,specials")]
        public async Task TestGetWatched(SimklWatchedExtendedInfo? extendedInfo, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\watched.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri);
            ModuleTestUtility.AddMockExpectationResponse(client, requestUri, """[{"ids":{"simkl":53536}},{"ids":{"simkl":99999992}},{"title":"Inception","year":2010},{"ids":{"simkl":2090},"type":"show","season":1,"episode":1}]""", responseContent);
            SimklListResponse<SimklSyncWatchedItem> response = await client.Sync.GetWatchedAsync(s_lookupItems, extendedInfo, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(4);

            response[0].Result.ShouldBe(SimklWatchedResult.NotWatched);
            response[1].Result.ShouldBe(SimklWatchedResult.NotFound);
            response[2].Result.ShouldBe(SimklWatchedResult.NotWatched);
            response[2].SimklID.ShouldBe(472214U);
            response[3].Result.ShouldBe(SimklWatchedResult.Watched);
            response[3].List.ShouldBe(SimklWatchlistStatus.Completed);
            response[3].Seasons.ShouldNotBeNull();
        }

        [Fact]
        public async Task TestGetWatchedThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetWatchedUri);

            Func<Task<SimklListResponse<SimklSyncWatchedItem>>> act = () => client.Sync.GetWatchedAsync(null!, cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.Sync.GetWatchedAsync([], cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();
        }
    }
}
