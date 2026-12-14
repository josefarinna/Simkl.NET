using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklTrendingPeriodTests
    {
        [Fact]
        public void TestSimklTrendingPeriodToJson()
        {
            SimklTrendingPeriod.Unspecified.ToJson().ShouldBeNull();
            SimklTrendingPeriod.Today.ToJson().ShouldBe("today");
            SimklTrendingPeriod.Week.ToJson().ShouldBe("week");
            SimklTrendingPeriod.Month.ToJson().ShouldBe("month");
            ((SimklTrendingPeriod)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklTrendingPeriodFromJson()
        {
            "today".ToSimklTrendingPeriod().ShouldBe(SimklTrendingPeriod.Today);
            "week".ToSimklTrendingPeriod().ShouldBe(SimklTrendingPeriod.Week);
            "month".ToSimklTrendingPeriod().ShouldBe(SimklTrendingPeriod.Month);

            string? nullValue = null;
            nullValue.ToSimklTrendingPeriod().ShouldBe(SimklTrendingPeriod.Unspecified);
            "invalid".ToSimklTrendingPeriod().ShouldBe(SimklTrendingPeriod.Unspecified);
            "".ToSimklTrendingPeriod().ShouldBe(SimklTrendingPeriod.Unspecified);
        }

        [Fact]
        public void TestSimklTrendingPeriodDisplayName()
        {
            SimklTrendingPeriod.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklTrendingPeriod.Today.DisplayName().ShouldBe("Today");
            SimklTrendingPeriod.Week.DisplayName().ShouldBe("Week");
            SimklTrendingPeriod.Month.DisplayName().ShouldBe("Month");
            ((SimklTrendingPeriod)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklTrendingPeriodToURI()
        {
            SimklTrendingPeriod.Today.ToURI().ShouldBe("today");
            SimklTrendingPeriod.Week.ToURI().ShouldBe("week");
            SimklTrendingPeriod.Month.ToURI().ShouldBe("month");
            SimklTrendingPeriod.Unspecified.AsPathParameter().ShouldBeEmpty();
        }

        [Fact]
        public void TestSimklTrendingPeriodJsonConverter()
        {
            var converter = new SimklTrendingPeriodJsonConverter();
            converter.CanConvert(typeof(SimklTrendingPeriod)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklTrendingPeriod.Week, options).ShouldBe("\"week\"");
            JsonSerializer.Deserialize<SimklTrendingPeriod>("\"week\"", options).ShouldBe(SimklTrendingPeriod.Week);
            JsonSerializer.Deserialize<SimklTrendingPeriod>("\"\"", options).ShouldBe(SimklTrendingPeriod.Unspecified);
        }
    }
}
