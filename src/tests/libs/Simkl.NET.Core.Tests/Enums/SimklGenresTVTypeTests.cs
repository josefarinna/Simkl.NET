using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklGenresTVTypeTests
    {
        [Fact]
        public void TestSimklGenresTVTypeToJson()
        {
            SimklGenresTVType.Unspecified.ToJson().ShouldBeNull();
            SimklGenresTVType.MiniSeries.ToJson().ShouldBe("mini-series");
            SimklGenresTVType.All.ToJson().ShouldBe("all");
            SimklGenresTVType.Series.ToJson().ShouldBe("series");
            SimklGenresTVType.Specials.ToJson().ShouldBe("specials");
            SimklGenresTVType.Documentaries.ToJson().ShouldBe("documentaries");
            SimklGenresTVType.Entertainment.ToJson().ShouldBe("entertainment");
            ((SimklGenresTVType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklGenresTVTypeFromJson()
        {
            "mini-series".ToSimklGenresTVType().ShouldBe(SimklGenresTVType.MiniSeries);
            "all".ToSimklGenresTVType().ShouldBe(SimklGenresTVType.All);
            "series".ToSimklGenresTVType().ShouldBe(SimklGenresTVType.Series);
            "specials".ToSimklGenresTVType().ShouldBe(SimklGenresTVType.Specials);
            "documentaries".ToSimklGenresTVType().ShouldBe(SimklGenresTVType.Documentaries);
            "entertainment".ToSimklGenresTVType().ShouldBe(SimklGenresTVType.Entertainment);

            string? nullValue = null;
            nullValue.ToSimklGenresTVType().ShouldBe(SimklGenresTVType.Unspecified);
            "invalid".ToSimklGenresTVType().ShouldBe(SimklGenresTVType.Unspecified);
            "".ToSimklGenresTVType().ShouldBe(SimklGenresTVType.Unspecified);
        }

        [Fact]
        public void TestSimklGenresTVTypeDisplayName()
        {
            SimklGenresTVType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklGenresTVType.MiniSeries.DisplayName().ShouldBe("Mini-Series");
            SimklGenresTVType.All.DisplayName().ShouldBe("All");
            SimklGenresTVType.Series.DisplayName().ShouldBe("Series");
            SimklGenresTVType.Specials.DisplayName().ShouldBe("Specials");
            SimklGenresTVType.Documentaries.DisplayName().ShouldBe("Documentaries");
            SimklGenresTVType.Entertainment.DisplayName().ShouldBe("Entertainment");
            ((SimklGenresTVType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklGenresTVTypeToURI()
        {
            SimklGenresTVType.MiniSeries.ToURI().ShouldBe("mini-series");
            SimklGenresTVType.All.ToURI().ShouldBe("all");
            SimklGenresTVType.Series.ToURI().ShouldBe("series");
            SimklGenresTVType.Specials.ToURI().ShouldBe("specials");
            SimklGenresTVType.Documentaries.ToURI().ShouldBe("documentaries");
            SimklGenresTVType.Entertainment.ToURI().ShouldBe("entertainment");
            SimklGenresTVType.Unspecified.AsPathParameter().ShouldBeEmpty();
        }

        [Fact]
        public void TestSimklGenresTVTypeJsonConverter()
        {
            var converter = new SimklGenresTVTypeJsonConverter();
            converter.CanConvert(typeof(SimklGenresTVType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklGenresTVType.MiniSeries, options).ShouldBe("\"mini-series\"");
            JsonSerializer.Deserialize<SimklGenresTVType>("\"mini-series\"", options).ShouldBe(SimklGenresTVType.MiniSeries);
            JsonSerializer.Deserialize<SimklGenresTVType>("\"\"", options).ShouldBe(SimklGenresTVType.Unspecified);
        }
    }
}
