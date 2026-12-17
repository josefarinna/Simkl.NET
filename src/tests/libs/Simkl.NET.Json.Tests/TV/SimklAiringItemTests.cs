namespace SimklNET.Json.TV
{
    public sealed class SimklAiringItemTests
    {
        [Fact]
        public void TestSimklAiringItemDefaultConstructor()
        {
            var item = new SimklAiringItem();

            item.Title.ShouldBeNull();
            item.Year.ShouldBeNull();
            item.Date.ShouldBeNull();
            item.Poster.ShouldBeNull();
            item.Rank.ShouldBeNull();
            item.Url.ShouldBeNull();
            item.IDs.ShouldBeNull();
            item.Episode.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklAiringItemArrayReader()
        {
            IReadOnlyList<SimklAiringItem>? items = await TestUtility.DeserializeJsonListAsync<SimklAiringItem>("TV\\airing.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(2);

            SimklAiringItem item = items[0];
            item.Title.ShouldBe("Men on a Mission");
            item.Year.ShouldBe(2026);
            item.Date.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-16T13:00:00Z"));
            item.Poster.ShouldBe("83/8303720832bdd35c5");
            item.Rank.ShouldBe(3728U);
            item.Url.ShouldBe("/tv/584618/men-on-a-mission");
            item.IDs.ShouldNotBeNull();
            item.IDs.SimklID.ShouldBe(584618U);
            item.IDs.Slug.ShouldBe("men-on-a-mission");
            item.Episode.ShouldNotBeNull();
            item.Episode.Season.ShouldBe(12U);
            item.Episode.Number.ShouldBe(18U);
            item.Episode.Url.ShouldBe("/tv/584618/men-on-a-mission/season-12/episode-18/");

            items[1].Title.ShouldBe("Silence, ça pousse !");
            items[1].Date.ShouldBeNull();
            items[1].Rank.ShouldBeNull();
            items[1].Episode!.Season.ShouldBe(2025U);
        }

        [Fact]
        public void TestSimklAiringItemToJson()
        {
            var item = new SimklAiringItem { Title = "Men on a Mission", Episode = new SimklAiringEpisode { Season = 12, Number = 18 } };

            TestUtility.SerializeObject(item).ShouldContain("\"episode\":{\"season\":12,\"episode\":18}");
        }
    }
}
