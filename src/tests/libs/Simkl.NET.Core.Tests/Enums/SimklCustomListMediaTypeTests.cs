using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklCustomListMediaTypeTests
    {
        [Fact]
        public void TestSimklCustomListMediaTypeToJson()
        {
            SimklCustomListMediaType.Unspecified.ToJson().ShouldBeNull();
            SimklCustomListMediaType.Movies.ToJson().ShouldBe("movies");
            SimklCustomListMediaType.TV.ToJson().ShouldBe("tv");
            SimklCustomListMediaType.Anime.ToJson().ShouldBe("anime");
            SimklCustomListMediaType.Manga.ToJson().ShouldBe("manga");
            SimklCustomListMediaType.Characters.ToJson().ShouldBe("characters");
            SimklCustomListMediaType.Companies.ToJson().ShouldBe("companies");
            ((SimklCustomListMediaType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklCustomListMediaTypeFromJson()
        {
            "movies".ToSimklCustomListMediaType().ShouldBe(SimklCustomListMediaType.Movies);
            "tv".ToSimklCustomListMediaType().ShouldBe(SimklCustomListMediaType.TV);
            "anime".ToSimklCustomListMediaType().ShouldBe(SimklCustomListMediaType.Anime);
            "manga".ToSimklCustomListMediaType().ShouldBe(SimklCustomListMediaType.Manga);
            "characters".ToSimklCustomListMediaType().ShouldBe(SimklCustomListMediaType.Characters);
            "companies".ToSimklCustomListMediaType().ShouldBe(SimklCustomListMediaType.Companies);

            string? nullValue = null;
            nullValue.ToSimklCustomListMediaType().ShouldBe(SimklCustomListMediaType.Unspecified);
            "invalid".ToSimklCustomListMediaType().ShouldBe(SimklCustomListMediaType.Unspecified);
            "".ToSimklCustomListMediaType().ShouldBe(SimklCustomListMediaType.Unspecified);
        }

        [Fact]
        public void TestSimklCustomListMediaTypeDisplayName()
        {
            SimklCustomListMediaType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklCustomListMediaType.Movies.DisplayName().ShouldBe("Movies");
            SimklCustomListMediaType.TV.DisplayName().ShouldBe("TV");
            SimklCustomListMediaType.Anime.DisplayName().ShouldBe("Anime");
            SimklCustomListMediaType.Manga.DisplayName().ShouldBe("Manga");
            SimklCustomListMediaType.Characters.DisplayName().ShouldBe("Characters");
            SimklCustomListMediaType.Companies.DisplayName().ShouldBe("Companies");
            ((SimklCustomListMediaType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklCustomListMediaTypeJsonConverter()
        {
            var converter = new SimklCustomListMediaTypeJsonConverter();
            converter.CanConvert(typeof(SimklCustomListMediaType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklCustomListMediaType.Companies, options).ShouldBe("\"companies\"");
            JsonSerializer.Deserialize<SimklCustomListMediaType>("\"companies\"", options).ShouldBe(SimklCustomListMediaType.Companies);
            JsonSerializer.Deserialize<SimklCustomListMediaType>("\"\"", options).ShouldBe(SimklCustomListMediaType.Unspecified);
        }
    }
}
