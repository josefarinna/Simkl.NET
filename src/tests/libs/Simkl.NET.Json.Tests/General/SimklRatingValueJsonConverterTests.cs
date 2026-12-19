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
        public void TestSimklRatingValueJsonConverterRead(string json, float? expected)
        {
            SimklRating? rating = JsonSerializer.Deserialize<SimklRating>($"{{\"rating\":{json},\"votes\":5}}", Constants.Json.JsonOptions);

            rating.ShouldNotBeNull();
            rating.Rating.ShouldBe(expected);
            rating.Votes.ShouldBe(5U);
        }

        [Fact]
        public void TestSimklRatingValueJsonConverterThrowsJsonException()
            => Should.Throw<JsonException>(() => JsonSerializer.Deserialize<SimklRating>("{\"rating\":true}", Constants.Json.JsonOptions));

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
