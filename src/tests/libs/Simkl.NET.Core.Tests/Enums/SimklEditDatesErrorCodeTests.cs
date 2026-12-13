using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklEditDatesErrorCodeTests
    {
        [Fact]
        public void TestSimklEditDatesErrorCodeToJson()
        {
            SimklEditDatesErrorCode.Unspecified.ToJson().ShouldBeNull();
            SimklEditDatesErrorCode.NotCompleted.ToJson().ShouldBe("not_completed");
            SimklEditDatesErrorCode.TooSoon.ToJson().ShouldBe("too_soon");
            SimklEditDatesErrorCode.BeforeOriginal.ToJson().ShouldBe("before_original");
            ((SimklEditDatesErrorCode)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklEditDatesErrorCodeFromJson()
        {
            "not_completed".ToSimklEditDatesErrorCode().ShouldBe(SimklEditDatesErrorCode.NotCompleted);
            "too_soon".ToSimklEditDatesErrorCode().ShouldBe(SimklEditDatesErrorCode.TooSoon);
            "before_original".ToSimklEditDatesErrorCode().ShouldBe(SimklEditDatesErrorCode.BeforeOriginal);

            string? nullValue = null;
            nullValue.ToSimklEditDatesErrorCode().ShouldBe(SimklEditDatesErrorCode.Unspecified);
            "invalid".ToSimklEditDatesErrorCode().ShouldBe(SimklEditDatesErrorCode.Unspecified);
            "".ToSimklEditDatesErrorCode().ShouldBe(SimklEditDatesErrorCode.Unspecified);
        }

        [Fact]
        public void TestSimklEditDatesErrorCodeDisplayName()
        {
            SimklEditDatesErrorCode.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklEditDatesErrorCode.NotCompleted.DisplayName().ShouldBe("Not Completed");
            SimklEditDatesErrorCode.TooSoon.DisplayName().ShouldBe("Too Soon");
            SimklEditDatesErrorCode.BeforeOriginal.DisplayName().ShouldBe("Before Original");
            ((SimklEditDatesErrorCode)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklEditDatesErrorCodeJsonConverter()
        {
            var converter = new SimklEditDatesErrorCodeJsonConverter();
            converter.CanConvert(typeof(SimklEditDatesErrorCode)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklEditDatesErrorCode.NotCompleted, options).ShouldBe("\"not_completed\"");
            JsonSerializer.Deserialize<SimklEditDatesErrorCode>("\"not_completed\"", options).ShouldBe(SimklEditDatesErrorCode.NotCompleted);
            JsonSerializer.Deserialize<SimklEditDatesErrorCode>("\"\"", options).ShouldBe(SimklEditDatesErrorCode.Unspecified);
        }
    }
}
