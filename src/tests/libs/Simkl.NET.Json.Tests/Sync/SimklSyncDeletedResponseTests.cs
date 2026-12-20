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
            response.Deleted.Movies.ShouldBe(1U);
            response.Deleted.Shows.ShouldBe(0U);
            response.Deleted.Episodes.ShouldBe(1U);
            response.Deleted.Rewatches.ShouldBe(2U);
            response.Deleted.RewatchEpisodes.ShouldBe(3U);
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
            episode.Seasons[0].Number.ShouldBe(1U);
            episode.Seasons[0].Episodes.ShouldNotBeNull();
            episode.Seasons[0].Episodes!.Count.ShouldBe(1);
            episode.Seasons[0].Episodes![0].Number.ShouldBe(99U);
        }

        [Fact]
        public async Task TestSimklSyncDeletedResponseFromRatingsJson()
        {
            SimklSyncDeletedResponse? response = await TestUtility.DeserializeJsonAsync<SimklSyncDeletedResponse>("Sync\\ratingsremoveresponse.json");

            response.ShouldNotBeNull();
            response.Deleted.ShouldNotBeNull();
            response.Deleted.Movies.ShouldBe(0U);
            response.Deleted.Shows.ShouldBe(1U);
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
