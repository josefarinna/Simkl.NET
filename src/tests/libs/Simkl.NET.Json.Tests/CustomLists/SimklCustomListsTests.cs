namespace SimklNET.Json.CustomLists
{
    public sealed class SimklCustomListsTests
    {
        [Fact]
        public void TestSimklCustomListsDefaultConstructor()
        {
            var lists = new SimklCustomLists();

            lists.Pagination.ShouldBeNull();
            lists.Sort.ShouldBeNull();
            lists.Lists.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCustomListsFromJson()
        {
            SimklCustomLists? lists = await TestUtility.DeserializeJsonAsync<SimklCustomLists>("CustomLists\\userlists.json");

            lists.ShouldNotBeNull();
            lists.Pagination.ShouldNotBeNull();
            lists.Pagination.Page.ShouldBe(1U);
            lists.Pagination.Limit.ShouldBe(50U);
            lists.Pagination.TotalItems.ShouldBe(3U);
            lists.Pagination.TotalPages.ShouldBe(1U);
            lists.Sort.ShouldBe(["updated", "desc"]);
            lists.Lists.ShouldNotBeNull();
            lists.Lists.Count.ShouldBe(3);

            SimklCustomList own = lists.Lists[0];
            own.ID.ShouldBe(259709U);
            own.Privacy.ShouldBe(SimklCustomListPrivacy.Unlisted);
            own.DisplayNumber.ShouldBe(true);
            own.Role.ShouldBe(SimklCustomListRole.Owner);
            own.Pinned.ShouldBe(false);
            own.Permissions.ShouldBe([SimklCustomListAccessRight.Full]);
            own.TopItems.ShouldNotBeNull();
            own.TopItems.ShouldBeEmpty();
            own.Items.ShouldBeNull();

            SimklCustomList other = lists.Lists[1];
            other.ID.ShouldBe(5937U);
            other.MediaType.ShouldBe(SimklCustomListMediaType.Anime);
            other.Privacy.ShouldBe(SimklCustomListPrivacy.Public);
            other.Role.ShouldBe(SimklCustomListRole.Owner);
            other.Pinned.ShouldBeNull();
            other.Permissions.ShouldBeNull();
            other.Counts.ShouldNotBeNull();
            other.Counts.Items.ShouldBe(106U);
            other.Counts.Likes.ShouldBe(12U);
            other.TopItems.ShouldNotBeNull();
            other.TopItems.Count.ShouldBe(5);
            other.TopItems[0].ID.ShouldBe(2275520U);
            other.TopItems[0].Type.ShouldBe(SimklMediaType.Anime);
            other.TopItems[0].Poster.ShouldBe("19/190260153f072176dc");
            other.Sort.ShouldBe(["rating", "desc"]);

            lists.Lists[2].Type.ShouldBe(SimklCustomListType.Favorite);
        }
    }
}
