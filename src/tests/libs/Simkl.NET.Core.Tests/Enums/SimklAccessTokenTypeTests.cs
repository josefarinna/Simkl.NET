using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklAccessTokenTypeTests
    {
        [Fact]
        public void TestSimklAccessTokenTypeToJson()
        {
            SimklAccessTokenType.Unspecified.ToJson().ShouldBeNull();
            SimklAccessTokenType.Bearer.ToJson().ShouldBe("Bearer");
            ((SimklAccessTokenType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklAccessTokenTypeFromJson()
        {
            "unspecified".ToSimklAccessTokenType().ShouldBe(SimklAccessTokenType.Unspecified);
            "Bearer".ToSimklAccessTokenType().ShouldBe(SimklAccessTokenType.Bearer);

            string? nullValue = null;
            nullValue.ToSimklAccessTokenType().ShouldBe(SimklAccessTokenType.Unspecified);
            "invalid".ToSimklAccessTokenType().ShouldBe(SimklAccessTokenType.Unspecified);
            "".ToSimklAccessTokenType().ShouldBe(SimklAccessTokenType.Unspecified);
        }

        [Fact]
        public void TestSimklAccessTokenTypeDisplayName()
        {
            SimklAccessTokenType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklAccessTokenType.Bearer.DisplayName().ShouldBe("Bearer");
            ((SimklAccessTokenType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklAccessTokenTypeJsonConverter()
        {
            var converter = new SimklAccessTokenTypeJsonConverter();
            converter.CanConvert(typeof(SimklAccessTokenType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklAccessTokenType.Bearer, options).ShouldBe("\"Bearer\"");
            JsonSerializer.Deserialize<SimklAccessTokenType>("\"Bearer\"", options).ShouldBe(SimklAccessTokenType.Bearer);
            JsonSerializer.Deserialize<SimklAccessTokenType>("\"\"", options).ShouldBe(SimklAccessTokenType.Unspecified);
        }
    }
}
