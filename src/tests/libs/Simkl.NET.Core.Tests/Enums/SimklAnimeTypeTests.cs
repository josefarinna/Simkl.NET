using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklAnimeTypeTests
    {
        [Fact]
        public void TestSimklAnimeTypeToJson()
        {
            SimklAnimeType.Unspecified.ToJson().ShouldBeNull();
            SimklAnimeType.TV.ToJson().ShouldBe("tv");
            SimklAnimeType.Movie.ToJson().ShouldBe("movie");
            SimklAnimeType.OVA.ToJson().ShouldBe("ova");
            SimklAnimeType.ONA.ToJson().ShouldBe("ona");
            SimklAnimeType.Special.ToJson().ShouldBe("special");
            SimklAnimeType.MusicVideo.ToJson().ShouldBe("music video");
            ((SimklAnimeType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklAnimeTypeFromJson()
        {
            "tv".ToSimklAnimeType().ShouldBe(SimklAnimeType.TV);
            "movie".ToSimklAnimeType().ShouldBe(SimklAnimeType.Movie);
            "ova".ToSimklAnimeType().ShouldBe(SimklAnimeType.OVA);
            "ona".ToSimklAnimeType().ShouldBe(SimklAnimeType.ONA);
            "special".ToSimklAnimeType().ShouldBe(SimklAnimeType.Special);
            "music video".ToSimklAnimeType().ShouldBe(SimklAnimeType.MusicVideo);

            string? nullValue = null;
            nullValue.ToSimklAnimeType().ShouldBe(SimklAnimeType.Unspecified);
            "invalid".ToSimklAnimeType().ShouldBe(SimklAnimeType.Unspecified);
            "".ToSimklAnimeType().ShouldBe(SimklAnimeType.Unspecified);
        }

        [Fact]
        public void TestSimklAnimeTypeDisplayName()
        {
            SimklAnimeType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklAnimeType.TV.DisplayName().ShouldBe("TV");
            SimklAnimeType.Movie.DisplayName().ShouldBe("Movie");
            SimklAnimeType.OVA.DisplayName().ShouldBe("OVA");
            SimklAnimeType.ONA.DisplayName().ShouldBe("ONA");
            SimklAnimeType.Special.DisplayName().ShouldBe("Special");
            SimklAnimeType.MusicVideo.DisplayName().ShouldBe("Music Video");
            ((SimklAnimeType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklAnimeTypeJsonConverter()
        {
            var converter = new SimklAnimeTypeJsonConverter();
            converter.CanConvert(typeof(SimklAnimeType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklAnimeType.TV, options).ShouldBe("\"tv\"");
            JsonSerializer.Deserialize<SimklAnimeType>("\"tv\"", options).ShouldBe(SimklAnimeType.TV);
            JsonSerializer.Deserialize<SimklAnimeType>("\"\"", options).ShouldBe(SimklAnimeType.Unspecified);
        }
    }
}
