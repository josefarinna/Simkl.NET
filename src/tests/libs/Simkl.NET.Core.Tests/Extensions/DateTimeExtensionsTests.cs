namespace SimklNET.Extensions
{
    public sealed class DateTimeExtensionsTests
    {
        [Fact]
        public void TestToSimklLongDateTimeString()
            => new DateTime(2026, 12, 19, 16, 45, 11, 123, DateTimeKind.Utc).ToSimklLongDateTimeString().ShouldBe("2026-12-19T16:45:11.123Z");

        [Fact]
        public void TestToSimklLongDateTimeStringConvertsToUTC()
        {
            var localDateTime = new DateTime(2026, 12, 19, 16, 45, 11, DateTimeKind.Local);
            localDateTime.ToSimklLongDateTimeString().ShouldBe(localDateTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", System.Globalization.CultureInfo.InvariantCulture));
        }

        [Fact]
        public void TestToSimklLongDateTimeStringReadsTimeWithoutKindAsUTC()
            => new DateTime(2026, 12, 19, 16, 45, 11, 123, DateTimeKind.Unspecified).ToSimklLongDateTimeString().ShouldBe("2026-12-19T16:45:11.123Z");

        [Fact]
        public void TestToSimklCacheEfficientLongDateTimeString()
            => new DateTime(2026, 2, 3, 4, 45, 11, DateTimeKind.Utc).ToSimklCacheEfficientLongDateTimeString().ShouldBe("2026-02-03T04:00:00Z");

        [Fact]
        public void TestToSimklCacheEfficientLongDateTimeStringReadsTimeWithoutKindAsUTC()
            => new DateTime(2026, 2, 3, 4, 45, 11, DateTimeKind.Unspecified).ToSimklCacheEfficientLongDateTimeString().ShouldBe("2026-02-03T04:00:00Z");

        [Theory]
        [InlineData(DateTimeKind.Utc)]
        [InlineData(DateTimeKind.Unspecified)]
        public void TestToSimklUniversalTimeKeepsTimeOfUTCAndTimeWithoutKind(DateTimeKind kind)
        {
            DateTime dateTime = new DateTime(2026, 2, 3, 4, 45, 11, kind).ToSimklUniversalTime();

            dateTime.ShouldBe(new DateTime(2026, 2, 3, 4, 45, 11, DateTimeKind.Utc));
            dateTime.Kind.ShouldBe(DateTimeKind.Utc);
        }

        [Fact]
        public void TestToSimklUniversalTimeConvertsLocalTime()
        {
            var localDateTime = new DateTime(2026, 2, 3, 4, 45, 11, DateTimeKind.Local);
            localDateTime.ToSimklUniversalTime().ShouldBe(localDateTime.ToUniversalTime());
        }
    }
}
