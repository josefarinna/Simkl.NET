namespace SimklNET.Json.Sync
{
    public sealed class SimklSyncDeletedResponseTests
    {
        [Fact]
        public void TestSimklSyncDeletedResponseDefaultConstructor()
        {
            var response = new SimklSyncDeletedResponse();

            response.Deleted.ShouldBeNull();
            response.NotFound.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncDeletedResponseFromHistoryJson()
        {
            SimklSyncDeletedResponse? response = await TestUtility.DeserializeJsonAsync<SimklSyncDeletedResponse>("Sync\\historyremoveresponse.json");

            response.ShouldNotBeNull();
            response.Deleted.ShouldNotBeNull();
            response.Deleted.Movies.ShouldBe(1);
            response.Deleted.Shows.ShouldBe(0);
            response.Deleted.Episodes.ShouldBe(1);
            response.Deleted.Rewatches.ShouldBe(2);
            response.Deleted.RewatchEpisodes.ShouldBe(3);
            response.Deleted.Statuses.ShouldBeNull();

            response.NotFound.ShouldNotBeNull();
            response.NotFound.Movies.ShouldNotBeNull();
            response.NotFound.Movies.ShouldBeEmpty();
            response.NotFound.Shows.ShouldNotBeNull();
            response.NotFound.Shows.ShouldBeEmpty();
            response.NotFound.Episodes.ShouldNotBeNull();
            response.NotFound.Episodes.Count.ShouldBe(1);

            SimklSyncHistoryItem episode = response.NotFound.Episodes[0];

            episode.IDs.ShouldNotBeNull();
            episode.IDs.Simkl.ShouldBe(2733977U);
            episode.Seasons.ShouldNotBeNull();
            episode.Seasons.Count.ShouldBe(1);
            episode.Seasons[0].Number.ShouldBe(1);
            episode.Seasons[0].Episodes.ShouldNotBeNull();
            episode.Seasons[0].Episodes!.Count.ShouldBe(1);
            episode.Seasons[0].Episodes![0].Number.ShouldBe(99);
        }

        [Fact]
        public async Task TestSimklSyncDeletedResponseFromRatingsJson()
        {
            SimklSyncDeletedResponse? response = await TestUtility.DeserializeJsonAsync<SimklSyncDeletedResponse>("Sync\\ratingsremoveresponse.json");

            response.ShouldNotBeNull();
            response.Deleted.ShouldNotBeNull();
            response.Deleted.Movies.ShouldBe(0);
            response.Deleted.Shows.ShouldBe(1);
            response.Deleted.Episodes.ShouldBeNull();

            response.NotFound.ShouldNotBeNull();
            response.NotFound.Movies.ShouldNotBeNull();
            response.NotFound.Movies.Count.ShouldBe(1);
            response.NotFound.Movies[0].IDs!.Simkl.ShouldBe(99999991U);
            response.NotFound.Shows.ShouldNotBeNull();
            response.NotFound.Shows.ShouldBeEmpty();
        }
    }
}
