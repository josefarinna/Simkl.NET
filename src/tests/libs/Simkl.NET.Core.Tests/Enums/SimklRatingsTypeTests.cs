using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklRatingsTypeTests
    {
        [Fact]
        public void TestSimklRatingsTypeToJson()
        {
            SimklRatingsType.Unspecified.ToJson().ShouldBeNull();
            SimklRatingsType.Movies.ToJson().ShouldBe("movies");
            SimklRatingsType.TV.ToJson().ShouldBe("tv");
            SimklRatingsType.Anime.ToJson().ShouldBe("anime");
            SimklRatingsType.All.ToJson().ShouldBe("all");
            ((SimklRatingsType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklRatingsTypeFromJson()
        {
            "movies".ToSimklRatingsType().ShouldBe(SimklRatingsType.Movies);
            "tv".ToSimklRatingsType().ShouldBe(SimklRatingsType.TV);
            "anime".ToSimklRatingsType().ShouldBe(SimklRatingsType.Anime);
            "all".ToSimklRatingsType().ShouldBe(SimklRatingsType.All);

            string? nullValue = null;
            nullValue.ToSimklRatingsType().ShouldBe(SimklRatingsType.Unspecified);
            "invalid".ToSimklRatingsType().ShouldBe(SimklRatingsType.Unspecified);
            "".ToSimklRatingsType().ShouldBe(SimklRatingsType.Unspecified);
        }

        [Fact]
        public void TestSimklRatingsTypeDisplayName()
        {
            SimklRatingsType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklRatingsType.Movies.DisplayName().ShouldBe("Movies");
            SimklRatingsType.TV.DisplayName().ShouldBe("TV");
            SimklRatingsType.Anime.DisplayName().ShouldBe("Anime");
            SimklRatingsType.All.DisplayName().ShouldBe("All");
            ((SimklRatingsType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklRatingsTypeToURI()
        {
            SimklRatingsType.Movies.ToURI().ShouldBe("movies");
            SimklRatingsType.TV.ToURI().ShouldBe("tv");
            SimklRatingsType.Anime.ToURI().ShouldBe("anime");
            SimklRatingsType.All.ToURI().ShouldBe("all");
        }

        [Fact]
        public void TestSimklRatingsTypeJsonConverter()
        {
            var converter = new SimklRatingsTypeJsonConverter();
            converter.CanConvert(typeof(SimklRatingsType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklRatingsType.Movies, options).ShouldBe("\"movies\"");
            JsonSerializer.Deserialize<SimklRatingsType>("\"movies\"", options).ShouldBe(SimklRatingsType.Movies);
            JsonSerializer.Deserialize<SimklRatingsType>("\"\"", options).ShouldBe(SimklRatingsType.Unspecified);
        }
    }
}
