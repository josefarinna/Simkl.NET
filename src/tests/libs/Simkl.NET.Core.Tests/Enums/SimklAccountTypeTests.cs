using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklAccountTypeTests
    {
        [Fact]
        public void TestSimklAccountTypeToJson()
        {
            SimklAccountType.Unspecified.ToJson().ShouldBeNull();
            SimklAccountType.Free.ToJson().ShouldBe("free");
            SimklAccountType.Pro.ToJson().ShouldBe("pro");
            SimklAccountType.VIP.ToJson().ShouldBe("vip");
            ((SimklAccountType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklAccountTypeFromJson()
        {
            "free".ToSimklAccountType().ShouldBe(SimklAccountType.Free);
            "pro".ToSimklAccountType().ShouldBe(SimklAccountType.Pro);
            "vip".ToSimklAccountType().ShouldBe(SimklAccountType.VIP);

            string? nullValue = null;
            nullValue.ToSimklAccountType().ShouldBe(SimklAccountType.Unspecified);
            "invalid".ToSimklAccountType().ShouldBe(SimklAccountType.Unspecified);
            "".ToSimklAccountType().ShouldBe(SimklAccountType.Unspecified);
        }

        [Fact]
        public void TestSimklAccountTypeDisplayName()
        {
            SimklAccountType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklAccountType.Free.DisplayName().ShouldBe("Free");
            SimklAccountType.Pro.DisplayName().ShouldBe("PRO");
            SimklAccountType.VIP.DisplayName().ShouldBe("VIP");
            ((SimklAccountType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklAccountTypeJsonConverter()
        {
            var converter = new SimklAccountTypeJsonConverter();
            converter.CanConvert(typeof(SimklAccountType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklAccountType.VIP, options).ShouldBe("\"vip\"");
            JsonSerializer.Deserialize<SimklAccountType>("\"vip\"", options).ShouldBe(SimklAccountType.VIP);
            JsonSerializer.Deserialize<SimklAccountType>("\"\"", options).ShouldBe(SimklAccountType.Unspecified);
        }
    }
}
