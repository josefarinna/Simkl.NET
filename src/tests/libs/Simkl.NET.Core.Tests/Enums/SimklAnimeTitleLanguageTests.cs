using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklAnimeTitleLanguageTests
    {
        [Fact]
        public void TestSimklAnimeTitleLanguageToJson()
        {
            SimklAnimeTitleLanguage.Unspecified.ToJson().ShouldBeNull();
            SimklAnimeTitleLanguage.English.ToJson().ShouldBe("en");
            SimklAnimeTitleLanguage.Romaji.ToJson().ShouldBe("romaji");
            SimklAnimeTitleLanguage.Native.ToJson().ShouldBe("native");
            ((SimklAnimeTitleLanguage)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklAnimeTitleLanguageFromJson()
        {
            "en".ToSimklAnimeTitleLanguage().ShouldBe(SimklAnimeTitleLanguage.English);
            "romaji".ToSimklAnimeTitleLanguage().ShouldBe(SimklAnimeTitleLanguage.Romaji);
            "native".ToSimklAnimeTitleLanguage().ShouldBe(SimklAnimeTitleLanguage.Native);

            string? nullValue = null;
            nullValue.ToSimklAnimeTitleLanguage().ShouldBe(SimklAnimeTitleLanguage.Unspecified);
            "invalid".ToSimklAnimeTitleLanguage().ShouldBe(SimklAnimeTitleLanguage.Unspecified);
            "".ToSimklAnimeTitleLanguage().ShouldBe(SimklAnimeTitleLanguage.Unspecified);
        }

        [Fact]
        public void TestSimklAnimeTitleLanguageDisplayName()
        {
            SimklAnimeTitleLanguage.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklAnimeTitleLanguage.English.DisplayName().ShouldBe("English");
            SimklAnimeTitleLanguage.Romaji.DisplayName().ShouldBe("Romaji");
            SimklAnimeTitleLanguage.Native.DisplayName().ShouldBe("Native");
            ((SimklAnimeTitleLanguage)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklAnimeTitleLanguageJsonConverter()
        {
            var converter = new SimklAnimeTitleLanguageJsonConverter();
            converter.CanConvert(typeof(SimklAnimeTitleLanguage)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklAnimeTitleLanguage.Native, options).ShouldBe("\"native\"");
            JsonSerializer.Deserialize<SimklAnimeTitleLanguage>("\"native\"", options).ShouldBe(SimklAnimeTitleLanguage.Native);
            JsonSerializer.Deserialize<SimklAnimeTitleLanguage>("\"\"", options).ShouldBe(SimklAnimeTitleLanguage.Unspecified);
        }
    }
}
