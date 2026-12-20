using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace SimklNET.Json.General
{
    public sealed class SimklDataDateTimeJsonConverterTests
    {
        // The converter alone, with reflection for DateTime?, which is enabled explicitly, because the tests run without the reflection of System.Text.Json.
        private static readonly JsonSerializerOptions s_options = new()
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            Converters = { new SimklDataDateTimeJsonConverter() }
        };

        [Theory]
        [InlineData("\"2026-12-13T05:00:00Z\"", "2026-12-13T05:00:00Z")]
        [InlineData("\"2026-12-05\"", "2026-12-05T00:00:00Z")]
        [InlineData("\"12/11/2026\"", "2026-12-11T00:00:00Z")]
        [InlineData("\"7/4/2026\"", "2026-07-04T00:00:00Z")]
        public void TestReadsDates(string json, string expectedDateTime)
        {
            DateTime? value = JsonSerializer.Deserialize<DateTime?>(json, s_options);

            value.ShouldBe(TestUtility.ParseUTCDateTime(expectedDateTime));
            value!.Value.Kind.ShouldBe(DateTimeKind.Utc);
        }

        [Theory]
        [InlineData("null")]
        [InlineData("\"\"")]
        [InlineData("\" \"")]
        [InlineData("\"not a date\"")]
        public void TestReadsMissingOrInvalidDatesAsNull(string json)
            => JsonSerializer.Deserialize<DateTime?>(json, s_options).ShouldBeNull();

        [Fact]
        public void TestThrowsOnUnexpectedToken()
            => Should.Throw<JsonException>(() => JsonSerializer.Deserialize<DateTime?>("123", s_options));

        [Fact]
        public void TestWritesDates()
        {
            JsonSerializer.Serialize<DateTime?>(TestUtility.ParseUTCDateTime("2026-12-11T00:00:00Z"), s_options).ShouldBe("\"2026-12-11T00:00:00Z\"");
            JsonSerializer.Serialize<DateTime?>(null, s_options).ShouldBe("null");
        }
    }
}
