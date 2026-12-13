using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklAccessScopeTests
    {
        [Fact]
        public void TestSimklAccessScopeToJson()
        {
            SimklAccessScope.Unspecified.ToJson().ShouldBeNull();
            SimklAccessScope.Read.ToJson().ShouldBe("media:read");
            SimklAccessScope.ReadWrite.ToJson().ShouldBe("media:read media:write");
            ((SimklAccessScope)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklAccessScopeFromJson()
        {
            "media:read".ToSimklAccessScope().ShouldBe(SimklAccessScope.Read);
            "media:read media:write".ToSimklAccessScope().ShouldBe(SimklAccessScope.ReadWrite);

            string? nullValue = null;
            nullValue.ToSimklAccessScope().ShouldBe(SimklAccessScope.Unspecified);
            "invalid".ToSimklAccessScope().ShouldBe(SimklAccessScope.Unspecified);
            "".ToSimklAccessScope().ShouldBe(SimklAccessScope.Unspecified);
        }

        [Fact]
        public void TestSimklAccessScopeDisplayName()
        {
            SimklAccessScope.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklAccessScope.Read.DisplayName().ShouldBe("Read");
            SimklAccessScope.ReadWrite.DisplayName().ShouldBe("Read & Write");
            ((SimklAccessScope)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklAccessScopeJsonConverter()
        {
            var converter = new SimklAccessScopeJsonConverter();
            converter.CanConvert(typeof(SimklAccessScope)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklAccessScope.ReadWrite, options).ShouldBe("\"media:read media:write\"");
            JsonSerializer.Deserialize<SimklAccessScope>("\"media:read\"", options).ShouldBe(SimklAccessScope.Read);
            JsonSerializer.Deserialize<SimklAccessScope>("\"\"", options).ShouldBe(SimklAccessScope.Unspecified);
        }
    }
}