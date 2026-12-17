namespace SimklNET.Json.TV
{
    public sealed class SimklBrowseItemTests
    {
        [Fact]
        public void TestSimklBrowseItemDefaultConstructor()
        {
            var item = new SimklBrowseItem();

            item.Title.ShouldBeNull();
            item.Year.ShouldBeNull();
            item.Date.ShouldBeNull();
            item.Url.ShouldBeNull();
            item.Poster.ShouldBeNull();
            item.Fanart.ShouldBeNull();
            item.IDs.ShouldBeNull();
            item.Rank.ShouldBeNull();
            item.Ratings.ShouldBeNull();
            item.Votes.ShouldBeNull();
            item.Watched.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklBrowseItemOfGenreArrayReader()
        {
            IReadOnlyList<SimklBrowseItem>? items = await TestUtility.DeserializeJsonListAsync<SimklBrowseItem>("TV\\genres.json");

            items.ShouldNotBeNull();
            SimklBrowseItem item = items.ShouldHaveSingleItem();
            item.Title.ShouldBe("Game of Thrones");
            item.Year.ShouldBe(2011);
            item.Date.ShouldBe(TestUtility.ParseUTCDateTime("2011-04-17T05:00:00Z"));
            item.Url.ShouldBe("/tv/17465/game-of-thrones");
            item.Poster.ShouldBe("57/5742576cd8f59fcb0");
            item.Fanart.ShouldBe("65/651722dcefb6fc87");
            item.IDs.ShouldNotBeNull();
            item.IDs.SimklID.ShouldBe(17465U);
            item.IDs.Slug.ShouldBe("game-of-thrones");
            item.Rank.ShouldBe(18U);
            item.Ratings.ShouldNotBeNull();
            item.Ratings.Simkl!.Rating.ShouldBe(8.7f);
            item.Ratings.Simkl.Votes.ShouldBe(11832U);
            item.Ratings.IMDB!.Rating.ShouldBe(9.2f);
            item.Ratings.IMDB.Votes.ShouldBe(2614875U);
            item.Votes.ShouldBeNull();
            item.Watched.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklBrowseItemOfBestArrayReader()
        {
            IReadOnlyList<SimklBrowseItem>? items = await TestUtility.DeserializeJsonListAsync<SimklBrowseItem>("TV\\best.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(2);
            items[0].Title.ShouldBe("Breaking Bad");
            items[0].Votes.ShouldBe(2615298U);
            items[0].Watched.ShouldBeNull();
            items[0].Date.ShouldBeNull();
            items[0].Rank.ShouldBeNull();
            items[1].Title.ShouldBe("The Boys");
            items[1].Votes.ShouldBeNull();
            items[1].Watched.ShouldBe(6412U);
        }

        [Fact]
        public async Task TestSimklBrowseItemOfUpcomingPremieresArrayReader()
        {
            IReadOnlyList<SimklBrowseItem>? items = await TestUtility.DeserializeJsonListAsync<SimklBrowseItem>("TV\\premieres_soon.json");

            items.ShouldNotBeNull();
            SimklBrowseItem item = items.ShouldHaveSingleItem();
            item.Title.ShouldBe("Maximum Pleasure Guaranteed");
            item.Date.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-20T05:00:00Z"));
            item.Rank.ShouldBeNull();
            item.Ratings.ShouldBeNull();
        }

        [Fact]
        public void TestSimklBrowseItemToJson()
        {
            var item = new SimklBrowseItem { Title = "The Boys", Year = 2019, Watched = 6412 };

            TestUtility.SerializeObject(item).ShouldContain("\"title\":\"The Boys\",\"year\":2019");
            TestUtility.SerializeObject(item).ShouldContain("\"watched\":6412");
        }
    }
}
