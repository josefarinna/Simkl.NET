using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklTrendingSizeTests
    {
        [Fact]
        public void TestSimklTrendingSizeToJson()
        {
            SimklTrendingSize.Unspecified.ToJson().ShouldBeNull();
            SimklTrendingSize.Top100.ToJson().ShouldBe("100");
            SimklTrendingSize.Top500.ToJson().ShouldBe("500");
            ((SimklTrendingSize)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklTrendingSizeFromJson()
        {
            "100".ToSimklTrendingSize().ShouldBe(SimklTrendingSize.Top100);
            "500".ToSimklTrendingSize().ShouldBe(SimklTrendingSize.Top500);

            string? nullValue = null;
            nullValue.ToSimklTrendingSize().ShouldBe(SimklTrendingSize.Unspecified);
            "invalid".ToSimklTrendingSize().ShouldBe(SimklTrendingSize.Unspecified);
            "".ToSimklTrendingSize().ShouldBe(SimklTrendingSize.Unspecified);
        }

        [Fact]
        public void TestSimklTrendingSizeDisplayName()
        {
            SimklTrendingSize.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklTrendingSize.Top100.DisplayName().ShouldBe("Top 100");
            SimklTrendingSize.Top500.DisplayName().ShouldBe("Top 500");
            ((SimklTrendingSize)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklTrendingSizeToURI()
        {
            SimklTrendingSize.Top100.ToURI().ShouldBe("100");
            SimklTrendingSize.Top500.ToURI().ShouldBe("500");
            SimklTrendingSize.Unspecified.AsPathParameter().ShouldBeEmpty();
        }

        [Fact]
        public void TestSimklTrendingSizeJsonConverter()
        {
            var converter = new SimklTrendingSizeJsonConverter();
            converter.CanConvert(typeof(SimklTrendingSize)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklTrendingSize.Top500, options).ShouldBe("\"500\"");
            JsonSerializer.Deserialize<SimklTrendingSize>("\"500\"", options).ShouldBe(SimklTrendingSize.Top500);
            JsonSerializer.Deserialize<SimklTrendingSize>("\"\"", options).ShouldBe(SimklTrendingSize.Unspecified);
        }
    }
}
