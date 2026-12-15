using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklSearchTypeTests
    {
        [Fact]
        public void TestSimklSearchTypeToJson()
        {
            SimklSearchType.Unspecified.ToJson().ShouldBeNull();
            SimklSearchType.Movie.ToJson().ShouldBe("movie");
            SimklSearchType.TV.ToJson().ShouldBe("tv");
            SimklSearchType.Anime.ToJson().ShouldBe("anime");
            SimklSearchType.All.ToJson().ShouldBe("all");
            ((SimklSearchType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklSearchTypeFromJson()
        {
            "movie".ToSimklSearchType().ShouldBe(SimklSearchType.Movie);
            "tv".ToSimklSearchType().ShouldBe(SimklSearchType.TV);
            "anime".ToSimklSearchType().ShouldBe(SimklSearchType.Anime);
            "all".ToSimklSearchType().ShouldBe(SimklSearchType.All);

            string? nullValue = null;
            nullValue.ToSimklSearchType().ShouldBe(SimklSearchType.Unspecified);
            "invalid".ToSimklSearchType().ShouldBe(SimklSearchType.Unspecified);
            "".ToSimklSearchType().ShouldBe(SimklSearchType.Unspecified);
        }

        [Fact]
        public void TestSimklSearchTypeDisplayName()
        {
            SimklSearchType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklSearchType.Movie.DisplayName().ShouldBe("Movie");
            SimklSearchType.TV.DisplayName().ShouldBe("TV");
            SimklSearchType.Anime.DisplayName().ShouldBe("Anime");
            SimklSearchType.All.DisplayName().ShouldBe("All");
            ((SimklSearchType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklSearchTypeToURI()
        {
            SimklSearchType.Movie.ToURI().ShouldBe("movie");
            SimklSearchType.TV.ToURI().ShouldBe("tv");
            SimklSearchType.Anime.ToURI().ShouldBe("anime");
            SimklSearchType.All.ToURI().ShouldBe("all");
        }

        [Fact]
        public void TestSimklSearchTypeJsonConverter()
        {
            var converter = new SimklSearchTypeJsonConverter();
            converter.CanConvert(typeof(SimklSearchType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklSearchType.All, options).ShouldBe("\"all\"");
            JsonSerializer.Deserialize<SimklSearchType>("\"all\"", options).ShouldBe(SimklSearchType.All);
            JsonSerializer.Deserialize<SimklSearchType>("\"\"", options).ShouldBe(SimklSearchType.Unspecified);
        }
    }
}
