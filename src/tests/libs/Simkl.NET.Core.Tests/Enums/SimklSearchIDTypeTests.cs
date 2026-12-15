using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklSearchIDTypeTests
    {
        [Fact]
        public void TestSimklSearchIDTypeToJson()
        {
            SimklSearchIDType.Unspecified.ToJson().ShouldBeNull();
            SimklSearchIDType.Show.ToJson().ShouldBe("show");
            SimklSearchIDType.Movie.ToJson().ShouldBe("movie");
            ((SimklSearchIDType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklSearchIDTypeFromJson()
        {
            "show".ToSimklSearchIDType().ShouldBe(SimklSearchIDType.Show);
            "movie".ToSimklSearchIDType().ShouldBe(SimklSearchIDType.Movie);

            string? nullValue = null;
            nullValue.ToSimklSearchIDType().ShouldBe(SimklSearchIDType.Unspecified);
            "invalid".ToSimklSearchIDType().ShouldBe(SimklSearchIDType.Unspecified);
            "".ToSimklSearchIDType().ShouldBe(SimklSearchIDType.Unspecified);
        }

        [Fact]
        public void TestSimklSearchIDTypeDisplayName()
        {
            SimklSearchIDType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklSearchIDType.Show.DisplayName().ShouldBe("Show");
            SimklSearchIDType.Movie.DisplayName().ShouldBe("Movie");
            ((SimklSearchIDType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklSearchIDTypeToURI()
        {
            SimklSearchIDType.Show.ToURI().ShouldBe("show");
            SimklSearchIDType.Movie.ToURI().ShouldBe("movie");
        }

        [Fact]
        public void TestSimklSearchIDTypeAsQuery()
        {
            SimklSearchIDType.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklSearchIDType.Show.AsQuery().ShouldBe("type=show");
            SimklSearchIDType.Movie.AsQuery().ShouldBe("type=movie");
        }

        [Fact]
        public void TestSimklSearchIDTypeJsonConverter()
        {
            var converter = new SimklSearchIDTypeJsonConverter();
            converter.CanConvert(typeof(SimklSearchIDType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklSearchIDType.Movie, options).ShouldBe("\"movie\"");
            JsonSerializer.Deserialize<SimklSearchIDType>("\"movie\"", options).ShouldBe(SimklSearchIDType.Movie);
            JsonSerializer.Deserialize<SimklSearchIDType>("\"\"", options).ShouldBe(SimklSearchIDType.Unspecified);
        }
    }
}
