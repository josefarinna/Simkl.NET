using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklWatchlistStatusTests
    {
        [Fact]
        public void TestSimklWatchlistStatusToJson()
        {
            SimklWatchlistStatus.Unspecified.ToJson().ShouldBeNull();
            SimklWatchlistStatus.Watching.ToJson().ShouldBe("watching");
            SimklWatchlistStatus.PlanToWatch.ToJson().ShouldBe("plantowatch");
            SimklWatchlistStatus.Completed.ToJson().ShouldBe("completed");
            SimklWatchlistStatus.Dropped.ToJson().ShouldBe("dropped");
            SimklWatchlistStatus.Hold.ToJson().ShouldBe("hold");
            SimklWatchlistStatus.Removed.ToJson().ShouldBe("removed");
            SimklWatchlistStatus.NotInteresting.ToJson().ShouldBe("notinteresting");
            ((SimklWatchlistStatus)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklWatchlistStatusFromJson()
        {
            "watching".ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.Watching);
            "plantowatch".ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.PlanToWatch);
            "completed".ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.Completed);
            "dropped".ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.Dropped);
            "hold".ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.Hold);
            "removed".ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.Removed);
            "notinteresting".ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.NotInteresting);

            string? nullValue = null;
            nullValue.ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.Unspecified);
            "invalid".ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.Unspecified);
            "".ToSimklWatchlistStatus().ShouldBe(SimklWatchlistStatus.Unspecified);
        }

        [Fact]
        public void TestSimklWatchlistStatusDisplayName()
        {
            SimklWatchlistStatus.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklWatchlistStatus.Watching.DisplayName().ShouldBe("Watching");
            SimklWatchlistStatus.PlanToWatch.DisplayName().ShouldBe("Plan to Watch");
            SimklWatchlistStatus.Completed.DisplayName().ShouldBe("Completed");
            SimklWatchlistStatus.Dropped.DisplayName().ShouldBe("Dropped");
            SimklWatchlistStatus.Hold.DisplayName().ShouldBe("On Hold");
            SimklWatchlistStatus.Removed.DisplayName().ShouldBe("Removed");
            SimklWatchlistStatus.NotInteresting.DisplayName().ShouldBe("Not Interested");
            ((SimklWatchlistStatus)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklWatchlistStatusToURI()
        {
            SimklWatchlistStatus.Watching.ToURI().ShouldBe("watching");
            SimklWatchlistStatus.PlanToWatch.ToURI().ShouldBe("plantowatch");
            SimklWatchlistStatus.Completed.ToURI().ShouldBe("completed");
            SimklWatchlistStatus.Dropped.ToURI().ShouldBe("dropped");
            SimklWatchlistStatus.Hold.ToURI().ShouldBe("hold");
            SimklWatchlistStatus.Removed.ToURI().ShouldBe("removed");
            SimklWatchlistStatus.NotInteresting.ToURI().ShouldBe("notinteresting");
        }

        [Fact]
        public void TestSimklWatchlistStatusJsonConverter()
        {
            var converter = new SimklWatchlistStatusJsonConverter();
            converter.CanConvert(typeof(SimklWatchlistStatus)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklWatchlistStatus.Watching, options).ShouldBe("\"watching\"");
            JsonSerializer.Deserialize<SimklWatchlistStatus>("\"watching\"", options).ShouldBe(SimklWatchlistStatus.Watching);
            JsonSerializer.Deserialize<SimklWatchlistStatus>("\"\"", options).ShouldBe(SimklWatchlistStatus.Unspecified);
        }
    }
}
