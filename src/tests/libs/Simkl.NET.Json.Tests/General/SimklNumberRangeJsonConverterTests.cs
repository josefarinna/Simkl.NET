using System.Text.Json;

namespace SimklNET.Json.General
{
    public sealed class SimklNumberRangeJsonConverterTests
    {
        [Theory]
        [InlineData("0", 0U, 0U)]
        [InlineData("12", 12U, 12U)]
        [InlineData("[9,11]", 9U, 11U)]
        [InlineData("[ 2, 10 ]", 2U, 10U)]
        public void TestSimklNumberRangeJsonConverterRead(string json, uint first, uint last)
        {
            SimklNumberRange? range = TestUtility.DeserializeObject<SimklNumberRange>(json);

            range.ShouldNotBeNull();
            range.First.ShouldBe(first);
            range.Last.ShouldBe(last);
        }

        [Fact]
        public void TestSimklNumberRangeJsonConverterReadList()
        {
            SimklExternalTitlePart? part = TestUtility.DeserializeObject<SimklExternalTitlePart>(
                """{"ext_id":"74321","seasons":[0,[9,11]],"episodes":null}""");

            part.ShouldNotBeNull();
            part.Seasons.ShouldBe([new SimklNumberRange(0), new SimklNumberRange(9, 11)]);
            part.Episodes.ShouldBeNull();
        }

        [Theory]
        [InlineData("\"12\"")]
        [InlineData("true")]
        [InlineData("{}")]
        [InlineData("[]")]
        [InlineData("[9]")]
        [InlineData("[9,11,12]")]
        [InlineData("[9,\"11\"]")]
        public void TestSimklNumberRangeJsonConverterThrowsJsonException(string json)
            => Should.Throw<JsonException>(() => TestUtility.DeserializeObject<SimklNumberRange>(json));

        [Fact]
        public void TestSimklNumberRangeJsonConverterWrite()
        {
            TestUtility.SerializeObject(new SimklNumberRange(12)).ShouldBe("12");
            TestUtility.SerializeObject(new SimklNumberRange(9, 11)).ShouldBe("[9,11]");
            TestUtility.SerializeObject(new SimklExternalTitlePart { ExternalID = "74321", Seasons = [new SimklNumberRange(0), new SimklNumberRange(9, 11)] })
                .ShouldBe("""{"ext_id":"74321","seasons":[0,[9,11]]}""");
        }
    }
}
