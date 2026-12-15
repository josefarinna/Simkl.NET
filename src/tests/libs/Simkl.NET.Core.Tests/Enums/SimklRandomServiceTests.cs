using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklRandomServiceTests
    {
        [Fact]
        public void TestSimklRandomServiceToJson()
        {
            SimklRandomService.Unspecified.ToJson().ShouldBeNull();
            SimklRandomService.Simkl.ToJson().ShouldBe("simkl");
            SimklRandomService.Netflix.ToJson().ShouldBe("netflix");
            SimklRandomService.Crunchyroll.ToJson().ShouldBe("crunchy");
            SimklRandomService.Hulu.ToJson().ShouldBe("hulu");
            ((SimklRandomService)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklRandomServiceFromJson()
        {
            "simkl".ToSimklRandomService().ShouldBe(SimklRandomService.Simkl);
            "netflix".ToSimklRandomService().ShouldBe(SimklRandomService.Netflix);
            "crunchy".ToSimklRandomService().ShouldBe(SimklRandomService.Crunchyroll);
            "hulu".ToSimklRandomService().ShouldBe(SimklRandomService.Hulu);

            string? nullValue = null;
            nullValue.ToSimklRandomService().ShouldBe(SimklRandomService.Unspecified);
            "invalid".ToSimklRandomService().ShouldBe(SimklRandomService.Unspecified);
            "".ToSimklRandomService().ShouldBe(SimklRandomService.Unspecified);
        }

        [Fact]
        public void TestSimklRandomServiceDisplayName()
        {
            SimklRandomService.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklRandomService.Simkl.DisplayName().ShouldBe("Simkl");
            SimklRandomService.Netflix.DisplayName().ShouldBe("Netflix");
            SimklRandomService.Crunchyroll.DisplayName().ShouldBe("Crunchyroll");
            SimklRandomService.Hulu.DisplayName().ShouldBe("Hulu");
            ((SimklRandomService)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklRandomServiceToURI()
        {
            SimklRandomService.Simkl.ToURI().ShouldBe("simkl");
            SimklRandomService.Netflix.ToURI().ShouldBe("netflix");
            SimklRandomService.Crunchyroll.ToURI().ShouldBe("crunchy");
            SimklRandomService.Hulu.ToURI().ShouldBe("hulu");
        }

        [Fact]
        public void TestSimklRandomServiceAsQuery()
        {
            SimklRandomService.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklRandomService.Simkl.AsQuery().ShouldBe("service=simkl");
            SimklRandomService.Hulu.AsQuery().ShouldBe("service=hulu");
        }

        [Fact]
        public void TestSimklRandomServiceJsonConverter()
        {
            var converter = new SimklRandomServiceJsonConverter();
            converter.CanConvert(typeof(SimklRandomService)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklRandomService.Hulu, options).ShouldBe("\"hulu\"");
            JsonSerializer.Deserialize<SimklRandomService>("\"hulu\"", options).ShouldBe(SimklRandomService.Hulu);
            JsonSerializer.Deserialize<SimklRandomService>("\"\"", options).ShouldBe(SimklRandomService.Unspecified);
        }
    }
}
