using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklGenresSortOrderTests
    {
        [Fact]
        public void TestSimklGenresSortOrderToJson()
        {
            SimklGenresSortOrder.Unspecified.ToJson().ShouldBeNull();
            SimklGenresSortOrder.PopularThisWeek.ToJson().ShouldBe("popular-this-week");
            SimklGenresSortOrder.PopularThisMonth.ToJson().ShouldBe("popular-this-month");
            SimklGenresSortOrder.PopularAllTime.ToJson().ShouldBe("popular-all-time");
            SimklGenresSortOrder.Rank.ToJson().ShouldBe("rank");
            SimklGenresSortOrder.ReleaseDate.ToJson().ShouldBe("release-date");
            SimklGenresSortOrder.Voted.ToJson().ShouldBe("voted");
            SimklGenresSortOrder.Watched.ToJson().ShouldBe("watched");
            ((SimklGenresSortOrder)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklGenresSortOrderFromJson()
        {
            "popular-this-week".ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.PopularThisWeek);
            "popular-this-month".ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.PopularThisMonth);
            "popular-all-time".ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.PopularAllTime);
            "rank".ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.Rank);
            "release-date".ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.ReleaseDate);
            "voted".ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.Voted);
            "watched".ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.Watched);

            string? nullValue = null;
            nullValue.ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.Unspecified);
            "invalid".ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.Unspecified);
            "".ToSimklGenresSortOrder().ShouldBe(SimklGenresSortOrder.Unspecified);
        }

        [Fact]
        public void TestSimklGenresSortOrderDisplayName()
        {
            SimklGenresSortOrder.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklGenresSortOrder.PopularThisWeek.DisplayName().ShouldBe("Popular This Week");
            SimklGenresSortOrder.PopularThisMonth.DisplayName().ShouldBe("Popular This Month");
            SimklGenresSortOrder.PopularAllTime.DisplayName().ShouldBe("Popular All Time");
            SimklGenresSortOrder.Rank.DisplayName().ShouldBe("Rank");
            SimklGenresSortOrder.ReleaseDate.DisplayName().ShouldBe("Release Date");
            SimklGenresSortOrder.Voted.DisplayName().ShouldBe("Voted");
            SimklGenresSortOrder.Watched.DisplayName().ShouldBe("Watched");
            ((SimklGenresSortOrder)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklGenresSortOrderToURI()
        {
            SimklGenresSortOrder.PopularThisWeek.ToURI().ShouldBe("popular-this-week");
            SimklGenresSortOrder.PopularThisMonth.ToURI().ShouldBe("popular-this-month");
            SimklGenresSortOrder.PopularAllTime.ToURI().ShouldBe("popular-all-time");
            SimklGenresSortOrder.Rank.ToURI().ShouldBe("rank");
            SimklGenresSortOrder.ReleaseDate.ToURI().ShouldBe("release-date");
            SimklGenresSortOrder.Voted.ToURI().ShouldBe("voted");
            SimklGenresSortOrder.Watched.ToURI().ShouldBe("watched");
            SimklGenresSortOrder.Unspecified.AsPathParameter().ShouldBeEmpty();
        }

        [Fact]
        public void TestSimklGenresSortOrderJsonConverter()
        {
            var converter = new SimklGenresSortOrderJsonConverter();
            converter.CanConvert(typeof(SimklGenresSortOrder)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklGenresSortOrder.PopularThisWeek, options).ShouldBe("\"popular-this-week\"");
            JsonSerializer.Deserialize<SimklGenresSortOrder>("\"popular-this-week\"", options).ShouldBe(SimklGenresSortOrder.PopularThisWeek);
            JsonSerializer.Deserialize<SimklGenresSortOrder>("\"\"", options).ShouldBe(SimklGenresSortOrder.Unspecified);
        }
    }
}
