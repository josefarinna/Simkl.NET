using System.Text.Json;

namespace SimklNET.Json.General
{
    public sealed class SimklRatingValueJsonConverterTests
    {
        [Theory]
        [InlineData("8.6", 8.6f)]
        [InlineData("9", 9f)]
        [InlineData("0", 0f)]
        [InlineData("\"8.6\"", 8.6f)]
        [InlineData("\"-\"", null)]
        [InlineData("\"\"", null)]
        [InlineData("null", null)]
        [InlineData("\"NaN\"", null)]
        [InlineData("\"Infinity\"", null)]
        [InlineData("\"-Infinity\"", null)]
        [InlineData("\"1e50\"", null)]
        public void TestSimklRatingValueJsonConverterRead(string json, float? expected)
        {
            SimklRating? rating = TestUtility.DeserializeObject<SimklRating>($"{{\"rating\":{json},\"votes\":5}}");

            rating.ShouldNotBeNull();
            rating.Rating.ShouldBe(expected);
            rating.Votes.ShouldBe(5U);

            // A rating that was read can always be written: JSON has no NaN or infinity.
            Should.NotThrow(() => TestUtility.SerializeObject(rating));
        }

        [Theory]
        [InlineData("true")]
        [InlineData("false")]
        [InlineData("{}")]
        public void TestSimklRatingValueJsonConverterThrowsJsonException(string json)
            => Should.Throw<JsonException>(() => TestUtility.DeserializeObject<SimklRating>($"{{\"rating\":{json}}}"));

        [Fact]
        public void TestSimklRatingValueJsonConverterWrite()
        {
            TestUtility.SerializeObject(new SimklRating { Rating = 8.5f, Votes = 5 }).ShouldBe("{\"rating\":8.5,\"votes\":5}");
            TestUtility.SerializeObject(new SimklRating { Votes = 5 }).ShouldBe("{\"votes\":5}");
        }

        [Fact]
        public void TestSimklRatingValueJsonConverterWriteNull()
        {
            using var stream = new System.IO.MemoryStream();

            using (var writer = new Utf8JsonWriter(stream))
            {
                new SimklRatingValueJsonConverter().Write(writer, null, Constants.Json.JsonOptions);
            }

            System.Text.Encoding.UTF8.GetString(stream.ToArray()).ShouldBe("null");
        }
    }
}
