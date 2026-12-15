using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklSearchFileTypeTests
    {
        [Fact]
        public void TestSimklSearchFileTypeToJson()
        {
            SimklSearchFileType.Unspecified.ToJson().ShouldBeNull();
            SimklSearchFileType.Movie.ToJson().ShouldBe("movie");
            SimklSearchFileType.Show.ToJson().ShouldBe("show");
            SimklSearchFileType.Episode.ToJson().ShouldBe("episode");
            ((SimklSearchFileType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklSearchFileTypeFromJson()
        {
            "movie".ToSimklSearchFileType().ShouldBe(SimklSearchFileType.Movie);
            "show".ToSimklSearchFileType().ShouldBe(SimklSearchFileType.Show);
            "episode".ToSimklSearchFileType().ShouldBe(SimklSearchFileType.Episode);

            string? nullValue = null;
            nullValue.ToSimklSearchFileType().ShouldBe(SimklSearchFileType.Unspecified);
            "invalid".ToSimklSearchFileType().ShouldBe(SimklSearchFileType.Unspecified);
            "".ToSimklSearchFileType().ShouldBe(SimklSearchFileType.Unspecified);
        }

        [Fact]
        public void TestSimklSearchFileTypeDisplayName()
        {
            SimklSearchFileType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklSearchFileType.Movie.DisplayName().ShouldBe("Movie");
            SimklSearchFileType.Show.DisplayName().ShouldBe("Show");
            SimklSearchFileType.Episode.DisplayName().ShouldBe("Episode");
            ((SimklSearchFileType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklSearchFileTypeJsonConverter()
        {
            var converter = new SimklSearchFileTypeJsonConverter();
            converter.CanConvert(typeof(SimklSearchFileType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklSearchFileType.Episode, options).ShouldBe("\"episode\"");
            JsonSerializer.Deserialize<SimklSearchFileType>("\"episode\"", options).ShouldBe(SimklSearchFileType.Episode);
            JsonSerializer.Deserialize<SimklSearchFileType>("\"\"", options).ShouldBe(SimklSearchFileType.Unspecified);
        }
    }
}
