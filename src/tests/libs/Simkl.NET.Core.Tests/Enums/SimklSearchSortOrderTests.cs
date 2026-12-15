using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklSearchSortOrderTests
    {
        [Fact]
        public void TestSimklSearchSortOrderToJson()
        {
            SimklSearchSortOrder.Unspecified.ToJson().ShouldBeNull();
            SimklSearchSortOrder.Relevance.ToJson().ShouldBe("relevance");
            SimklSearchSortOrder.ReleaseDate.ToJson().ShouldBe("release-date");
            SimklSearchSortOrder.LastAirDate.ToJson().ShouldBe("last-air-date");
            SimklSearchSortOrder.Title.ToJson().ShouldBe("title");
            SimklSearchSortOrder.Rank.ToJson().ShouldBe("rank");
            ((SimklSearchSortOrder)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklSearchSortOrderFromJson()
        {
            "relevance".ToSimklSearchSortOrder().ShouldBe(SimklSearchSortOrder.Relevance);
            "release-date".ToSimklSearchSortOrder().ShouldBe(SimklSearchSortOrder.ReleaseDate);
            "last-air-date".ToSimklSearchSortOrder().ShouldBe(SimklSearchSortOrder.LastAirDate);
            "title".ToSimklSearchSortOrder().ShouldBe(SimklSearchSortOrder.Title);
            "rank".ToSimklSearchSortOrder().ShouldBe(SimklSearchSortOrder.Rank);

            string? nullValue = null;
            nullValue.ToSimklSearchSortOrder().ShouldBe(SimklSearchSortOrder.Unspecified);
            "invalid".ToSimklSearchSortOrder().ShouldBe(SimklSearchSortOrder.Unspecified);
            "".ToSimklSearchSortOrder().ShouldBe(SimklSearchSortOrder.Unspecified);
        }

        [Fact]
        public void TestSimklSearchSortOrderDisplayName()
        {
            SimklSearchSortOrder.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklSearchSortOrder.Relevance.DisplayName().ShouldBe("Relevance");
            SimklSearchSortOrder.ReleaseDate.DisplayName().ShouldBe("Release Date");
            SimklSearchSortOrder.LastAirDate.DisplayName().ShouldBe("Last Air Date");
            SimklSearchSortOrder.Title.DisplayName().ShouldBe("Title");
            SimklSearchSortOrder.Rank.DisplayName().ShouldBe("Rank");
            ((SimklSearchSortOrder)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklSearchSortOrderToURI()
        {
            SimklSearchSortOrder.Relevance.ToURI().ShouldBe("relevance");
            SimklSearchSortOrder.ReleaseDate.ToURI().ShouldBe("release-date");
            SimklSearchSortOrder.LastAirDate.ToURI().ShouldBe("last-air-date");
            SimklSearchSortOrder.Title.ToURI().ShouldBe("title");
            SimklSearchSortOrder.Rank.ToURI().ShouldBe("rank");
        }

        [Fact]
        public void TestSimklSearchSortOrderAsQuery()
        {
            SimklSearchSortOrder.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklSearchSortOrder.Relevance.AsQuery().ShouldBe("sort=relevance");
            SimklSearchSortOrder.Rank.AsQuery().ShouldBe("sort=rank");
        }

        [Fact]
        public void TestSimklSearchSortOrderJsonConverter()
        {
            var converter = new SimklSearchSortOrderJsonConverter();
            converter.CanConvert(typeof(SimklSearchSortOrder)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklSearchSortOrder.Rank, options).ShouldBe("\"rank\"");
            JsonSerializer.Deserialize<SimklSearchSortOrder>("\"rank\"", options).ShouldBe(SimklSearchSortOrder.Rank);
            JsonSerializer.Deserialize<SimklSearchSortOrder>("\"\"", options).ShouldBe(SimklSearchSortOrder.Unspecified);
        }
    }
}
