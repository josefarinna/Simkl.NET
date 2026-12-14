using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklMediaTypeTests
    {
        [Fact]
        public void TestSimklMediaTypeToJson()
        {
            SimklMediaType.Unspecified.ToJson().ShouldBeNull();
            SimklMediaType.Movie.ToJson().ShouldBe("movie");
            SimklMediaType.TV.ToJson().ShouldBe("tv");
            SimklMediaType.Anime.ToJson().ShouldBe("anime");
            ((SimklMediaType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklMediaTypeFromJson()
        {
            "movie".ToSimklMediaType().ShouldBe(SimklMediaType.Movie);
            "tv".ToSimklMediaType().ShouldBe(SimklMediaType.TV);
            "anime".ToSimklMediaType().ShouldBe(SimklMediaType.Anime);

            string? nullValue = null;
            nullValue.ToSimklMediaType().ShouldBe(SimklMediaType.Unspecified);
            "invalid".ToSimklMediaType().ShouldBe(SimklMediaType.Unspecified);
            "".ToSimklMediaType().ShouldBe(SimklMediaType.Unspecified);
        }

        [Fact]
        public void TestSimklMediaTypeDisplayName()
        {
            SimklMediaType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklMediaType.Movie.DisplayName().ShouldBe("Movie");
            SimklMediaType.TV.DisplayName().ShouldBe("TV");
            SimklMediaType.Anime.DisplayName().ShouldBe("Anime");
            ((SimklMediaType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklMediaTypeToURI()
        {
            SimklMediaType.Movie.ToURI().ShouldBe("movies");
            SimklMediaType.TV.ToURI().ShouldBe("tv");
            SimklMediaType.Anime.ToURI().ShouldBe("anime");
            SimklMediaType.Unspecified.AsPathParameter().ShouldBeEmpty();
        }

        [Fact]
        public void TestSimklMediaTypeJsonConverter()
        {
            var converter = new SimklMediaTypeJsonConverter();
            converter.CanConvert(typeof(SimklMediaType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklMediaType.Movie, options).ShouldBe("\"movie\"");
            JsonSerializer.Deserialize<SimklMediaType>("\"movie\"", options).ShouldBe(SimklMediaType.Movie);
            JsonSerializer.Deserialize<SimklMediaType>("\"\"", options).ShouldBe(SimklMediaType.Unspecified);
        }
    }
}
