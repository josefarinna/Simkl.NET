using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklBestTVTypeTests
    {
        [Fact]
        public void TestSimklBestTVTypeToJson()
        {
            SimklBestTVType.Unspecified.ToJson().ShouldBeNull();
            SimklBestTVType.Series.ToJson().ShouldBe("series");
            SimklBestTVType.Documentary.ToJson().ShouldBe("documentary");
            SimklBestTVType.Entertainment.ToJson().ShouldBe("entertainment");
            SimklBestTVType.Animation.ToJson().ShouldBe("animation");
            ((SimklBestTVType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklBestTVTypeFromJson()
        {
            "series".ToSimklBestTVType().ShouldBe(SimklBestTVType.Series);
            "documentary".ToSimklBestTVType().ShouldBe(SimklBestTVType.Documentary);
            "entertainment".ToSimklBestTVType().ShouldBe(SimklBestTVType.Entertainment);
            "animation".ToSimklBestTVType().ShouldBe(SimklBestTVType.Animation);

            string? nullValue = null;
            nullValue.ToSimklBestTVType().ShouldBe(SimklBestTVType.Unspecified);
            "invalid".ToSimklBestTVType().ShouldBe(SimklBestTVType.Unspecified);
            "".ToSimklBestTVType().ShouldBe(SimklBestTVType.Unspecified);
        }

        [Fact]
        public void TestSimklBestTVTypeDisplayName()
        {
            SimklBestTVType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklBestTVType.Series.DisplayName().ShouldBe("Series");
            SimklBestTVType.Documentary.DisplayName().ShouldBe("Documentary");
            SimklBestTVType.Entertainment.DisplayName().ShouldBe("Entertainment");
            SimklBestTVType.Animation.DisplayName().ShouldBe("Animation");
            ((SimklBestTVType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklBestTVTypeToURI()
        {
            SimklBestTVType.Series.ToURI().ShouldBe("series");
            SimklBestTVType.Documentary.ToURI().ShouldBe("documentary");
            SimklBestTVType.Entertainment.ToURI().ShouldBe("entertainment");
            SimklBestTVType.Animation.ToURI().ShouldBe("animation");
        }

        [Fact]
        public void TestSimklBestTVTypeAsQuery()
        {
            SimklBestTVType.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklBestTVType.Series.AsQuery().ShouldBe("type=series");
            SimklBestTVType.Documentary.AsQuery().ShouldBe("type=documentary");
            SimklBestTVType.Entertainment.AsQuery().ShouldBe("type=entertainment");
            SimklBestTVType.Animation.AsQuery().ShouldBe("type=animation");
        }

        [Fact]
        public void TestSimklBestTVTypeJsonConverter()
        {
            var converter = new SimklBestTVTypeJsonConverter();
            converter.CanConvert(typeof(SimklBestTVType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklBestTVType.Series, options).ShouldBe("\"series\"");
            JsonSerializer.Deserialize<SimklBestTVType>("\"series\"", options).ShouldBe(SimklBestTVType.Series);
            JsonSerializer.Deserialize<SimklBestTVType>("\"\"", options).ShouldBe(SimklBestTVType.Unspecified);
        }
    }
}
