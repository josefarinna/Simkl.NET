using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklCustomListPrivacyTests
    {
        [Fact]
        public void TestSimklCustomListPrivacyToJson()
        {
            SimklCustomListPrivacy.Unspecified.ToJson().ShouldBeNull();
            SimklCustomListPrivacy.Public.ToJson().ShouldBe("public");
            SimklCustomListPrivacy.Unlisted.ToJson().ShouldBe("unlisted");
            SimklCustomListPrivacy.Private.ToJson().ShouldBe("private");
            ((SimklCustomListPrivacy)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklCustomListPrivacyFromJson()
        {
            "public".ToSimklCustomListPrivacy().ShouldBe(SimklCustomListPrivacy.Public);
            "unlisted".ToSimklCustomListPrivacy().ShouldBe(SimklCustomListPrivacy.Unlisted);
            "private".ToSimklCustomListPrivacy().ShouldBe(SimklCustomListPrivacy.Private);

            string? nullValue = null;
            nullValue.ToSimklCustomListPrivacy().ShouldBe(SimklCustomListPrivacy.Unspecified);
            "invalid".ToSimklCustomListPrivacy().ShouldBe(SimklCustomListPrivacy.Unspecified);
            "".ToSimklCustomListPrivacy().ShouldBe(SimklCustomListPrivacy.Unspecified);
        }

        [Fact]
        public void TestSimklCustomListPrivacyDisplayName()
        {
            SimklCustomListPrivacy.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklCustomListPrivacy.Public.DisplayName().ShouldBe("Public");
            SimklCustomListPrivacy.Unlisted.DisplayName().ShouldBe("Unlisted");
            SimklCustomListPrivacy.Private.DisplayName().ShouldBe("Private");
            ((SimklCustomListPrivacy)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklCustomListPrivacyJsonConverter()
        {
            var converter = new SimklCustomListPrivacyJsonConverter();
            converter.CanConvert(typeof(SimklCustomListPrivacy)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklCustomListPrivacy.Private, options).ShouldBe("\"private\"");
            JsonSerializer.Deserialize<SimklCustomListPrivacy>("\"private\"", options).ShouldBe(SimklCustomListPrivacy.Private);
            JsonSerializer.Deserialize<SimklCustomListPrivacy>("\"\"", options).ShouldBe(SimklCustomListPrivacy.Unspecified);
        }
    }
}
