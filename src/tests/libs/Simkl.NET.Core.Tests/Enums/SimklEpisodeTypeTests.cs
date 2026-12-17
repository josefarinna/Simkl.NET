using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklEpisodeTypeTests
    {
        [Fact]
        public void TestSimklEpisodeTypeToJson()
        {
            SimklEpisodeType.Unspecified.ToJson().ShouldBeNull();
            SimklEpisodeType.Episode.ToJson().ShouldBe("episode");
            SimklEpisodeType.Special.ToJson().ShouldBe("special");
            ((SimklEpisodeType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklEpisodeTypeFromJson()
        {
            "episode".ToSimklEpisodeType().ShouldBe(SimklEpisodeType.Episode);
            "special".ToSimklEpisodeType().ShouldBe(SimklEpisodeType.Special);

            string? nullValue = null;
            nullValue.ToSimklEpisodeType().ShouldBe(SimklEpisodeType.Unspecified);
            "invalid".ToSimklEpisodeType().ShouldBe(SimklEpisodeType.Unspecified);
            "".ToSimklEpisodeType().ShouldBe(SimklEpisodeType.Unspecified);
        }

        [Fact]
        public void TestSimklEpisodeTypeDisplayName()
        {
            SimklEpisodeType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklEpisodeType.Episode.DisplayName().ShouldBe("Episode");
            SimklEpisodeType.Special.DisplayName().ShouldBe("Special");
            ((SimklEpisodeType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklEpisodeTypeJsonConverter()
        {
            var converter = new SimklEpisodeTypeJsonConverter();
            converter.CanConvert(typeof(SimklEpisodeType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklEpisodeType.Episode, options).ShouldBe("\"episode\"");
            JsonSerializer.Deserialize<SimklEpisodeType>("\"episode\"", options).ShouldBe(SimklEpisodeType.Episode);
            JsonSerializer.Deserialize<SimklEpisodeType>("\"\"", options).ShouldBe(SimklEpisodeType.Unspecified);
        }
    }
}
