using System.Text.Json;

namespace SimklNET.Json.General
{
    public sealed class SimklDataDateTimeJsonConverterTests
    {
        private static readonly JsonSerializerOptions s_options = TestUtility.CreateConverterOptions(new SimklDataDateTimeJsonConverter());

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

        [Fact]
        public void TestWritesDatesWithoutKindAsUTC()
            => JsonSerializer.Serialize<DateTime?>(new DateTime(2026, 12, 11, 5, 30, 0, DateTimeKind.Unspecified), s_options)
                .ShouldBe("\"2026-12-11T05:30:00Z\"");

        [Fact]
        public void TestWritesLocalDatesInUTC()
        {
            var localDateTime = new DateTime(2026, 12, 11, 5, 30, 0, DateTimeKind.Local);

            JsonSerializer.Serialize<DateTime?>(localDateTime, s_options)
                .ShouldBe($"\"{localDateTime.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", System.Globalization.CultureInfo.InvariantCulture)}\"");
        }

        [Fact]
        public void TestReadsDatesWithOffsetInUTC()
        {
            DateTime? dateTime = JsonSerializer.Deserialize<DateTime?>("\"2024-05-01T18:00:00-05:00\"", s_options);

            dateTime.ShouldBe(new DateTime(2024, 5, 1, 23, 0, 0, DateTimeKind.Utc));
            dateTime!.Value.Kind.ShouldBe(DateTimeKind.Utc);
        }
    }
}
