using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklBestFilterTests
    {
        [Fact]
        public void TestSimklBestFilterToJson()
        {
            SimklBestFilter.Unspecified.ToJson().ShouldBeNull();
            SimklBestFilter.All.ToJson().ShouldBe("all");
            SimklBestFilter.Year.ToJson().ShouldBe("year");
            SimklBestFilter.Month.ToJson().ShouldBe("month");
            SimklBestFilter.Voted.ToJson().ShouldBe("voted");
            SimklBestFilter.Watched.ToJson().ShouldBe("watched");
            ((SimklBestFilter)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklBestFilterFromJson()
        {
            "all".ToSimklBestFilter().ShouldBe(SimklBestFilter.All);
            "year".ToSimklBestFilter().ShouldBe(SimklBestFilter.Year);
            "month".ToSimklBestFilter().ShouldBe(SimklBestFilter.Month);
            "voted".ToSimklBestFilter().ShouldBe(SimklBestFilter.Voted);
            "watched".ToSimklBestFilter().ShouldBe(SimklBestFilter.Watched);

            string? nullValue = null;
            nullValue.ToSimklBestFilter().ShouldBe(SimklBestFilter.Unspecified);
            "invalid".ToSimklBestFilter().ShouldBe(SimklBestFilter.Unspecified);
            "".ToSimklBestFilter().ShouldBe(SimklBestFilter.Unspecified);
        }

        [Fact]
        public void TestSimklBestFilterDisplayName()
        {
            SimklBestFilter.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklBestFilter.All.DisplayName().ShouldBe("All");
            SimklBestFilter.Year.DisplayName().ShouldBe("Year");
            SimklBestFilter.Month.DisplayName().ShouldBe("Month");
            SimklBestFilter.Voted.DisplayName().ShouldBe("Voted");
            SimklBestFilter.Watched.DisplayName().ShouldBe("Watched");
            ((SimklBestFilter)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklBestFilterToURI()
        {
            SimklBestFilter.All.ToURI().ShouldBe("all");
            SimklBestFilter.Year.ToURI().ShouldBe("year");
            SimklBestFilter.Month.ToURI().ShouldBe("month");
            SimklBestFilter.Voted.ToURI().ShouldBe("voted");
            SimklBestFilter.Watched.ToURI().ShouldBe("watched");
            SimklBestFilter.Unspecified.AsPathParameter().ShouldBeEmpty();
        }

        [Fact]
        public void TestSimklBestFilterJsonConverter()
        {
            var converter = new SimklBestFilterJsonConverter();
            converter.CanConvert(typeof(SimklBestFilter)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklBestFilter.All, options).ShouldBe("\"all\"");
            JsonSerializer.Deserialize<SimklBestFilter>("\"all\"", options).ShouldBe(SimklBestFilter.All);
            JsonSerializer.Deserialize<SimklBestFilter>("\"\"", options).ShouldBe(SimklBestFilter.Unspecified);
        }
    }
}
