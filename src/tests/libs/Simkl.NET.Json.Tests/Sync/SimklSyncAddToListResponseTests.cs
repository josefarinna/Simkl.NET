namespace SimklNET.Json.Sync
{
    public sealed class SimklSyncAddToListResponseTests
    {
        [Fact]
        public void TestSimklSyncAddToListResponseDefaultConstructor()
        {
            var response = new SimklSyncAddToListResponse();

            response.Added.ShouldBeNull();
            response.NotFound.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncAddToListResponseFromJson()
        {
            SimklSyncAddToListResponse? response = await TestUtility.DeserializeJsonAsync<SimklSyncAddToListResponse>("Sync\\addtolistresponse.json");

            response.ShouldNotBeNull();
            response.Added.ShouldNotBeNull();
            response.Added.Anime.ShouldBeNull();

            response.Added.Movies.ShouldNotBeNull();
            response.Added.Movies.Count.ShouldBe(1);
            response.Added.Movies[0].Title.ShouldBeNull();
            response.Added.Movies[0].Year.ShouldBeNull();
            response.Added.Movies[0].To.ShouldBe(SimklWatchlistStatus.PlanToWatch);
            response.Added.Movies[0].IDs.ShouldNotBeNull();
            response.Added.Movies[0].IDs!.Simkl.ShouldBe(752138U);
            response.Added.Movies[0].Type.ShouldBe(SimklItemType.Movie);
            response.Added.Movies[0].AnimeType.ShouldBeNull();

            response.Added.Shows.ShouldNotBeNull();
            response.Added.Shows.Count.ShouldBe(2);
            response.Added.Shows[0].Title.ShouldBe("The Walking Dead");
            response.Added.Shows[0].Year.ShouldBe(2010);
            response.Added.Shows[0].To.ShouldBe(SimklWatchlistStatus.Watching);
            response.Added.Shows[0].IDs!.Simkl.ShouldBe(1203662U);
            response.Added.Shows[0].Type.ShouldBe(SimklItemType.Show);
            response.Added.Shows[0].AnimeType.ShouldBeNull();
            response.Added.Shows[1].To.ShouldBe(SimklWatchlistStatus.Completed);
            response.Added.Shows[1].IDs!.Simkl.ShouldBe(37089U);
            response.Added.Shows[1].Type.ShouldBe(SimklItemType.Show);
            response.Added.Shows[1].AnimeType.ShouldBe(SimklAnimeType.TV);

            response.NotFound.ShouldNotBeNull();
            response.NotFound.Movies.ShouldNotBeNull();
            response.NotFound.Movies.Count.ShouldBe(1);
            response.NotFound.Movies[0].Title.ShouldBe("ZZZ-Definitely-Not-A-Real-Movie-Title-XYZ");
            response.NotFound.Movies[0].Year.ShouldBe(9999);
            response.NotFound.Shows.ShouldNotBeNull();
            response.NotFound.Shows.ShouldBeEmpty();
            response.NotFound.Episodes.ShouldBeNull();
        }
    }
}
