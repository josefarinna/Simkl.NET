using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklAiringSortOrderTests
    {
        [Fact]
        public void TestSimklAiringSortOrderToJson()
        {
            SimklAiringSortOrder.Unspecified.ToJson().ShouldBeNull();
            SimklAiringSortOrder.Time.ToJson().ShouldBe("time");
            SimklAiringSortOrder.Rank.ToJson().ShouldBe("rank");
            SimklAiringSortOrder.Popularity.ToJson().ShouldBe("popularity");
            ((SimklAiringSortOrder)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklAiringSortOrderFromJson()
        {
            "time".ToSimklAiringSortOrder().ShouldBe(SimklAiringSortOrder.Time);
            "rank".ToSimklAiringSortOrder().ShouldBe(SimklAiringSortOrder.Rank);
            "popularity".ToSimklAiringSortOrder().ShouldBe(SimklAiringSortOrder.Popularity);

            string? nullValue = null;
            nullValue.ToSimklAiringSortOrder().ShouldBe(SimklAiringSortOrder.Unspecified);
            "invalid".ToSimklAiringSortOrder().ShouldBe(SimklAiringSortOrder.Unspecified);
            "".ToSimklAiringSortOrder().ShouldBe(SimklAiringSortOrder.Unspecified);
        }

        [Fact]
        public void TestSimklAiringSortOrderDisplayName()
        {
            SimklAiringSortOrder.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklAiringSortOrder.Time.DisplayName().ShouldBe("Time");
            SimklAiringSortOrder.Rank.DisplayName().ShouldBe("Rank");
            SimklAiringSortOrder.Popularity.DisplayName().ShouldBe("Popularity");
            ((SimklAiringSortOrder)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklAiringSortOrderToURI()
        {
            SimklAiringSortOrder.Time.ToURI().ShouldBe("time");
            SimklAiringSortOrder.Rank.ToURI().ShouldBe("rank");
            SimklAiringSortOrder.Popularity.ToURI().ShouldBe("popularity");
        }

        [Fact]
        public void TestSimklAiringSortOrderAsQuery()
        {
            SimklAiringSortOrder.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklAiringSortOrder.Time.AsQuery().ShouldBe("sort=time");
            SimklAiringSortOrder.Rank.AsQuery().ShouldBe("sort=rank");
            SimklAiringSortOrder.Popularity.AsQuery().ShouldBe("sort=popularity");

            // A value of no member has no query, instead of an empty one ("sort=").
            ((SimklAiringSortOrder)99).AsQuery().ShouldBe(string.Empty);
        }

        [Fact]
        public void TestSimklAiringSortOrderJsonConverter()
        {
            var converter = new SimklAiringSortOrderJsonConverter();
            converter.CanConvert(typeof(SimklAiringSortOrder)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = TestUtility.CreateConverterOptions(converter);

            JsonSerializer.Serialize(SimklAiringSortOrder.Time, options).ShouldBe("\"time\"");
            JsonSerializer.Deserialize<SimklAiringSortOrder>("\"time\"", options).ShouldBe(SimklAiringSortOrder.Time);
            JsonSerializer.Deserialize<SimklAiringSortOrder>("\"\"", options).ShouldBe(SimklAiringSortOrder.Unspecified);
        }
    }
}
