using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklRedirectItemTypeTests
    {
        [Fact]
        public void TestSimklRedirectItemTypeToJson()
        {
            SimklRedirectItemType.Unspecified.ToJson().ShouldBeNull();
            SimklRedirectItemType.Show.ToJson().ShouldBe("show");
            SimklRedirectItemType.TV.ToJson().ShouldBe("tv");
            SimklRedirectItemType.Movie.ToJson().ShouldBe("movie");
            SimklRedirectItemType.Anime.ToJson().ShouldBe("anime");
            ((SimklRedirectItemType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklRedirectItemTypeFromJson()
        {
            "show".ToSimklRedirectItemType().ShouldBe(SimklRedirectItemType.Show);
            "tv".ToSimklRedirectItemType().ShouldBe(SimklRedirectItemType.TV);
            "movie".ToSimklRedirectItemType().ShouldBe(SimklRedirectItemType.Movie);
            "anime".ToSimklRedirectItemType().ShouldBe(SimklRedirectItemType.Anime);

            string? nullValue = null;
            nullValue.ToSimklRedirectItemType().ShouldBe(SimklRedirectItemType.Unspecified);
            "invalid".ToSimklRedirectItemType().ShouldBe(SimklRedirectItemType.Unspecified);
            "".ToSimklRedirectItemType().ShouldBe(SimklRedirectItemType.Unspecified);
        }

        [Fact]
        public void TestSimklRedirectItemTypeDisplayName()
        {
            SimklRedirectItemType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklRedirectItemType.Show.DisplayName().ShouldBe("Show");
            SimklRedirectItemType.TV.DisplayName().ShouldBe("TV");
            SimklRedirectItemType.Movie.DisplayName().ShouldBe("Movie");
            SimklRedirectItemType.Anime.DisplayName().ShouldBe("Anime");
            ((SimklRedirectItemType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklRedirectItemTypeToURI()
        {
            SimklRedirectItemType.Show.ToURI().ShouldBe("show");
            SimklRedirectItemType.TV.ToURI().ShouldBe("tv");
            SimklRedirectItemType.Movie.ToURI().ShouldBe("movie");
            SimklRedirectItemType.Anime.ToURI().ShouldBe("anime");
        }

        [Fact]
        public void TestSimklRedirectItemTypeAsQuery()
        {
            SimklRedirectItemType.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklRedirectItemType.TV.AsQuery().ShouldBe("type=tv");
            SimklRedirectItemType.Movie.AsQuery().ShouldBe("type=movie");
        }

        [Fact]
        public void TestSimklRedirectItemTypeJsonConverter()
        {
            var converter = new SimklRedirectItemTypeJsonConverter();
            converter.CanConvert(typeof(SimklRedirectItemType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklRedirectItemType.Show, options).ShouldBe("\"show\"");
            JsonSerializer.Deserialize<SimklRedirectItemType>("\"show\"", options).ShouldBe(SimklRedirectItemType.Show);
            JsonSerializer.Deserialize<SimklRedirectItemType>("\"\"", options).ShouldBe(SimklRedirectItemType.Unspecified);
        }
    }
}
