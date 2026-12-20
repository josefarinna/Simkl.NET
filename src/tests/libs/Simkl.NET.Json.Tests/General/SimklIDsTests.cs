using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace SimklNET.Json.General
{
    public sealed class SimklIDsTests
    {
        [Theory]
        [InlineData("tmdb", "tmdb")]
        [InlineData("tmdbm", "tmdb")]
        [InlineData("tmdbtv", "tmdb")]
        [InlineData("moviedb", "tmdb")]
        [InlineData("tvdb", "tvdb")]
        [InlineData("tvdbm", "tvdb")]
        [InlineData("tvdbtv", "tvdb")]
        [InlineData("tvdbslug", "tvdbslug")]
        [InlineData("tvdbmslug", "tvdbslug")]
        [InlineData("tvdbtvslug", "tvdbslug")]
        [InlineData("traktslug", "traktslug")]
        [InlineData("traktmslug", "traktslug")]
        [InlineData("trakttvslug", "traktslug")]
        [InlineData("letterboxd", "letterboxd")]
        [InlineData("letterslug", "letterboxd")]
        [InlineData("mdl", "mdl")]
        [InlineData("mdlslug", "mdlslug")]
        public void TestSimklIDsReadsAllNames(string responseName, string expectedName)
        {
            SimklIDs? ids = TestUtility.DeserializeObject<SimklIDs>($"{{\"simkl\":1,\"{responseName}\":\"27205\"}}");

            ids.ShouldNotBeNull();
            TestUtility.SerializeObject(ids).ShouldBe($"{{\"simkl\":1,\"{expectedName}\":\"27205\"}}");
        }

        [Fact]
        public void TestSimklIDsWithAllProperties()
        {
            var ids = new SimklIDs();
            uint number = 0;

            foreach (PropertyInfo property in typeof(SimklIDs).GetProperties())
            {
                number++;
                property.SetValue(ids, property.PropertyType == typeof(string) ? number.ToString(CultureInfo.InvariantCulture) : number);
            }

            string json = TestUtility.SerializeObject(ids);

            json.ShouldBe("{\"simkl\":1,\"simkl_id\":2,\"slug\":\"3\",\"imdb\":\"4\",\"tmdb\":\"5\",\"tvdb\":\"6\",\"mal\":\"7\",\"anidb\":\"8\",\"anilist\":\"9\",\"kitsu\":\"10\",\"anisearch\":\"11\""
                + ",\"animeplanet\":\"12\",\"livechart\":\"13\",\"letterboxd\":\"14\",\"netflix\":\"15\",\"hulu\":\"16\",\"crunchyroll\":\"17\""
                + ",\"tvdbslug\":\"18\",\"mdlslug\":\"19\",\"traktslug\":\"20\",\"mdl\":\"21\"}");
            TestUtility.DeserializeObject<SimklIDs>(json).ShouldBe(ids);
        }

        [Fact]
        public void TestSimklIDsIgnoresUnknownAndNullValues()
        {
            const string Json = "{\"simkl\":null,\"simkl_id\":null,\"tmdb\":null,\"unknown\":{\"a\":[1]},\"boxd\":\"1skk\",\"imdb\":\"tt1375666\"}";

            TestUtility.DeserializeObject<SimklIDs>(Json).ShouldBe(new SimklIDs { IMDB = "tt1375666" });
        }

        [Theory]
        [InlineData("[]")]
        [InlineData("\"1\"")]
        [InlineData("{\"simkl\":\"a\"}")]
        [InlineData("{\"tmdb\":[]}")]
        public void TestSimklIDsThrowsJsonException(string json)
            => Should.Throw<JsonException>(() => TestUtility.DeserializeObject<SimklIDs>(json));

        [Theory]
        [InlineData("{\"tmdb\":\"1\",\"tmdbtv\":\"2\"}")]
        [InlineData("{\"tmdbtv\":\"2\",\"tmdb\":\"1\"}")]
        public void TestSimklIDsPrefersUsualName(string json)
        {
            SimklIDs? ids = TestUtility.DeserializeObject<SimklIDs>(json);

            ids.ShouldNotBeNull();
            ids.TMDB.ShouldBe("1");
        }

        [Theory]
        [InlineData("{\"tmdbtv\":\"2\",\"tmdb\":null}")]
        [InlineData("{\"tmdb\":null,\"tmdbtv\":\"2\"}")]
        public void TestSimklIDsKeepsOtherNameIfUsualNameIsNull(string json)
        {
            SimklIDs? ids = TestUtility.DeserializeObject<SimklIDs>(json);

            ids.ShouldNotBeNull();
            ids.TMDB.ShouldBe("2");
        }

        [Fact]
        public void TestSimklIDsHasAnyID()
        {
            new SimklIDs().HasAnyID.ShouldBeFalse();
            new SimklIDs { Simkl = 0, SimklID = 0, IMDB = "", TMDB = " " }.HasAnyID.ShouldBeFalse();
            new SimklIDs { Simkl = 1 }.HasAnyID.ShouldBeTrue();
            new SimklIDs { SimklID = 1 }.HasAnyID.ShouldBeTrue();

            // Every ID counts, also those added later.
            foreach (System.Reflection.PropertyInfo property in typeof(SimklIDs).GetProperties().Where(property => property.PropertyType == typeof(string)))
            {
                var ids = new SimklIDs();
                property.SetValue(ids, "1");

                ids.HasAnyID.ShouldBeTrue(property.Name);
            }
        }
    }
}
