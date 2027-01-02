namespace SimklNET.Json.Sync
{
    public sealed class SimklSyncWatchedItemTests
    {
        [Fact]
        public void TestSimklSyncWatchedItemDefaultConstructor()
        {
            var item = new SimklSyncWatchedItem();

            item.Title.ShouldBeNull();
            item.Year.ShouldBeNull();
            item.IDs.ShouldBeNull();
            item.Type.ShouldBeNull();
            item.Season.ShouldBeNull();
            item.Episode.ShouldBeNull();
            item.Result.ShouldBeNull();
            item.SimklID.ShouldBeNull();
            item.List.ShouldBeNull();
            item.LastWatchedAt.ShouldBeNull();
            item.EpisodesTotal.ShouldBeNull();
            item.EpisodesAired.ShouldBeNull();
            item.EpisodesToBeAired.ShouldBeNull();
            item.EpisodesWatched.ShouldBeNull();
            item.Seasons.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncWatchedItemsFromJson()
        {
            IReadOnlyList<SimklSyncWatchedItem>? items = await TestUtility.DeserializeJsonListAsync<SimklSyncWatchedItem>("Sync/watched.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(4);

            // Matched, but not in the library
            items[0].IDs.ShouldNotBeNull();
            items[0].IDs!.Simkl.ShouldBe(53536U);
            items[0].Result.ShouldBe(SimklWatchedResult.NotWatched);
            items[0].SimklID.ShouldBe(53536U);
            items[0].List.ShouldBeNull();
            items[0].LastWatchedAt.ShouldBeNull();

            // Not matched
            items[1].IDs!.Simkl.ShouldBe(99999992U);
            items[1].Result.ShouldBe(SimklWatchedResult.NotFound);
            items[1].SimklID.ShouldBeNull();

            // Title and year fallback
            items[2].Title.ShouldBe("Inception");
            items[2].Year.ShouldBe(2010);
            items[2].IDs.ShouldBeNull();
            items[2].Result.ShouldBe(SimklWatchedResult.NotWatched);
            items[2].SimklID.ShouldBe(472214U);
            items[2].List.ShouldBe(SimklWatchlistStatus.PlanToWatch);

            // Episode lookup with episodes
            SimklSyncWatchedItem show = items[3];

            show.IDs!.Simkl.ShouldBe(2090U);
            show.Season.ShouldBe(1U);
            show.Episode.ShouldBe(1U);
            show.Result.ShouldBe(SimklWatchedResult.Watched);
            show.SimklID.ShouldBe(2090U);
            show.List.ShouldBe(SimklWatchlistStatus.Completed);
            show.LastWatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-15T00:35:15Z"));
            show.EpisodesTotal.ShouldBe(177U);
            show.EpisodesAired.ShouldBe(176U);
            show.EpisodesToBeAired.ShouldBe(1U);
            show.EpisodesWatched.ShouldBe(175U);

            show.Seasons.ShouldNotBeNull();
            show.Seasons.Count.ShouldBe(1);
            show.Seasons[0].Number.ShouldBe(1U);
            show.Seasons[0].EpisodesTotal.ShouldBe(6U);
            show.Seasons[0].EpisodesAired.ShouldBe(5U);
            show.Seasons[0].EpisodesToBeAired.ShouldBe(1U);
            show.Seasons[0].EpisodesWatched.ShouldBe(4U);
            show.Seasons[0].Episodes.ShouldNotBeNull();
            show.Seasons[0].Episodes!.Count.ShouldBe(2);
            show.Seasons[0].Episodes![0].Number.ShouldBe(1U);
            show.Seasons[0].Episodes![0].Watched.ShouldBe(true);
            show.Seasons[0].Episodes![0].Aired.ShouldBe(true);
            show.Seasons[0].Episodes![0].LastWatchedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T20:00:00Z"));
            show.Seasons[0].Episodes![1].Number.ShouldBe(6U);
            show.Seasons[0].Episodes![1].Watched.ShouldBe(false);
            show.Seasons[0].Episodes![1].Aired.ShouldBe(false);
            show.Seasons[0].Episodes![1].LastWatchedAt.ShouldBeNull();
        }

        [Theory]
        [InlineData("true", SimklWatchedResult.Watched)]
        [InlineData("false", SimklWatchedResult.NotWatched)]
        [InlineData("\"not_found\"", SimklWatchedResult.NotFound)]
        [InlineData("\"other\"", SimklWatchedResult.Unspecified)]
        [InlineData("null", null)]
        public void TestSimklSyncWatchedItemResultFromJson(string jsonValue, SimklWatchedResult? expectedResult)
        {
            SimklSyncWatchedItem? item = TestUtility.DeserializeObject<SimklSyncWatchedItem>($$"""{"result":{{jsonValue}}}""");

            item.ShouldNotBeNull();
            item.Result.ShouldBe(expectedResult);
        }

        [Theory]
        [InlineData("1")]
        [InlineData("{}")]
        public void TestSimklSyncWatchedItemResultThrowsJsonException(string jsonValue)
            => Should.Throw<System.Text.Json.JsonException>(() => TestUtility.DeserializeObject<SimklSyncWatchedItem>($$"""{"result":{{jsonValue}}}"""));

        [Theory]
        [InlineData(SimklWatchedResult.Watched, """{"result":true}""")]
        [InlineData(SimklWatchedResult.NotWatched, """{"result":false}""")]
        [InlineData(SimklWatchedResult.NotFound, """{"result":"not_found"}""")]
        [InlineData(SimklWatchedResult.Unspecified, """{"result":null}""")]
        public void TestSimklSyncWatchedItemResultToJson(SimklWatchedResult result, string expectedJson)
            => TestUtility.SerializeObject(new SimklSyncWatchedItem { Result = result }).ShouldBe(expectedJson);
    }
}
