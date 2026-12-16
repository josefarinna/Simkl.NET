namespace SimklNET.Json.CustomLists
{
    public sealed class SimklCustomListItemsResponseTests
    {
        [Fact]
        public void TestSimklCustomListItemsResponseDefaultConstructor()
        {
            var response = new SimklCustomListItemsResponse();

            response.Added.ShouldBeNull();
            response.Updated.ShouldBeNull();
            response.Existing.ShouldBeNull();
            response.Deleted.ShouldBeNull();
            response.NotFound.ShouldBeNull();
            response.WrongType.ShouldBeNull();
            response.List.ShouldBeNull();
            response.Lists.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCustomListItemsAddedFromJson()
        {
            SimklCustomListItemsResponse? response = await TestUtility.DeserializeJsonAsync<SimklCustomListItemsResponse>("CustomLists\\items_added.json");

            response.ShouldNotBeNull();
            response.Added.ShouldBe(3U);
            response.Updated.ShouldBe(0U);
            response.Existing.ShouldBe(0U);
            response.Deleted.ShouldBeNull();
            response.NotFound.ShouldNotBeNull();
            response.NotFound.Count.ShouldBe(1);
            response.NotFound[0].IDs.ShouldNotBeNull();
            response.NotFound[0].IDs!.MAL.ShouldBe("999999999");
            response.WrongType.ShouldNotBeNull();
            response.WrongType.Count.ShouldBe(1);
            response.WrongType[0].IDs.ShouldNotBeNull();
            response.WrongType[0].IDs!.Simkl.ShouldBe(9197U);
            response.WrongType[0].Type.ShouldBe(SimklMediaType.TV);
            response.List.ShouldNotBeNull();
            response.List.ID.ShouldBe(259709U);
            response.List.Counts.ShouldNotBeNull();
            response.List.Counts.Items.ShouldBe(3U);
            response.List.UpdatedAt.ShouldBe(new DateTime(2026, 12, 15, 23, 26, 41, DateTimeKind.Utc));
            response.Lists.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCustomListItemsRemovedFromJson()
        {
            SimklCustomListItemsResponse? response = await TestUtility.DeserializeJsonAsync<SimklCustomListItemsResponse>("CustomLists\\items_removed.json");

            response.ShouldNotBeNull();
            response.Added.ShouldBeNull();
            response.Deleted.ShouldBe(1U);
            response.NotFound.ShouldNotBeNull();
            response.NotFound.Count.ShouldBe(2);
            response.NotFound[0].IDs!.Simkl.ShouldBe(1U);
            response.WrongType.ShouldBeNull();
            response.List.ShouldNotBeNull();
            response.List.Counts!.Items.ShouldBe(2U);
        }

        [Fact]
        public async Task TestSimklFavoritesAddedFromJson()
        {
            SimklCustomListItemsResponse? response = await TestUtility.DeserializeJsonAsync<SimklCustomListItemsResponse>("CustomLists\\favorites_added.json");

            response.ShouldNotBeNull();
            response.Added.ShouldBe(1U);
            response.NotFound.ShouldNotBeNull();
            response.NotFound[0].IDs!.Simkl.ShouldBe(99999999U);
            response.List.ShouldBeNull();
            response.Lists.ShouldNotBeNull();
            response.Lists.Movies.ShouldNotBeNull();
            response.Lists.Movies.ID.ShouldBe(259717U);
            response.Lists.Movies.Counts!.Items.ShouldBe(1U);
            response.Lists.TV.ShouldBeNull();
            response.Lists.Anime.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklFavoritesRemovedFromJson()
        {
            SimklCustomListItemsResponse? response = await TestUtility.DeserializeJsonAsync<SimklCustomListItemsResponse>("CustomLists\\favorites_removed.json");

            response.ShouldNotBeNull();
            response.Deleted.ShouldBe(1U);
            response.NotFound.ShouldNotBeNull();
            response.NotFound.ShouldBeEmpty();
            response.Lists.ShouldNotBeNull();
            response.Lists.Movies.ShouldNotBeNull();
            response.Lists.Movies.Counts!.Items.ShouldBe(0U);
        }
    }
}
