using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklFinaleTypeTests
    {
        [Fact]
        public void TestSimklFinaleTypeToJson()
        {
            SimklFinaleType.Unspecified.ToJson().ShouldBeNull();
            SimklFinaleType.MidSeasonFinale.ToJson().ShouldBe("mid_season_finale");
            SimklFinaleType.SeasonFinale.ToJson().ShouldBe("season_finale");
            SimklFinaleType.SeriesFinale.ToJson().ShouldBe("series_finale");
            ((SimklFinaleType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklFinaleTypeFromJson()
        {
            "mid_season_finale".ToSimklFinaleType().ShouldBe(SimklFinaleType.MidSeasonFinale);
            "season_finale".ToSimklFinaleType().ShouldBe(SimklFinaleType.SeasonFinale);
            "series_finale".ToSimklFinaleType().ShouldBe(SimklFinaleType.SeriesFinale);

            string? nullValue = null;
            nullValue.ToSimklFinaleType().ShouldBe(SimklFinaleType.Unspecified);
            "invalid".ToSimklFinaleType().ShouldBe(SimklFinaleType.Unspecified);
            "".ToSimklFinaleType().ShouldBe(SimklFinaleType.Unspecified);
        }

        [Fact]
        public void TestSimklFinaleTypeDisplayName()
        {
            SimklFinaleType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklFinaleType.MidSeasonFinale.DisplayName().ShouldBe("Mid-Season Finale");
            SimklFinaleType.SeasonFinale.DisplayName().ShouldBe("Season Finale");
            SimklFinaleType.SeriesFinale.DisplayName().ShouldBe("Series Finale");
            ((SimklFinaleType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklFinaleTypeJsonConverter()
        {
            var converter = new SimklFinaleTypeJsonConverter();
            converter.CanConvert(typeof(SimklFinaleType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            // Simkl sends the numeric values.
            JsonSerializer.Deserialize<SimklFinaleType>("1", options).ShouldBe(SimklFinaleType.MidSeasonFinale);
            JsonSerializer.Deserialize<SimklFinaleType>("2", options).ShouldBe(SimklFinaleType.SeasonFinale);
            JsonSerializer.Deserialize<SimklFinaleType>("3", options).ShouldBe(SimklFinaleType.SeriesFinale);
            JsonSerializer.Deserialize<SimklFinaleType>("99", options).ShouldBe(SimklFinaleType.Unspecified);

            JsonSerializer.Serialize(SimklFinaleType.SeasonFinale, options).ShouldBe("\"season_finale\"");
            JsonSerializer.Deserialize<SimklFinaleType>("\"season_finale\"", options).ShouldBe(SimklFinaleType.SeasonFinale);
            JsonSerializer.Deserialize<SimklFinaleType>("\"\"", options).ShouldBe(SimklFinaleType.Unspecified);
        }
    }
}
