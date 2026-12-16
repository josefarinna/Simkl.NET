using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklCustomListRoleTests
    {
        [Fact]
        public void TestSimklCustomListRoleToJson()
        {
            SimklCustomListRole.Unspecified.ToJson().ShouldBeNull();
            SimklCustomListRole.Owner.ToJson().ShouldBe("owner");
            SimklCustomListRole.Collaborator.ToJson().ShouldBe("collaborator");
            SimklCustomListRole.Follower.ToJson().ShouldBe("follower");
            ((SimklCustomListRole)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklCustomListRoleFromJson()
        {
            "owner".ToSimklCustomListRole().ShouldBe(SimklCustomListRole.Owner);
            "collaborator".ToSimklCustomListRole().ShouldBe(SimklCustomListRole.Collaborator);
            "follower".ToSimklCustomListRole().ShouldBe(SimklCustomListRole.Follower);

            string? nullValue = null;
            nullValue.ToSimklCustomListRole().ShouldBe(SimklCustomListRole.Unspecified);
            "invalid".ToSimklCustomListRole().ShouldBe(SimklCustomListRole.Unspecified);
            "".ToSimklCustomListRole().ShouldBe(SimklCustomListRole.Unspecified);
        }

        [Fact]
        public void TestSimklCustomListRoleDisplayName()
        {
            SimklCustomListRole.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklCustomListRole.Owner.DisplayName().ShouldBe("Owner");
            SimklCustomListRole.Collaborator.DisplayName().ShouldBe("Collaborator");
            SimklCustomListRole.Follower.DisplayName().ShouldBe("Follower");
            ((SimklCustomListRole)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklCustomListRoleJsonConverter()
        {
            var converter = new SimklCustomListRoleJsonConverter();
            converter.CanConvert(typeof(SimklCustomListRole)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklCustomListRole.Follower, options).ShouldBe("\"follower\"");
            JsonSerializer.Deserialize<SimklCustomListRole>("\"follower\"", options).ShouldBe(SimklCustomListRole.Follower);
            JsonSerializer.Deserialize<SimklCustomListRole>("\"\"", options).ShouldBe(SimklCustomListRole.Unspecified);
        }
    }
}
