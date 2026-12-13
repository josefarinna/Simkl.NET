using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklAccessTokenGrantTypeTests
    {
        [Fact]
        public void TestSimklAccessTokenGrantTypeToJson()
        {
            SimklAccessTokenGrantType.Unspecified.ToJson().ShouldBeNull();
            SimklAccessTokenGrantType.AuthorizationCode.ToJson().ShouldBe("authorization_code");
            SimklAccessTokenGrantType.RefreshToken.ToJson().ShouldBe("refresh_token");
            SimklAccessTokenGrantType.DeviceCode.ToJson().ShouldBe("urn:ietf:params:oauth:grant-type:device_code");
            ((SimklAccessTokenGrantType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklAccessTokenGrantTypeFromJson()
        {
            "unspecified".ToSimklAccessTokenGrantType().ShouldBe(SimklAccessTokenGrantType.Unspecified);
            "authorization_code".ToSimklAccessTokenGrantType().ShouldBe(SimklAccessTokenGrantType.AuthorizationCode);
            "refresh_token".ToSimklAccessTokenGrantType().ShouldBe(SimklAccessTokenGrantType.RefreshToken);
            "urn:ietf:params:oauth:grant-type:device_code".ToSimklAccessTokenGrantType().ShouldBe(SimklAccessTokenGrantType.DeviceCode);

            string? nullValue = null;
            nullValue.ToSimklAccessTokenGrantType().ShouldBe(SimklAccessTokenGrantType.Unspecified);
            "invalid".ToSimklAccessTokenGrantType().ShouldBe(SimklAccessTokenGrantType.Unspecified);
            "".ToSimklAccessTokenGrantType().ShouldBe(SimklAccessTokenGrantType.Unspecified);
        }

        [Fact]
        public void TestSimklAccessTokenGrantTypeDisplayName()
        {
            SimklAccessTokenGrantType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklAccessTokenGrantType.AuthorizationCode.DisplayName().ShouldBe("Authorization Code");
            SimklAccessTokenGrantType.RefreshToken.DisplayName().ShouldBe("Refresh Token");
            SimklAccessTokenGrantType.DeviceCode.DisplayName().ShouldBe("Device Code");
            ((SimklAccessTokenGrantType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklAccessTokenGrantTypeJsonConverter()
        {
            var converter = new SimklAccessTokenGrantTypeJsonConverter();
            converter.CanConvert(typeof(SimklAccessTokenGrantType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklAccessTokenGrantType.AuthorizationCode, options).ShouldBe("\"authorization_code\"");
            JsonSerializer.Deserialize<SimklAccessTokenGrantType>("\"authorization_code\"", options).ShouldBe(SimklAccessTokenGrantType.AuthorizationCode);
            JsonSerializer.Deserialize<SimklAccessTokenGrantType>("\"\"", options).ShouldBe(SimklAccessTokenGrantType.Unspecified);
        }
    }
}
