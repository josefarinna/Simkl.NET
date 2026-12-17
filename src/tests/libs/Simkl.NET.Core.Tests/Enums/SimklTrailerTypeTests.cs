using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklTrailerTypeTests
    {
        [Fact]
        public void TestSimklTrailerTypeToJson()
        {
            SimklTrailerType.Unspecified.ToJson().ShouldBeNull();
            SimklTrailerType.BehindTheScenes.ToJson().ShouldBe("behind_the_scenes");
            SimklTrailerType.Trailer.ToJson().ShouldBe("trailer");
            SimklTrailerType.Teaser.ToJson().ShouldBe("teaser");
            SimklTrailerType.Clip.ToJson().ShouldBe("clip");
            SimklTrailerType.Featurette.ToJson().ShouldBe("featurette");
            SimklTrailerType.Bloopers.ToJson().ShouldBe("bloopers");
            SimklTrailerType.OpeningCredits.ToJson().ShouldBe("opening_credits");
            ((SimklTrailerType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklTrailerTypeFromJson()
        {
            "behind_the_scenes".ToSimklTrailerType().ShouldBe(SimklTrailerType.BehindTheScenes);
            "trailer".ToSimklTrailerType().ShouldBe(SimklTrailerType.Trailer);
            "teaser".ToSimklTrailerType().ShouldBe(SimklTrailerType.Teaser);
            "clip".ToSimklTrailerType().ShouldBe(SimklTrailerType.Clip);
            "featurette".ToSimklTrailerType().ShouldBe(SimklTrailerType.Featurette);
            "bloopers".ToSimklTrailerType().ShouldBe(SimklTrailerType.Bloopers);
            "opening_credits".ToSimklTrailerType().ShouldBe(SimklTrailerType.OpeningCredits);

            string? nullValue = null;
            nullValue.ToSimklTrailerType().ShouldBe(SimklTrailerType.Unspecified);
            "invalid".ToSimklTrailerType().ShouldBe(SimklTrailerType.Unspecified);
            "".ToSimklTrailerType().ShouldBe(SimklTrailerType.Unspecified);
        }

        [Fact]
        public void TestSimklTrailerTypeDisplayName()
        {
            SimklTrailerType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklTrailerType.BehindTheScenes.DisplayName().ShouldBe("Behind The Scenes");
            SimklTrailerType.Trailer.DisplayName().ShouldBe("Trailer");
            SimklTrailerType.Teaser.DisplayName().ShouldBe("Teaser");
            SimklTrailerType.Clip.DisplayName().ShouldBe("Clip");
            SimklTrailerType.Featurette.DisplayName().ShouldBe("Featurette");
            SimklTrailerType.Bloopers.DisplayName().ShouldBe("Bloopers");
            SimklTrailerType.OpeningCredits.DisplayName().ShouldBe("Opening Credits");
            ((SimklTrailerType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklTrailerTypeJsonConverter()
        {
            var converter = new SimklTrailerTypeJsonConverter();
            converter.CanConvert(typeof(SimklTrailerType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklTrailerType.BehindTheScenes, options).ShouldBe("\"behind_the_scenes\"");
            JsonSerializer.Deserialize<SimklTrailerType>("\"behind_the_scenes\"", options).ShouldBe(SimklTrailerType.BehindTheScenes);
            JsonSerializer.Deserialize<SimklTrailerType>("\"\"", options).ShouldBe(SimklTrailerType.Unspecified);
        }
    }
}
