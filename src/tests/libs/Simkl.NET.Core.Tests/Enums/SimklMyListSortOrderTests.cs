using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklMyListSortOrderTests
    {
        [Fact]
        public void TestSimklMyListSortOrderToJson()
        {
            SimklMyListSortOrder.Unspecified.ToJson().ShouldBeNull();
            SimklMyListSortOrder.LastAired.ToJson().ShouldBe("last_aired");
            SimklMyListSortOrder.LastWatched.ToJson().ShouldBe("last_watched");
            ((SimklMyListSortOrder)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklMyListSortOrderFromJson()
        {
            "last_aired".ToSimklMyListSortOrder().ShouldBe(SimklMyListSortOrder.LastAired);
            "last_watched".ToSimklMyListSortOrder().ShouldBe(SimklMyListSortOrder.LastWatched);

            string? nullValue = null;
            nullValue.ToSimklMyListSortOrder().ShouldBe(SimklMyListSortOrder.Unspecified);
            "invalid".ToSimklMyListSortOrder().ShouldBe(SimklMyListSortOrder.Unspecified);
            "".ToSimklMyListSortOrder().ShouldBe(SimklMyListSortOrder.Unspecified);
        }

        [Fact]
        public void TestSimklMyListSortOrderDisplayName()
        {
            SimklMyListSortOrder.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklMyListSortOrder.LastAired.DisplayName().ShouldBe("Last Aired");
            SimklMyListSortOrder.LastWatched.DisplayName().ShouldBe("Last Watched");
            ((SimklMyListSortOrder)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklMyListSortOrderJsonConverter()
        {
            var converter = new SimklMyListSortOrderJsonConverter();
            converter.CanConvert(typeof(SimklMyListSortOrder)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklMyListSortOrder.LastWatched, options).ShouldBe("\"last_watched\"");
            JsonSerializer.Deserialize<SimklMyListSortOrder>("\"last_watched\"", options).ShouldBe(SimklMyListSortOrder.LastWatched);
            JsonSerializer.Deserialize<SimklMyListSortOrder>("\"\"", options).ShouldBe(SimklMyListSortOrder.Unspecified);
        }
    }
}
