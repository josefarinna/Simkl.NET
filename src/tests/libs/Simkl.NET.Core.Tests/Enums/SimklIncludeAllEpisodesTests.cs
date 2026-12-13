using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklIncludeAllEpisodesTests
    {
        [Fact]
        public void TestSimklIncludeAllEpisodesToJson()
        {
            SimklIncludeAllEpisodes.Unspecified.ToJson().ShouldBeNull();
            SimklIncludeAllEpisodes.Yes.ToJson().ShouldBe("yes");
            SimklIncludeAllEpisodes.Original.ToJson().ShouldBe("original");
            SimklIncludeAllEpisodes.No.ToJson().ShouldBe("no");
            ((SimklIncludeAllEpisodes)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklIncludeAllEpisodesFromJson()
        {
            "yes".ToSimklIncludeAllEpisodes().ShouldBe(SimklIncludeAllEpisodes.Yes);
            "original".ToSimklIncludeAllEpisodes().ShouldBe(SimklIncludeAllEpisodes.Original);
            "no".ToSimklIncludeAllEpisodes().ShouldBe(SimklIncludeAllEpisodes.No);

            string? nullValue = null;
            nullValue.ToSimklIncludeAllEpisodes().ShouldBe(SimklIncludeAllEpisodes.Unspecified);
            "invalid".ToSimklIncludeAllEpisodes().ShouldBe(SimklIncludeAllEpisodes.Unspecified);
            "".ToSimklIncludeAllEpisodes().ShouldBe(SimklIncludeAllEpisodes.Unspecified);
        }

        [Fact]
        public void TestSimklIncludeAllEpisodesDisplayName()
        {
            SimklIncludeAllEpisodes.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklIncludeAllEpisodes.Yes.DisplayName().ShouldBe("Yes");
            SimklIncludeAllEpisodes.Original.DisplayName().ShouldBe("Original");
            SimklIncludeAllEpisodes.No.DisplayName().ShouldBe("No");
            ((SimklIncludeAllEpisodes)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklIncludeAllEpisodesToURI()
        {
            SimklIncludeAllEpisodes.Yes.ToURI().ShouldBe("yes");
            SimklIncludeAllEpisodes.Original.ToURI().ShouldBe("original");
            SimklIncludeAllEpisodes.No.ToURI().ShouldBe("no");
        }

        [Fact]
        public void TestSimklIncludeAllEpisodesJsonConverter()
        {
            var converter = new SimklIncludeAllEpisodesJsonConverter();
            converter.CanConvert(typeof(SimklIncludeAllEpisodes)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklIncludeAllEpisodes.Yes, options).ShouldBe("\"yes\"");
            JsonSerializer.Deserialize<SimklIncludeAllEpisodes>("\"yes\"", options).ShouldBe(SimklIncludeAllEpisodes.Yes);
            JsonSerializer.Deserialize<SimklIncludeAllEpisodes>("\"\"", options).ShouldBe(SimklIncludeAllEpisodes.Unspecified);
        }
    }
}
