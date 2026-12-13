using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklPlaybackItemTypeTests
    {
        [Fact]
        public void TestSimklPlaybackItemTypeToJson()
        {
            SimklPlaybackItemType.Unspecified.ToJson().ShouldBeNull();
            SimklPlaybackItemType.Movie.ToJson().ShouldBe("movie");
            SimklPlaybackItemType.Episode.ToJson().ShouldBe("episode");
            ((SimklPlaybackItemType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklPlaybackItemTypeFromJson()
        {
            "movie".ToSimklPlaybackItemType().ShouldBe(SimklPlaybackItemType.Movie);
            "episode".ToSimklPlaybackItemType().ShouldBe(SimklPlaybackItemType.Episode);

            string? nullValue = null;
            nullValue.ToSimklPlaybackItemType().ShouldBe(SimklPlaybackItemType.Unspecified);
            "invalid".ToSimklPlaybackItemType().ShouldBe(SimklPlaybackItemType.Unspecified);
            "".ToSimklPlaybackItemType().ShouldBe(SimklPlaybackItemType.Unspecified);
        }

        [Fact]
        public void TestSimklPlaybackItemTypeDisplayName()
        {
            SimklPlaybackItemType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklPlaybackItemType.Movie.DisplayName().ShouldBe("Movie");
            SimklPlaybackItemType.Episode.DisplayName().ShouldBe("Episode");
            ((SimklPlaybackItemType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklPlaybackItemTypeToURI()
        {
            SimklPlaybackItemType.Movie.ToURI().ShouldBe("movies");
            SimklPlaybackItemType.Episode.ToURI().ShouldBe("episodes");
        }

        [Fact]
        public void TestSimklPlaybackItemTypeJsonConverter()
        {
            var converter = new SimklPlaybackItemTypeJsonConverter();
            converter.CanConvert(typeof(SimklPlaybackItemType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklPlaybackItemType.Movie, options).ShouldBe("\"movie\"");
            JsonSerializer.Deserialize<SimklPlaybackItemType>("\"movie\"", options).ShouldBe(SimklPlaybackItemType.Movie);
            JsonSerializer.Deserialize<SimklPlaybackItemType>("\"\"", options).ShouldBe(SimklPlaybackItemType.Unspecified);
        }
    }
}
