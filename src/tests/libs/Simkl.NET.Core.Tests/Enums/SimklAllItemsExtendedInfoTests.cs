using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklAllItemsExtendedInfoTests
    {
        [Fact]
        public void TestSimklAllItemsExtendedInfoToJson()
        {
            SimklAllItemsExtendedInfo.Unspecified.ToJson().ShouldBeNull();
            SimklAllItemsExtendedInfo.Full.ToJson().ShouldBe("full");
            SimklAllItemsExtendedInfo.FullAnimeSeasons.ToJson().ShouldBe("full_anime_seasons");
            SimklAllItemsExtendedInfo.SimklIDsOnly.ToJson().ShouldBe("simkl_ids_only");
            SimklAllItemsExtendedInfo.IDsOnly.ToJson().ShouldBe("ids_only");
            ((SimklAllItemsExtendedInfo)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklAllItemsExtendedInfoFromJson()
        {
            "full".ToSimklAllItemsExtendedInfo().ShouldBe(SimklAllItemsExtendedInfo.Full);
            "full_anime_seasons".ToSimklAllItemsExtendedInfo().ShouldBe(SimklAllItemsExtendedInfo.FullAnimeSeasons);
            "simkl_ids_only".ToSimklAllItemsExtendedInfo().ShouldBe(SimklAllItemsExtendedInfo.SimklIDsOnly);
            "ids_only".ToSimklAllItemsExtendedInfo().ShouldBe(SimklAllItemsExtendedInfo.IDsOnly);

            string? nullValue = null;
            nullValue.ToSimklAllItemsExtendedInfo().ShouldBe(SimklAllItemsExtendedInfo.Unspecified);
            "invalid".ToSimklAllItemsExtendedInfo().ShouldBe(SimklAllItemsExtendedInfo.Unspecified);
            "".ToSimklAllItemsExtendedInfo().ShouldBe(SimklAllItemsExtendedInfo.Unspecified);
        }

        [Fact]
        public void TestSimklAllItemsExtendedInfoDisplayName()
        {
            SimklAllItemsExtendedInfo.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklAllItemsExtendedInfo.Full.DisplayName().ShouldBe("Full");
            SimklAllItemsExtendedInfo.FullAnimeSeasons.DisplayName().ShouldBe("Full with Anime Seasons");
            SimklAllItemsExtendedInfo.SimklIDsOnly.DisplayName().ShouldBe("Simkl IDs Only");
            SimklAllItemsExtendedInfo.IDsOnly.DisplayName().ShouldBe("IDs Only");
            ((SimklAllItemsExtendedInfo)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklAllItemsExtendedInfoToURI()
        {
            SimklAllItemsExtendedInfo.Full.ToURI().ShouldBe("full");
            SimklAllItemsExtendedInfo.FullAnimeSeasons.ToURI().ShouldBe("full_anime_seasons");
            SimklAllItemsExtendedInfo.SimklIDsOnly.ToURI().ShouldBe("simkl_ids_only");
            SimklAllItemsExtendedInfo.IDsOnly.ToURI().ShouldBe("ids_only");
        }

        [Fact]
        public void TestSimklAllItemsExtendedInfoJsonConverter()
        {
            var converter = new SimklAllItemsExtendedInfoJsonConverter();
            converter.CanConvert(typeof(SimklAllItemsExtendedInfo)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklAllItemsExtendedInfo.Full, options).ShouldBe("\"full\"");
            JsonSerializer.Deserialize<SimklAllItemsExtendedInfo>("\"full\"", options).ShouldBe(SimklAllItemsExtendedInfo.Full);
            JsonSerializer.Deserialize<SimklAllItemsExtendedInfo>("\"\"", options).ShouldBe(SimklAllItemsExtendedInfo.Unspecified);
        }
    }
}
