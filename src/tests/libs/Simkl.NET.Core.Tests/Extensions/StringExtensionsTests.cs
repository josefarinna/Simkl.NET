namespace SimklNET.Extensions
{
    public sealed class StringExtensionsTests
    {
        [Theory]
        [InlineData("", 0)]
        [InlineData("one", 1)]
        [InlineData("one two", 2)]
        [InlineData("one, two. three: four; five\nsix\tseven", 7)]
        [InlineData("  one  ,  two  ", 2)]
        public void TestWordCount(string value, int expected)
            => value.WordCount().ShouldBe(expected);

        [Theory]
        [InlineData("one two", true)]
        [InlineData("one\ttwo", true)]
        [InlineData("one\r\ntwo", true)]
        [InlineData("one\u00A0two", true)]
        [InlineData("one", false)]
        [InlineData("", false)]
        public void TestContainsWhiteSpace(string value, bool expected)
            => value.ContainsWhiteSpace().ShouldBe(expected);

        [Theory]
        [InlineData(".", true)]
        [InlineData("..", true)]
        [InlineData("...", false)]
        [InlineData("a.b", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void TestIsDotSegment(string? value, bool expected)
            => value.IsDotSegment().ShouldBe(expected);

        [Theory]
        [InlineData("science-fiction", "science-fiction")]
        [InlineData("2010s", "2010s")]
        [InlineData("1,2,10", "1,2,10")]
        [InlineData("drama/../../sync", "drama%2F..%2F..%2Fsync")]
        [InlineData("a?b=c&d#e", "a%3Fb%3Dc%26d%23e")]
        [InlineData("a b\tc\r\nd", "a%20b%09c%0D%0Ad")]
        [InlineData("a\\b", "a%5Cb")]
        [InlineData("café", "caf%C3%A9")]
        public void TestToPathSegment(string value, string expected)
            => value.ToPathSegment().ShouldBe(expected);
    }
}
