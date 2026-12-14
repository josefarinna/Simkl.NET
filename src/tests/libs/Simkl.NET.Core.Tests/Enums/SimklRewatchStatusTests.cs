using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklRewatchStatusTests
    {
        [Fact]
        public void TestSimklRewatchStatusToJson()
        {
            SimklRewatchStatus.Unspecified.ToJson().ShouldBeNull();
            SimklRewatchStatus.Active.ToJson().ShouldBe("active");
            SimklRewatchStatus.Completed.ToJson().ShouldBe("completed");
            SimklRewatchStatus.Closed.ToJson().ShouldBe("closed");
            SimklRewatchStatus.FirstWatch.ToJson().ShouldBe("first_watch");
            SimklRewatchStatus.TooSoon.ToJson().ShouldBe("too_soon");
            SimklRewatchStatus.NotEligible.ToJson().ShouldBe("not_eligible");
            SimklRewatchStatus.ProRequired.ToJson().ShouldBe("pro_required");
            ((SimklRewatchStatus)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklRewatchStatusFromJson()
        {
            "active".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.Active);
            "completed".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.Completed);
            "closed".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.Closed);
            "first_watch".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.FirstWatch);
            "too_soon".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.TooSoon);
            "not_eligible".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.NotEligible);
            "pro_required".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.ProRequired);

            string? nullValue = null;
            nullValue.ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.Unspecified);
            "invalid".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.Unspecified);
            "".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.Unspecified);
        }

        [Fact]
        public void TestSimklRewatchStatusDisplayName()
        {
            SimklRewatchStatus.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklRewatchStatus.Active.DisplayName().ShouldBe("Active");
            SimklRewatchStatus.Completed.DisplayName().ShouldBe("Completed");
            SimklRewatchStatus.Closed.DisplayName().ShouldBe("Closed");
            SimklRewatchStatus.FirstWatch.DisplayName().ShouldBe("First Watch");
            SimklRewatchStatus.TooSoon.DisplayName().ShouldBe("Too Soon");
            SimklRewatchStatus.NotEligible.DisplayName().ShouldBe("Not Eligible");
            SimklRewatchStatus.ProRequired.DisplayName().ShouldBe("PRO Required");
            ((SimklRewatchStatus)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklRewatchStatusJsonConverter()
        {
            var converter = new SimklRewatchStatusJsonConverter();
            converter.CanConvert(typeof(SimklRewatchStatus)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklRewatchStatus.Active, options).ShouldBe("\"active\"");
            JsonSerializer.Deserialize<SimklRewatchStatus>("\"active\"", options).ShouldBe(SimklRewatchStatus.Active);
            JsonSerializer.Deserialize<SimklRewatchStatus>("\"\"", options).ShouldBe(SimklRewatchStatus.Unspecified);
        }
    }
}
