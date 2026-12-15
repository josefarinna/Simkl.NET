namespace SimklNET.Json.Search
{
    public sealed class SimklRandomItemTests
    {
        [Fact]
        public void TestSimklRandomItemDefaultConstructor()
        {
            var item = new SimklRandomItem();

            item.SimklID.ShouldBeNull();
            item.SimklUrl.ShouldBeNull();
            item.NetflixID.ShouldBeNull();
            item.NetflixUrl.ShouldBeNull();
            item.CrunchyrollID.ShouldBeNull();
            item.CrunchyrollUrl.ShouldBeNull();
            item.HuluID.ShouldBeNull();
            item.HuluUrl.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklRandomItemsFromJson()
        {
            IReadOnlyList<SimklRandomItem>? items = await TestUtility.DeserializeJsonListAsync<SimklRandomItem>("Search\\random.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(2);

            items[0].SimklID.ShouldBe(26883U);
            items[0].SimklUrl.ShouldBe("https://simkl.com/tv/26883/tanked");
            items[0].NetflixID.ShouldBe("70267582");
            items[0].NetflixUrl.ShouldBe("http://www.netflix.com/title/70267582");
            items[0].CrunchyrollID.ShouldBeNull();
            items[0].HuluID.ShouldBeNull();

            items[1].SimklID.ShouldBe(712470U);
            items[1].NetflixID.ShouldBe("80177346");
        }

        [Fact]
        public async Task TestSimklRandomItemFromJson()
        {
            SimklRandomItem? item = await TestUtility.DeserializeJsonAsync<SimklRandomItem>("Search\\random_single.json");

            item.ShouldNotBeNull();
            item.SimklID.ShouldBe(40029U);
            item.SimklUrl.ShouldBe("https://simkl.com/anime/40029/kyoukaisen-jou-no-horizon-ii");
            item.NetflixID.ShouldBeNull();
            item.CrunchyrollID.ShouldBe("horizon-in-the-middle-of-nowhere");
            item.CrunchyrollUrl.ShouldBe("https://www.crunchyroll.com/horizon-in-the-middle-of-nowhere");
        }

        [Fact]
        public void TestSimklRandomItemToJson()
        {
            var item = new SimklRandomItem { SimklID = 1, SimklUrl = "https://simkl.com/movies/1/a", HuluID = "h1", HuluUrl = "https://www.hulu.com/h1" };

            TestUtility.SerializeObject(item)
                .ShouldBe("""{"simkl_id":1,"simkl_url":"https://simkl.com/movies/1/a","hulu_id":"h1","hulu_url":"https://www.hulu.com/h1"}""");
        }
    }
}
