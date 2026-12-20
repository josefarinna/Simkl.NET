namespace SimklNET.Json.Sync
{
    public sealed class SimklSyncAddedResponseTests
    {
        [Fact]
        public void TestSimklSyncAddedResponseDefaultConstructor()
        {
            var response = new SimklSyncAddedResponse();

            response.Added.ShouldBeNull();
            response.NotFound.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncAddedResponseFromHistoryJson()
        {
            SimklSyncAddedResponse? response = await TestUtility.DeserializeJsonAsync<SimklSyncAddedResponse>("Sync\\historyaddresponse.json");

            response.ShouldNotBeNull();
            response.Added.ShouldNotBeNull();
            response.Added.Movies.ShouldBe(1U);
            response.Added.Shows.ShouldBe(1U);
            response.Added.Episodes.ShouldBe(3U);
            response.Added.Rewatches.ShouldBeNull();
            response.Added.RewatchEpisodes.ShouldBeNull();

            response.Added.Statuses.ShouldNotBeNull();
            response.Added.Statuses.Count.ShouldBe(2);

            SimklSyncStatusItem movieStatus = response.Added.Statuses[0];

            movieStatus.Request.ShouldNotBeNull();
            movieStatus.Request.Value.GetProperty("title").GetString().ShouldBe("Dune: Part Two");
            movieStatus.Request.Value.GetProperty("ids").GetProperty("simkl").GetUInt32().ShouldBe(1015859U);
            movieStatus.Response.ShouldNotBeNull();
            movieStatus.Response.Status.ShouldBe(SimklWatchlistStatus.Completed);
            movieStatus.Response.SimklType.ShouldBe(SimklMediaType.Movie);
            movieStatus.Response.AnimeType.ShouldBeNull();
            movieStatus.Response.RewatchID.ShouldBeNull();
            movieStatus.Response.RewatchStatus.ShouldBeNull();

            SimklSyncStatusItem animeStatus = response.Added.Statuses[1];

            animeStatus.Request.ShouldNotBeNull();
            animeStatus.Request.Value.GetProperty("rewatch_id").GetUInt32().ShouldBe(7484U);
            animeStatus.Response.ShouldNotBeNull();
            animeStatus.Response.Status.ShouldBe(SimklWatchlistStatus.Watching);
            animeStatus.Response.SimklType.ShouldBe(SimklMediaType.Anime);
            animeStatus.Response.AnimeType.ShouldBe(SimklAnimeType.TV);
            animeStatus.Response.RewatchID.ShouldBe(7484U);
            animeStatus.Response.RewatchStatus.ShouldBe(SimklRewatchStatus.Active);

            response.NotFound.ShouldNotBeNull();
            response.NotFound.Movies.ShouldNotBeNull();
            response.NotFound.Movies.Count.ShouldBe(1);
            response.NotFound.Movies[0].Title.ShouldBe("ZZZ-Definitely-Not-A-Real-Movie-Title-XYZ");
            response.NotFound.Movies[0].Year.ShouldBe(9999);
            response.NotFound.Movies[0].Rating.ShouldBeNull();
            response.NotFound.Shows.ShouldNotBeNull();
            response.NotFound.Shows.ShouldBeEmpty();
            response.NotFound.Episodes.ShouldNotBeNull();
            response.NotFound.Episodes.ShouldBeEmpty();
        }

        [Fact]
        public async Task TestSimklSyncAddedResponseFromRatingsJson()
        {
            SimklSyncAddedResponse? response = await TestUtility.DeserializeJsonAsync<SimklSyncAddedResponse>("Sync\\ratingsaddresponse.json");

            response.ShouldNotBeNull();
            response.Added.ShouldNotBeNull();
            response.Added.Movies.ShouldBe(1U);
            response.Added.Shows.ShouldBe(2U);
            response.Added.Episodes.ShouldBeNull();

            response.Added.Statuses.ShouldNotBeNull();
            response.Added.Statuses.Count.ShouldBe(2);
            response.Added.Statuses[0].Request!.Value.GetProperty("rating").GetInt32().ShouldBe(7);
            response.Added.Statuses[0].Response!.Status.ShouldBe(SimklWatchlistStatus.Completed);
            response.Added.Statuses[0].Response!.SimklType.ShouldBeNull();
            response.Added.Statuses[1].Request!.Value.GetProperty("rating").GetInt32().ShouldBe(9);
            response.Added.Statuses[1].Response!.Status.ShouldBe(SimklWatchlistStatus.Watching);

            response.NotFound.ShouldNotBeNull();
            response.NotFound.Movies.ShouldNotBeNull();
            response.NotFound.Movies.ShouldBeEmpty();
            response.NotFound.Shows.ShouldNotBeNull();
            response.NotFound.Shows.Count.ShouldBe(1);
            response.NotFound.Shows[0].IDs.ShouldNotBeNull();
            response.NotFound.Shows[0].IDs!.Simkl.ShouldBe(99999991U);
            response.NotFound.Shows[0].Rating.ShouldBe(8);
        }
    }
}
