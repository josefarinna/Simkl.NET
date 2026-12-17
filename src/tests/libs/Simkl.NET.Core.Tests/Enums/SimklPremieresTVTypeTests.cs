using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklPremieresTVTypeTests
    {
        [Fact]
        public void TestSimklPremieresTVTypeToJson()
        {
            SimklPremieresTVType.Unspecified.ToJson().ShouldBeNull();
            SimklPremieresTVType.Series.ToJson().ShouldBe("series");
            SimklPremieresTVType.Documentary.ToJson().ShouldBe("documentary");
            ((SimklPremieresTVType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklPremieresTVTypeFromJson()
        {
            "series".ToSimklPremieresTVType().ShouldBe(SimklPremieresTVType.Series);
            "documentary".ToSimklPremieresTVType().ShouldBe(SimklPremieresTVType.Documentary);

            string? nullValue = null;
            nullValue.ToSimklPremieresTVType().ShouldBe(SimklPremieresTVType.Unspecified);
            "invalid".ToSimklPremieresTVType().ShouldBe(SimklPremieresTVType.Unspecified);
            "".ToSimklPremieresTVType().ShouldBe(SimklPremieresTVType.Unspecified);
        }

        [Fact]
        public void TestSimklPremieresTVTypeDisplayName()
        {
            SimklPremieresTVType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklPremieresTVType.Series.DisplayName().ShouldBe("Series");
            SimklPremieresTVType.Documentary.DisplayName().ShouldBe("Documentary");
            ((SimklPremieresTVType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklPremieresTVTypeToURI()
        {
            SimklPremieresTVType.Series.ToURI().ShouldBe("series");
            SimklPremieresTVType.Documentary.ToURI().ShouldBe("documentary");
        }

        [Fact]
        public void TestSimklPremieresTVTypeAsQuery()
        {
            SimklPremieresTVType.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklPremieresTVType.Series.AsQuery().ShouldBe("type=series");
            SimklPremieresTVType.Documentary.AsQuery().ShouldBe("type=documentary");
        }

        [Fact]
        public void TestSimklPremieresTVTypeJsonConverter()
        {
            var converter = new SimklPremieresTVTypeJsonConverter();
            converter.CanConvert(typeof(SimklPremieresTVType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklPremieresTVType.Series, options).ShouldBe("\"series\"");
            JsonSerializer.Deserialize<SimklPremieresTVType>("\"series\"", options).ShouldBe(SimklPremieresTVType.Series);
            JsonSerializer.Deserialize<SimklPremieresTVType>("\"\"", options).ShouldBe(SimklPremieresTVType.Unspecified);
        }
    }
}
