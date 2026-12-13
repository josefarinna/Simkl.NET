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
            ((SimklRewatchStatus)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklRewatchStatusFromJson()
        {
            "active".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.Active);
            "completed".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.Completed);
            "closed".ToSimklRewatchStatus().ShouldBe(SimklRewatchStatus.Closed);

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
