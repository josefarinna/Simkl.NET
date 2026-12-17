using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklGenresAnimeTypeTests
    {
        [Fact]
        public void TestSimklGenresAnimeTypeToJson()
        {
            SimklGenresAnimeType.Unspecified.ToJson().ShouldBeNull();
            SimklGenresAnimeType.All.ToJson().ShouldBe("all");
            SimklGenresAnimeType.TV.ToJson().ShouldBe("series");
            SimklGenresAnimeType.Movies.ToJson().ShouldBe("movies");
            SimklGenresAnimeType.OVAs.ToJson().ShouldBe("ovas");
            SimklGenresAnimeType.ONAs.ToJson().ShouldBe("onas");
            SimklGenresAnimeType.Specials.ToJson().ShouldBe("specials");
            SimklGenresAnimeType.Music.ToJson().ShouldBe("music");
            ((SimklGenresAnimeType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklGenresAnimeTypeFromJson()
        {
            "all".ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.All);
            "series".ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.TV);
            "movies".ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.Movies);
            "ovas".ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.OVAs);
            "onas".ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.ONAs);
            "specials".ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.Specials);
            "music".ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.Music);

            string? nullValue = null;
            nullValue.ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.Unspecified);
            "invalid".ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.Unspecified);
            "".ToSimklGenresAnimeType().ShouldBe(SimklGenresAnimeType.Unspecified);
        }

        [Fact]
        public void TestSimklGenresAnimeTypeDisplayName()
        {
            SimklGenresAnimeType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklGenresAnimeType.All.DisplayName().ShouldBe("All");
            SimklGenresAnimeType.TV.DisplayName().ShouldBe("TV");
            SimklGenresAnimeType.Movies.DisplayName().ShouldBe("Movies");
            SimklGenresAnimeType.OVAs.DisplayName().ShouldBe("OVAs");
            SimklGenresAnimeType.ONAs.DisplayName().ShouldBe("ONAs");
            SimklGenresAnimeType.Specials.DisplayName().ShouldBe("Specials");
            SimklGenresAnimeType.Music.DisplayName().ShouldBe("Music");
            ((SimklGenresAnimeType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklGenresAnimeTypeToURI()
        {
            SimklGenresAnimeType.All.ToURI().ShouldBe("all");
            SimklGenresAnimeType.TV.ToURI().ShouldBe("series");
            SimklGenresAnimeType.Movies.ToURI().ShouldBe("movies");
            SimklGenresAnimeType.OVAs.ToURI().ShouldBe("ovas");
            SimklGenresAnimeType.ONAs.ToURI().ShouldBe("onas");
            SimklGenresAnimeType.Specials.ToURI().ShouldBe("specials");
            SimklGenresAnimeType.Music.ToURI().ShouldBe("music");
        }

        [Fact]
        public void TestSimklGenresAnimeTypeJsonConverter()
        {
            var converter = new SimklGenresAnimeTypeJsonConverter();
            converter.CanConvert(typeof(SimklGenresAnimeType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklGenresAnimeType.TV, options).ShouldBe("\"series\"");
            JsonSerializer.Deserialize<SimklGenresAnimeType>("\"series\"", options).ShouldBe(SimklGenresAnimeType.TV);
            JsonSerializer.Deserialize<SimklGenresAnimeType>("\"\"", options).ShouldBe(SimklGenresAnimeType.Unspecified);
        }
    }
}
