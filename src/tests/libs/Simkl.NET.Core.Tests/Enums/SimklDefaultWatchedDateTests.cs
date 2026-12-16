using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklDefaultWatchedDateTests
    {
        [Fact]
        public void TestSimklDefaultWatchedDateToJson()
        {
            SimklDefaultWatchedDate.Unspecified.ToJson().ShouldBeNull();
            SimklDefaultWatchedDate.Ask.ToJson().ShouldBe("ask");
            SimklDefaultWatchedDate.Now.ToJson().ShouldBe("now");
            SimklDefaultWatchedDate.Released.ToJson().ShouldBe("released");
            SimklDefaultWatchedDate.Unknown.ToJson().ShouldBe("unknown");
            ((SimklDefaultWatchedDate)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklDefaultWatchedDateFromJson()
        {
            "ask".ToSimklDefaultWatchedDate().ShouldBe(SimklDefaultWatchedDate.Ask);
            "now".ToSimklDefaultWatchedDate().ShouldBe(SimklDefaultWatchedDate.Now);
            "released".ToSimklDefaultWatchedDate().ShouldBe(SimklDefaultWatchedDate.Released);
            "unknown".ToSimklDefaultWatchedDate().ShouldBe(SimklDefaultWatchedDate.Unknown);

            string? nullValue = null;
            nullValue.ToSimklDefaultWatchedDate().ShouldBe(SimklDefaultWatchedDate.Unspecified);
            "invalid".ToSimklDefaultWatchedDate().ShouldBe(SimklDefaultWatchedDate.Unspecified);
            "".ToSimklDefaultWatchedDate().ShouldBe(SimklDefaultWatchedDate.Unspecified);
        }

        [Fact]
        public void TestSimklDefaultWatchedDateDisplayName()
        {
            SimklDefaultWatchedDate.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklDefaultWatchedDate.Ask.DisplayName().ShouldBe("Ask");
            SimklDefaultWatchedDate.Now.DisplayName().ShouldBe("Now");
            SimklDefaultWatchedDate.Released.DisplayName().ShouldBe("Released");
            SimklDefaultWatchedDate.Unknown.DisplayName().ShouldBe("Unknown");
            ((SimklDefaultWatchedDate)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklDefaultWatchedDateJsonConverter()
        {
            var converter = new SimklDefaultWatchedDateJsonConverter();
            converter.CanConvert(typeof(SimklDefaultWatchedDate)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklDefaultWatchedDate.Unknown, options).ShouldBe("\"unknown\"");
            JsonSerializer.Deserialize<SimklDefaultWatchedDate>("\"unknown\"", options).ShouldBe(SimklDefaultWatchedDate.Unknown);
            JsonSerializer.Deserialize<SimklDefaultWatchedDate>("\"\"", options).ShouldBe(SimklDefaultWatchedDate.Unspecified);
        }
    }
}
