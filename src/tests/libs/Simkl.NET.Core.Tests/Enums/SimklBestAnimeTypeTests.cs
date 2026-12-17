using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklBestAnimeTypeTests
    {
        [Fact]
        public void TestSimklBestAnimeTypeToJson()
        {
            SimklBestAnimeType.Unspecified.ToJson().ShouldBeNull();
            SimklBestAnimeType.TV.ToJson().ShouldBe("tv");
            SimklBestAnimeType.Movies.ToJson().ShouldBe("movies");
            SimklBestAnimeType.OVAs.ToJson().ShouldBe("ovas");
            SimklBestAnimeType.ONAs.ToJson().ShouldBe("onas");
            SimklBestAnimeType.Music.ToJson().ShouldBe("music");
            ((SimklBestAnimeType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklBestAnimeTypeFromJson()
        {
            "tv".ToSimklBestAnimeType().ShouldBe(SimklBestAnimeType.TV);
            "movies".ToSimklBestAnimeType().ShouldBe(SimklBestAnimeType.Movies);
            "ovas".ToSimklBestAnimeType().ShouldBe(SimklBestAnimeType.OVAs);
            "onas".ToSimklBestAnimeType().ShouldBe(SimklBestAnimeType.ONAs);
            "music".ToSimklBestAnimeType().ShouldBe(SimklBestAnimeType.Music);

            string? nullValue = null;
            nullValue.ToSimklBestAnimeType().ShouldBe(SimklBestAnimeType.Unspecified);
            "invalid".ToSimklBestAnimeType().ShouldBe(SimklBestAnimeType.Unspecified);
            "".ToSimklBestAnimeType().ShouldBe(SimklBestAnimeType.Unspecified);
        }

        [Fact]
        public void TestSimklBestAnimeTypeDisplayName()
        {
            SimklBestAnimeType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklBestAnimeType.TV.DisplayName().ShouldBe("TV");
            SimklBestAnimeType.Movies.DisplayName().ShouldBe("Movies");
            SimklBestAnimeType.OVAs.DisplayName().ShouldBe("OVAs");
            SimklBestAnimeType.ONAs.DisplayName().ShouldBe("ONAs");
            SimklBestAnimeType.Music.DisplayName().ShouldBe("Music");
            ((SimklBestAnimeType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklBestAnimeTypeToURI()
        {
            SimklBestAnimeType.TV.ToURI().ShouldBe("tv");
            SimklBestAnimeType.Movies.ToURI().ShouldBe("movies");
            SimklBestAnimeType.OVAs.ToURI().ShouldBe("ovas");
            SimklBestAnimeType.ONAs.ToURI().ShouldBe("onas");
            SimklBestAnimeType.Music.ToURI().ShouldBe("music");
        }

        [Fact]
        public void TestSimklBestAnimeTypeAsQuery()
        {
            SimklBestAnimeType.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklBestAnimeType.TV.AsQuery().ShouldBe("type=tv");
            SimklBestAnimeType.Movies.AsQuery().ShouldBe("type=movies");
            SimklBestAnimeType.OVAs.AsQuery().ShouldBe("type=ovas");
            SimklBestAnimeType.ONAs.AsQuery().ShouldBe("type=onas");
            SimklBestAnimeType.Music.AsQuery().ShouldBe("type=music");
        }

        [Fact]
        public void TestSimklBestAnimeTypeJsonConverter()
        {
            var converter = new SimklBestAnimeTypeJsonConverter();
            converter.CanConvert(typeof(SimklBestAnimeType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklBestAnimeType.Movies, options).ShouldBe("\"movies\"");
            JsonSerializer.Deserialize<SimklBestAnimeType>("\"movies\"", options).ShouldBe(SimklBestAnimeType.Movies);
            JsonSerializer.Deserialize<SimklBestAnimeType>("\"\"", options).ShouldBe(SimklBestAnimeType.Unspecified);
        }
    }
}
