using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklItemTypeTests
    {
        [Fact]
        public void TestSimklItemTypeToJson()
        {
            SimklItemType.Unspecified.ToJson().ShouldBeNull();
            SimklItemType.Movie.ToJson().ShouldBe("movie");
            SimklItemType.Show.ToJson().ShouldBe("show");
            SimklItemType.Anime.ToJson().ShouldBe("anime");
            ((SimklItemType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklItemTypeFromJson()
        {
            "movie".ToSimklItemType().ShouldBe(SimklItemType.Movie);
            "show".ToSimklItemType().ShouldBe(SimklItemType.Show);
            "anime".ToSimklItemType().ShouldBe(SimklItemType.Anime);

            string? nullValue = null;
            nullValue.ToSimklItemType().ShouldBe(SimklItemType.Unspecified);
            "invalid".ToSimklItemType().ShouldBe(SimklItemType.Unspecified);
            "".ToSimklItemType().ShouldBe(SimklItemType.Unspecified);
        }

        [Fact]
        public void TestSimklItemTypeDisplayName()
        {
            SimklItemType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklItemType.Movie.DisplayName().ShouldBe("Movie");
            SimklItemType.Show.DisplayName().ShouldBe("Show");
            SimklItemType.Anime.DisplayName().ShouldBe("Anime");
            ((SimklItemType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklItemTypeToURI()
        {
            SimklItemType.Movie.ToURI().ShouldBe("movies");
            SimklItemType.Show.ToURI().ShouldBe("shows");
            SimklItemType.Anime.ToURI().ShouldBe("anime");
        }

        [Fact]
        public void TestSimklItemTypeJsonConverter()
        {
            var converter = new SimklItemTypeJsonConverter();
            converter.CanConvert(typeof(SimklItemType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklItemType.Movie, options).ShouldBe("\"movie\"");
            JsonSerializer.Deserialize<SimklItemType>("\"movie\"", options).ShouldBe(SimklItemType.Movie);
            JsonSerializer.Deserialize<SimklItemType>("\"\"", options).ShouldBe(SimklItemType.Unspecified);
        }
    }
}
