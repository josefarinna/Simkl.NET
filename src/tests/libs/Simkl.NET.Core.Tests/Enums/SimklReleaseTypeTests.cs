using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklReleaseTypeTests
    {
        [Fact]
        public void TestSimklReleaseTypeToJson()
        {
            SimklReleaseType.Unspecified.ToJson().ShouldBeNull();
            SimklReleaseType.Premiere.ToJson().ShouldBe("premiere");
            SimklReleaseType.LimitedTheatrical.ToJson().ShouldBe("limited_theatrical");
            SimklReleaseType.Theatrical.ToJson().ShouldBe("theatrical");
            SimklReleaseType.Digital.ToJson().ShouldBe("digital");
            SimklReleaseType.Physical.ToJson().ShouldBe("physical");
            SimklReleaseType.TV.ToJson().ShouldBe("tv");
            ((SimklReleaseType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklReleaseTypeFromJson()
        {
            "premiere".ToSimklReleaseType().ShouldBe(SimklReleaseType.Premiere);
            "limited_theatrical".ToSimklReleaseType().ShouldBe(SimklReleaseType.LimitedTheatrical);
            "theatrical".ToSimklReleaseType().ShouldBe(SimklReleaseType.Theatrical);
            "digital".ToSimklReleaseType().ShouldBe(SimklReleaseType.Digital);
            "physical".ToSimklReleaseType().ShouldBe(SimklReleaseType.Physical);
            "tv".ToSimklReleaseType().ShouldBe(SimklReleaseType.TV);

            string? nullValue = null;
            nullValue.ToSimklReleaseType().ShouldBe(SimklReleaseType.Unspecified);
            "invalid".ToSimklReleaseType().ShouldBe(SimklReleaseType.Unspecified);
            "".ToSimklReleaseType().ShouldBe(SimklReleaseType.Unspecified);
        }

        [Fact]
        public void TestSimklReleaseTypeDisplayName()
        {
            SimklReleaseType.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklReleaseType.Premiere.DisplayName().ShouldBe("Premiere");
            SimklReleaseType.LimitedTheatrical.DisplayName().ShouldBe("Limited Theatrical");
            SimklReleaseType.Theatrical.DisplayName().ShouldBe("Theatrical");
            SimklReleaseType.Digital.DisplayName().ShouldBe("Digital");
            SimklReleaseType.Physical.DisplayName().ShouldBe("Physical");
            SimklReleaseType.TV.DisplayName().ShouldBe("TV");
            ((SimklReleaseType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklReleaseTypeJsonConverter()
        {
            var converter = new SimklReleaseTypeJsonConverter();
            converter.CanConvert(typeof(SimklReleaseType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = TestUtility.CreateConverterOptions(converter);

            // Simkl sends the numeric values of TMDB.
            JsonSerializer.Deserialize<SimklReleaseType>("1", options).ShouldBe(SimklReleaseType.Premiere);
            JsonSerializer.Deserialize<SimklReleaseType>("2", options).ShouldBe(SimklReleaseType.LimitedTheatrical);
            JsonSerializer.Deserialize<SimklReleaseType>("3", options).ShouldBe(SimklReleaseType.Theatrical);
            JsonSerializer.Deserialize<SimklReleaseType>("4", options).ShouldBe(SimklReleaseType.Digital);
            JsonSerializer.Deserialize<SimklReleaseType>("5", options).ShouldBe(SimklReleaseType.Physical);
            JsonSerializer.Deserialize<SimklReleaseType>("6", options).ShouldBe(SimklReleaseType.TV);
            JsonSerializer.Deserialize<SimklReleaseType>("99", options).ShouldBe(SimklReleaseType.Unspecified);

            JsonSerializer.Serialize(SimklReleaseType.Theatrical, options).ShouldBe("\"theatrical\"");
            JsonSerializer.Deserialize<SimklReleaseType>("\"theatrical\"", options).ShouldBe(SimklReleaseType.Theatrical);
            JsonSerializer.Deserialize<SimklReleaseType>("\"\"", options).ShouldBe(SimklReleaseType.Unspecified);
            JsonSerializer.Deserialize<SimklReleaseType>("3000000000", options).ShouldBe(SimklReleaseType.Unspecified);
        }

        // An object or an array is skipped, so that the reader continues with the next value.
        [Fact]
        public void TestSimklReleaseTypeJsonConverterSkipsOtherValues()
        {
            var options = TestUtility.CreateConverterOptions(new SimklReleaseTypeJsonConverter());

            JsonSerializer.Deserialize<SimklReleaseType[]>("[{\"type\":3},[1,2],true,3]", options)
                .ShouldBe([SimklReleaseType.Unspecified, SimklReleaseType.Unspecified, SimklReleaseType.Unspecified, SimklReleaseType.Theatrical]);
        }
    }
}
