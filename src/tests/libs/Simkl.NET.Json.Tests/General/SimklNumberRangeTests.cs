namespace SimklNET.Json.General
{
    public sealed class SimklNumberRangeTests
    {
        [Fact]
        public void TestSimklNumberRangeDefaultConstructor()
        {
            var range = new SimklNumberRange();

            range.First.ShouldBe(0U);
            range.Last.ShouldBe(0U);
            range.IsSingleNumber.ShouldBeTrue();
        }

        [Fact]
        public void TestSimklNumberRangeSingleNumberConstructor()
        {
            var range = new SimklNumberRange(12);

            range.First.ShouldBe(12U);
            range.Last.ShouldBe(12U);
            range.IsSingleNumber.ShouldBeTrue();
            range.ShouldBe(new SimklNumberRange(12, 12));
        }

        [Fact]
        public void TestSimklNumberRangeRangeConstructor()
        {
            var range = new SimklNumberRange(9, 11);

            range.First.ShouldBe(9U);
            range.Last.ShouldBe(11U);
            range.IsSingleNumber.ShouldBeFalse();
        }

        [Theory]
        [InlineData(8U, false)]
        [InlineData(9U, true)]
        [InlineData(10U, true)]
        [InlineData(11U, true)]
        [InlineData(12U, false)]
        public void TestSimklNumberRangeContains(uint number, bool expected)
            => new SimklNumberRange(9, 11).Contains(number).ShouldBe(expected);
    }
}
