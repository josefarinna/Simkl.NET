namespace SimklNET.Json.TV
{
    public sealed class SimklEpisodeTests
    {
        [Fact]
        public void TestSimklEpisodeDefaultConstructor()
        {
            var episode = new SimklEpisode();

            episode.Title.ShouldBeNull();
            episode.Description.ShouldBeNull();
            episode.Runtime.ShouldBeNull();
            episode.Season.ShouldBeNull();
            episode.Number.ShouldBeNull();
            episode.Type.ShouldBeNull();
            episode.FinaleType.ShouldBeNull();
            episode.Aired.ShouldBeNull();
            episode.Image.ShouldBeNull();
            episode.Date.ShouldBeNull();
            episode.Ratings.ShouldBeNull();
            episode.IDs.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklEpisodeArrayReader()
        {
            IReadOnlyList<SimklEpisode>? episodes = await TestUtility.DeserializeJsonListAsync<SimklEpisode>("TV\\episodes.json");

            episodes.ShouldNotBeNull();
            episodes.Count.ShouldBe(3);

            SimklEpisode episode = episodes[0];
            episode.Title.ShouldBe("Days Gone Bye");
            episode.Description.ShouldNotBeNull();
            episode.Description.ShouldStartWith("Rick searches for his family");
            episode.Runtime.ShouldBe(67U);
            episode.Season.ShouldBe(1U);
            episode.Number.ShouldBe(1U);
            episode.Type.ShouldBe(SimklEpisodeType.Episode);
            episode.FinaleType.ShouldBeNull();
            episode.Aired.ShouldBe(true);
            episode.Image.ShouldBe("33/33039065126ec2470");
            episode.Date.ShouldBe(TestUtility.ParseUTCDateTime("2010-10-31T05:00:00Z"));
            episode.Ratings.ShouldNotBeNull();
            episode.Ratings.Simkl.ShouldBeNull();
            episode.Ratings.IMDB.ShouldNotBeNull();
            episode.Ratings.IMDB.Rating.ShouldBe(9.2f);
            episode.Ratings.IMDB.Votes.ShouldBe(42187U);
            episode.IDs.ShouldNotBeNull();
            episode.IDs.SimklID.ShouldBe(310766U);

            SimklEpisode finale = episodes[1];
            finale.Season.ShouldBe(8U);
            finale.Number.ShouldBe(6U);
            finale.FinaleType.ShouldBe(SimklFinaleType.SeriesFinale);
            finale.Date.ShouldBe(TestUtility.ParseUTCDateTime("2019-05-20T01:00:00Z"));
            finale.Date!.Value.Kind.ShouldBe(DateTimeKind.Utc);
            finale.Ratings!.IMDB!.Rating.ShouldBe(4f);

            SimklEpisode special = episodes[2];
            special.Season.ShouldBe(0U);
            special.Number.ShouldBe(39U);
            special.Type.ShouldBe(SimklEpisodeType.Special);
            special.Ratings!.IMDB.ShouldNotBeNull();
            special.Ratings.IMDB.Rating.ShouldBeNull();
            special.Ratings.IMDB.Votes.ShouldBeNull();
        }

        [Fact]
        public void TestSimklEpisodeToJson()
        {
            var episode = new SimklEpisode
            {
                Season = 1,
                Number = 2,
                Type = SimklEpisodeType.Episode,
                Aired = true,
                Image = "33/3303806cc83f0ab83",
                IDs = new SimklIDs { SimklID = 310768 }
            };

            string json = TestUtility.SerializeObject(episode);

            json.ShouldContain("\"season\":1,\"episode\":2,\"type\":\"episode\",\"aired\":true,\"img\":\"33/3303806cc83f0ab83\"");
            json.ShouldContain("\"ids\":{\"simkl_id\":310768}");
        }
    }
}
