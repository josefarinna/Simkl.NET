using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklPremieresFilterTests
    {
        [Fact]
        public void TestSimklPremieresFilterToJson()
        {
            SimklPremieresFilter.Unspecified.ToJson().ShouldBeNull();
            SimklPremieresFilter.New.ToJson().ShouldBe("new");
            SimklPremieresFilter.Soon.ToJson().ShouldBe("soon");
            ((SimklPremieresFilter)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklPremieresFilterFromJson()
        {
            "new".ToSimklPremieresFilter().ShouldBe(SimklPremieresFilter.New);
            "soon".ToSimklPremieresFilter().ShouldBe(SimklPremieresFilter.Soon);

            string? nullValue = null;
            nullValue.ToSimklPremieresFilter().ShouldBe(SimklPremieresFilter.Unspecified);
            "invalid".ToSimklPremieresFilter().ShouldBe(SimklPremieresFilter.Unspecified);
            "".ToSimklPremieresFilter().ShouldBe(SimklPremieresFilter.Unspecified);
        }

        [Fact]
        public void TestSimklPremieresFilterDisplayName()
        {
            SimklPremieresFilter.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklPremieresFilter.New.DisplayName().ShouldBe("New");
            SimklPremieresFilter.Soon.DisplayName().ShouldBe("Soon");
            ((SimklPremieresFilter)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklPremieresFilterToURI()
        {
            SimklPremieresFilter.New.ToURI().ShouldBe("new");
            SimklPremieresFilter.Soon.ToURI().ShouldBe("soon");
            SimklPremieresFilter.Unspecified.AsPathParameter().ShouldBeEmpty();
        }

        [Fact]
        public void TestSimklPremieresFilterJsonConverter()
        {
            var converter = new SimklPremieresFilterJsonConverter();
            converter.CanConvert(typeof(SimklPremieresFilter)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklPremieresFilter.New, options).ShouldBe("\"new\"");
            JsonSerializer.Deserialize<SimklPremieresFilter>("\"new\"", options).ShouldBe(SimklPremieresFilter.New);
            JsonSerializer.Deserialize<SimklPremieresFilter>("\"\"", options).ShouldBe(SimklPremieresFilter.Unspecified);
        }
    }
}
