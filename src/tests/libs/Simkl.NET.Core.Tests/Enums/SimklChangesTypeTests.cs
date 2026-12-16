namespace SimklNET.Enums
{
    public sealed class SimklChangesTypeTests
    {
        [Fact]
        public void TestSimklChangesTypeAsQuery()
        {
            SimklChangesType.None.AsQuery().ShouldBe(string.Empty);
            SimklChangesType.Movies.AsQuery().ShouldBe("type=movies");
            SimklChangesType.Shows.AsQuery().ShouldBe("type=shows");
            SimklChangesType.Anime.AsQuery().ShouldBe("type=anime");
            (SimklChangesType.Movies | SimklChangesType.Shows).AsQuery().ShouldBe("type=movies,shows");
            (SimklChangesType.Movies | SimklChangesType.Shows | SimklChangesType.Anime).AsQuery().ShouldBe("type=movies,shows,anime");
        }

        [Fact]
        public void TestSimklChangesTypeToJson()
        {
            SimklChangesType.Movies.ToJson().ShouldBe("movies");
            SimklChangesType.Shows.ToJson().ShouldBe("shows");
            SimklChangesType.Anime.ToJson().ShouldBe("anime");
        }

        [Fact]
        public void TestSimklChangesTypeHasFlagSet()
        {
            SimklChangesType value = SimklChangesType.Movies | SimklChangesType.Anime;

            value.HasFlagSet(SimklChangesType.Movies).ShouldBeTrue();
            value.HasFlagSet(SimklChangesType.Anime).ShouldBeTrue();
            value.HasFlagSet(SimklChangesType.Shows).ShouldBeFalse();
        }

        [Fact]
        public void TestSimklChangesTypeDisplayName()
        {
            SimklChangesType.None.DisplayName().ShouldBe("None");
            SimklChangesType.Movies.DisplayName().ShouldBe("Movies");
            SimklChangesType.Shows.DisplayName().ShouldBe("Shows");
            SimklChangesType.Anime.DisplayName().ShouldBe("Anime");
        }
    }
}
