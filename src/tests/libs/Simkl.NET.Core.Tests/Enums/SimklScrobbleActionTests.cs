using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklScrobbleActionTests
    {
        [Fact]
        public void TestSimklScrobbleActionToJson()
        {
            SimklScrobbleAction.Unspecified.ToJson().ShouldBeNull();
            SimklScrobbleAction.Start.ToJson().ShouldBe("start");
            SimklScrobbleAction.Pause.ToJson().ShouldBe("pause");
            SimklScrobbleAction.Scrobble.ToJson().ShouldBe("scrobble");
            SimklScrobbleAction.Checkin.ToJson().ShouldBe("checkin");
            SimklScrobbleAction.Cancel.ToJson().ShouldBe("cancel");
            ((SimklScrobbleAction)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklScrobbleActionFromJson()
        {
            "start".ToSimklScrobbleAction().ShouldBe(SimklScrobbleAction.Start);
            "pause".ToSimklScrobbleAction().ShouldBe(SimklScrobbleAction.Pause);
            "scrobble".ToSimklScrobbleAction().ShouldBe(SimklScrobbleAction.Scrobble);
            "checkin".ToSimklScrobbleAction().ShouldBe(SimklScrobbleAction.Checkin);
            "cancel".ToSimklScrobbleAction().ShouldBe(SimklScrobbleAction.Cancel);

            string? nullValue = null;
            nullValue.ToSimklScrobbleAction().ShouldBe(SimklScrobbleAction.Unspecified);
            "invalid".ToSimklScrobbleAction().ShouldBe(SimklScrobbleAction.Unspecified);
            "".ToSimklScrobbleAction().ShouldBe(SimklScrobbleAction.Unspecified);
        }

        [Fact]
        public void TestSimklScrobbleActionDisplayName()
        {
            SimklScrobbleAction.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklScrobbleAction.Start.DisplayName().ShouldBe("Start");
            SimklScrobbleAction.Pause.DisplayName().ShouldBe("Pause");
            SimklScrobbleAction.Scrobble.DisplayName().ShouldBe("Scrobble");
            SimklScrobbleAction.Checkin.DisplayName().ShouldBe("Checkin");
            SimklScrobbleAction.Cancel.DisplayName().ShouldBe("Cancel");
            ((SimklScrobbleAction)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklScrobbleActionJsonConverter()
        {
            var converter = new SimklScrobbleActionJsonConverter();
            converter.CanConvert(typeof(SimklScrobbleAction)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = TestUtility.CreateConverterOptions(converter);

            JsonSerializer.Serialize(SimklScrobbleAction.Scrobble, options).ShouldBe("\"scrobble\"");
            JsonSerializer.Deserialize<SimklScrobbleAction>("\"scrobble\"", options).ShouldBe(SimklScrobbleAction.Scrobble);
            JsonSerializer.Deserialize<SimklScrobbleAction>("\"\"", options).ShouldBe(SimklScrobbleAction.Unspecified);
        }
    }
}
