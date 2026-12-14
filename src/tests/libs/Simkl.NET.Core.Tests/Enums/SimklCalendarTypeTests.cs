using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklCalendarTypeTests
    {
        [Fact]
        public void TestSimklCalendarTypeToJson()
        {
            SimklCalendarType.Unspecified.ToJson().ShouldBeNull();
            SimklCalendarType.TV.ToJson().ShouldBe("tv");
            SimklCalendarType.Anime.ToJson().ShouldBe("anime");
            SimklCalendarType.MovieReleases.ToJson().ShouldBe("movie_release");
            ((SimklCalendarType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklCalendarTypeFromJson()
        {
            "tv".ToSimklCalendarType().ShouldBe(SimklCalendarType.TV);
            "anime".ToSimklCalendarType().ShouldBe(SimklCalendarType.Anime);
            "movie_release".ToSimklCalendarType().ShouldBe(SimklCalendarType.MovieReleases);

            string? nullValue = null;
            nullValue.ToSimklCalendarType().ShouldBe(SimklCalendarType.Unspecified);
            "invalid".ToSimklCalendarType().ShouldBe(SimklCalendarType.Unspecified);
            "".ToSimklCalendarType().ShouldBe(SimklCalendarType.Unspecified);
        }

        [Fact]
        public void TestSimklCalendarTypeDisplayName()
        {
            SimklCalendarType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklCalendarType.TV.DisplayName().ShouldBe("TV");
            SimklCalendarType.Anime.DisplayName().ShouldBe("Anime");
            SimklCalendarType.MovieReleases.DisplayName().ShouldBe("Movie Releases");
            ((SimklCalendarType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklCalendarTypeToURI()
        {
            SimklCalendarType.TV.ToURI().ShouldBe("tv");
            SimklCalendarType.Anime.ToURI().ShouldBe("anime");
            SimklCalendarType.MovieReleases.ToURI().ShouldBe("movie_release");
            SimklCalendarType.Unspecified.AsPathParameter().ShouldBeEmpty();
        }

        [Fact]
        public void TestSimklCalendarTypeJsonConverter()
        {
            var converter = new SimklCalendarTypeJsonConverter();
            converter.CanConvert(typeof(SimklCalendarType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklCalendarType.MovieReleases, options).ShouldBe("\"movie_release\"");
            JsonSerializer.Deserialize<SimklCalendarType>("\"anime\"", options).ShouldBe(SimklCalendarType.Anime);
            JsonSerializer.Deserialize<SimklCalendarType>("\"\"", options).ShouldBe(SimklCalendarType.Unspecified);
        }
    }
}
