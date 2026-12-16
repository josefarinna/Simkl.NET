using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklSortDirectionTests
    {
        [Fact]
        public void TestSimklSortDirectionToJson()
        {
            SimklSortDirection.Unspecified.ToJson().ShouldBeNull();
            SimklSortDirection.Ascending.ToJson().ShouldBe("asc");
            SimklSortDirection.Descending.ToJson().ShouldBe("desc");
            ((SimklSortDirection)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklSortDirectionFromJson()
        {
            "asc".ToSimklSortDirection().ShouldBe(SimklSortDirection.Ascending);
            "desc".ToSimklSortDirection().ShouldBe(SimklSortDirection.Descending);

            string? nullValue = null;
            nullValue.ToSimklSortDirection().ShouldBe(SimklSortDirection.Unspecified);
            "invalid".ToSimklSortDirection().ShouldBe(SimklSortDirection.Unspecified);
            "".ToSimklSortDirection().ShouldBe(SimklSortDirection.Unspecified);
        }

        [Fact]
        public void TestSimklSortDirectionDisplayName()
        {
            SimklSortDirection.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklSortDirection.Ascending.DisplayName().ShouldBe("Ascending");
            SimklSortDirection.Descending.DisplayName().ShouldBe("Descending");
            ((SimklSortDirection)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklSortDirectionToURI()
        {
            SimklSortDirection.Ascending.ToURI().ShouldBe("asc");
            SimklSortDirection.Descending.ToURI().ShouldBe("desc");
        }

        [Fact]
        public void TestSimklSortDirectionAsQuery()
        {
            SimklSortDirection.Unspecified.AsQuery().ShouldBe(string.Empty);
            SimklSortDirection.Ascending.AsQuery().ShouldBe("direction=asc");
            SimklSortDirection.Descending.AsQuery().ShouldBe("direction=desc");
        }

        [Fact]
        public void TestSimklSortDirectionJsonConverter()
        {
            var converter = new SimklSortDirectionJsonConverter();
            converter.CanConvert(typeof(SimklSortDirection)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions { Converters = { converter } };

            JsonSerializer.Serialize(SimklSortDirection.Descending, options).ShouldBe("\"desc\"");
            JsonSerializer.Deserialize<SimklSortDirection>("\"desc\"", options).ShouldBe(SimklSortDirection.Descending);
            JsonSerializer.Deserialize<SimklSortDirection>("\"\"", options).ShouldBe(SimklSortDirection.Unspecified);
        }
    }
}
