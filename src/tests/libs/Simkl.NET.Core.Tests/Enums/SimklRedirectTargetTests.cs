using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklRedirectTargetTests
    {
        [Fact]
        public void TestSimklRedirectTargetToJson()
        {
            SimklRedirectTarget.Unspecified.ToJson().ShouldBeNull();
            SimklRedirectTarget.Simkl.ToJson().ShouldBe("simkl");
            SimklRedirectTarget.Trailer.ToJson().ShouldBe("trailer");
            SimklRedirectTarget.Twitter.ToJson().ShouldBe("twitter");
            SimklRedirectTarget.Watched.ToJson().ShouldBe("watched");
            ((SimklRedirectTarget)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklRedirectTargetFromJson()
        {
            "simkl".ToSimklRedirectTarget().ShouldBe(SimklRedirectTarget.Simkl);
            "trailer".ToSimklRedirectTarget().ShouldBe(SimklRedirectTarget.Trailer);
            "twitter".ToSimklRedirectTarget().ShouldBe(SimklRedirectTarget.Twitter);
            "watched".ToSimklRedirectTarget().ShouldBe(SimklRedirectTarget.Watched);

            string? nullValue = null;
            nullValue.ToSimklRedirectTarget().ShouldBe(SimklRedirectTarget.Unspecified);
            "invalid".ToSimklRedirectTarget().ShouldBe(SimklRedirectTarget.Unspecified);
            "".ToSimklRedirectTarget().ShouldBe(SimklRedirectTarget.Unspecified);
        }

        [Fact]
        public void TestSimklRedirectTargetDisplayName()
        {
            SimklRedirectTarget.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklRedirectTarget.Simkl.DisplayName().ShouldBe("Simkl");
            SimklRedirectTarget.Trailer.DisplayName().ShouldBe("Trailer");
            SimklRedirectTarget.Twitter.DisplayName().ShouldBe("Twitter");
            SimklRedirectTarget.Watched.DisplayName().ShouldBe("Watched");
            ((SimklRedirectTarget)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklRedirectTargetToURI()
        {
            SimklRedirectTarget.Simkl.ToURI().ShouldBe("simkl");
            SimklRedirectTarget.Trailer.ToURI().ShouldBe("trailer");
            SimklRedirectTarget.Twitter.ToURI().ShouldBe("twitter");
            SimklRedirectTarget.Watched.ToURI().ShouldBe("watched");
        }

        [Fact]
        public void TestSimklRedirectTargetAsQuery()
        {
            SimklRedirectTarget.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklRedirectTarget.Simkl.AsQuery().ShouldBe("to=simkl");
            SimklRedirectTarget.Watched.AsQuery().ShouldBe("to=watched");
        }

        [Fact]
        public void TestSimklRedirectTargetJsonConverter()
        {
            var converter = new SimklRedirectTargetJsonConverter();
            converter.CanConvert(typeof(SimklRedirectTarget)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklRedirectTarget.Trailer, options).ShouldBe("\"trailer\"");
            JsonSerializer.Deserialize<SimklRedirectTarget>("\"trailer\"", options).ShouldBe(SimklRedirectTarget.Trailer);
            JsonSerializer.Deserialize<SimklRedirectTarget>("\"\"", options).ShouldBe(SimklRedirectTarget.Unspecified);
        }
    }
}
