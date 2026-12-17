using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklPremieresAnimeTypeTests
    {
        [Fact]
        public void TestSimklPremieresAnimeTypeToJson()
        {
            SimklPremieresAnimeType.Unspecified.ToJson().ShouldBeNull();
            SimklPremieresAnimeType.TV.ToJson().ShouldBe("series");
            SimklPremieresAnimeType.Movies.ToJson().ShouldBe("movies");
            SimklPremieresAnimeType.OVAs.ToJson().ShouldBe("ovas");
            SimklPremieresAnimeType.ONAs.ToJson().ShouldBe("onas");
            SimklPremieresAnimeType.Music.ToJson().ShouldBe("music");
            ((SimklPremieresAnimeType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklPremieresAnimeTypeFromJson()
        {
            "series".ToSimklPremieresAnimeType().ShouldBe(SimklPremieresAnimeType.TV);
            "movies".ToSimklPremieresAnimeType().ShouldBe(SimklPremieresAnimeType.Movies);
            "ovas".ToSimklPremieresAnimeType().ShouldBe(SimklPremieresAnimeType.OVAs);
            "onas".ToSimklPremieresAnimeType().ShouldBe(SimklPremieresAnimeType.ONAs);
            "music".ToSimklPremieresAnimeType().ShouldBe(SimklPremieresAnimeType.Music);

            string? nullValue = null;
            nullValue.ToSimklPremieresAnimeType().ShouldBe(SimklPremieresAnimeType.Unspecified);
            "invalid".ToSimklPremieresAnimeType().ShouldBe(SimklPremieresAnimeType.Unspecified);
            "".ToSimklPremieresAnimeType().ShouldBe(SimklPremieresAnimeType.Unspecified);
        }

        [Fact]
        public void TestSimklPremieresAnimeTypeDisplayName()
        {
            SimklPremieresAnimeType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklPremieresAnimeType.TV.DisplayName().ShouldBe("TV");
            SimklPremieresAnimeType.Movies.DisplayName().ShouldBe("Movies");
            SimklPremieresAnimeType.OVAs.DisplayName().ShouldBe("OVAs");
            SimklPremieresAnimeType.ONAs.DisplayName().ShouldBe("ONAs");
            SimklPremieresAnimeType.Music.DisplayName().ShouldBe("Music");
            ((SimklPremieresAnimeType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklPremieresAnimeTypeToURI()
        {
            SimklPremieresAnimeType.TV.ToURI().ShouldBe("series");
            SimklPremieresAnimeType.Movies.ToURI().ShouldBe("movies");
            SimklPremieresAnimeType.OVAs.ToURI().ShouldBe("ovas");
            SimklPremieresAnimeType.ONAs.ToURI().ShouldBe("onas");
            SimklPremieresAnimeType.Music.ToURI().ShouldBe("music");
        }

        [Fact]
        public void TestSimklPremieresAnimeTypeAsQuery()
        {
            SimklPremieresAnimeType.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklPremieresAnimeType.TV.AsQuery().ShouldBe("type=series");
            SimklPremieresAnimeType.Movies.AsQuery().ShouldBe("type=movies");
            SimklPremieresAnimeType.OVAs.AsQuery().ShouldBe("type=ovas");
            SimklPremieresAnimeType.ONAs.AsQuery().ShouldBe("type=onas");
            SimklPremieresAnimeType.Music.AsQuery().ShouldBe("type=music");
        }

        [Fact]
        public void TestSimklPremieresAnimeTypeJsonConverter()
        {
            var converter = new SimklPremieresAnimeTypeJsonConverter();
            converter.CanConvert(typeof(SimklPremieresAnimeType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklPremieresAnimeType.Movies, options).ShouldBe("\"movies\"");
            JsonSerializer.Deserialize<SimklPremieresAnimeType>("\"movies\"", options).ShouldBe(SimklPremieresAnimeType.Movies);
            JsonSerializer.Deserialize<SimklPremieresAnimeType>("\"\"", options).ShouldBe(SimklPremieresAnimeType.Unspecified);
        }
    }
}
