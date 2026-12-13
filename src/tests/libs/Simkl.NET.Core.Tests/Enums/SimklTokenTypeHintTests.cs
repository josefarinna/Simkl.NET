using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklTokenTypeHintTests
    {
        [Fact]
        public void TestSimklTokenTypeHintToJson()
        {
            SimklTokenTypeHint.Unspecified.ToJson().ShouldBeNull();
            SimklTokenTypeHint.AccessToken.ToJson().ShouldBe("access_token");
            SimklTokenTypeHint.RefreshToken.ToJson().ShouldBe("refresh_token");
            ((SimklTokenTypeHint)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklTokenTypeHintFromJson()
        {
            "access_token".ToSimklTokenTypeHint().ShouldBe(SimklTokenTypeHint.AccessToken);
            "refresh_token".ToSimklTokenTypeHint().ShouldBe(SimklTokenTypeHint.RefreshToken);

            string? nullValue = null;
            nullValue.ToSimklTokenTypeHint().ShouldBe(SimklTokenTypeHint.Unspecified);
            "invalid".ToSimklTokenTypeHint().ShouldBe(SimklTokenTypeHint.Unspecified);
            "".ToSimklTokenTypeHint().ShouldBe(SimklTokenTypeHint.Unspecified);
        }

        [Fact]
        public void TestSimklTokenTypeHintDisplayName()
        {
            SimklTokenTypeHint.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklTokenTypeHint.AccessToken.DisplayName().ShouldBe("Access Token");
            SimklTokenTypeHint.RefreshToken.DisplayName().ShouldBe("Refresh Token");
            ((SimklTokenTypeHint)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklTokenTypeHintJsonConverter()
        {
            var converter = new SimklTokenTypeHintJsonConverter();
            converter.CanConvert(typeof(SimklTokenTypeHint)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklTokenTypeHint.RefreshToken, options).ShouldBe("\"refresh_token\"");
            JsonSerializer.Deserialize<SimklTokenTypeHint>("\"access_token\"", options).ShouldBe(SimklTokenTypeHint.AccessToken);
            JsonSerializer.Deserialize<SimklTokenTypeHint>("\"\"", options).ShouldBe(SimklTokenTypeHint.Unspecified);
        }
    }
}