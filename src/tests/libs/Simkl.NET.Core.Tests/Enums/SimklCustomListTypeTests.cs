using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklCustomListTypeTests
    {
        [Fact]
        public void TestSimklCustomListTypeToJson()
        {
            SimklCustomListType.Unspecified.ToJson().ShouldBeNull();
            SimklCustomListType.Regular.ToJson().ShouldBe("regular");
            SimklCustomListType.Auto.ToJson().ShouldBe("auto");
            SimklCustomListType.Favorite.ToJson().ShouldBe("favorite");
            SimklCustomListType.Voting.ToJson().ShouldBe("voting");
            SimklCustomListType.Tier.ToJson().ShouldBe("tier");
            SimklCustomListType.Import.ToJson().ShouldBe("import");
            SimklCustomListType.Recommendations.ToJson().ShouldBe("recommendations");
            ((SimklCustomListType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklCustomListTypeFromJson()
        {
            "regular".ToSimklCustomListType().ShouldBe(SimklCustomListType.Regular);
            "auto".ToSimklCustomListType().ShouldBe(SimklCustomListType.Auto);
            "favorite".ToSimklCustomListType().ShouldBe(SimklCustomListType.Favorite);
            "voting".ToSimklCustomListType().ShouldBe(SimklCustomListType.Voting);
            "tier".ToSimklCustomListType().ShouldBe(SimklCustomListType.Tier);
            "import".ToSimklCustomListType().ShouldBe(SimklCustomListType.Import);
            "recommendations".ToSimklCustomListType().ShouldBe(SimklCustomListType.Recommendations);

            string? nullValue = null;
            nullValue.ToSimklCustomListType().ShouldBe(SimklCustomListType.Unspecified);
            "invalid".ToSimklCustomListType().ShouldBe(SimklCustomListType.Unspecified);
            "".ToSimklCustomListType().ShouldBe(SimklCustomListType.Unspecified);
        }

        [Fact]
        public void TestSimklCustomListTypeDisplayName()
        {
            SimklCustomListType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklCustomListType.Regular.DisplayName().ShouldBe("Regular");
            SimklCustomListType.Auto.DisplayName().ShouldBe("Auto");
            SimklCustomListType.Favorite.DisplayName().ShouldBe("Favorite");
            SimklCustomListType.Voting.DisplayName().ShouldBe("Voting");
            SimklCustomListType.Tier.DisplayName().ShouldBe("Tier");
            SimklCustomListType.Import.DisplayName().ShouldBe("Import");
            SimklCustomListType.Recommendations.DisplayName().ShouldBe("Recommendations");
            ((SimklCustomListType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklCustomListTypeJsonConverter()
        {
            var converter = new SimklCustomListTypeJsonConverter();
            converter.CanConvert(typeof(SimklCustomListType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklCustomListType.Recommendations, options).ShouldBe("\"recommendations\"");
            JsonSerializer.Deserialize<SimklCustomListType>("\"recommendations\"", options).ShouldBe(SimklCustomListType.Recommendations);
            JsonSerializer.Deserialize<SimklCustomListType>("\"\"", options).ShouldBe(SimklCustomListType.Unspecified);
        }
    }
}
