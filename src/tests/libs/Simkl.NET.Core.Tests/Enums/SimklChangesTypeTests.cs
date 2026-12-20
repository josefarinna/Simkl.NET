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

            // Without a known flag, there is no query.
            ((SimklChangesType)8).AsQuery().ShouldBe(string.Empty);
        }

        [Fact]
        public void TestSimklChangesTypeToURI()
        {
            SimklChangesType.None.ToURI().ShouldBe(string.Empty);
            SimklChangesType.Movies.ToURI().ShouldBe("movies");
            (SimklChangesType.Movies | SimklChangesType.Anime).ToURI().ShouldBe("movies,anime");
            (SimklChangesType.Movies | (SimklChangesType)8).ToURI().ShouldBe(string.Empty);
        }

        [Fact]
        public void TestSimklChangesTypeFromJson()
        {
            "movies".ToSimklChangesType().ShouldBe(SimklChangesType.Movies);
            "movies,anime".ToSimklChangesType().ShouldBe(SimklChangesType.Movies | SimklChangesType.Anime);
            "movies,shows,anime".ToSimklChangesType().ShouldBe(SimklChangesType.Movies | SimklChangesType.Shows | SimklChangesType.Anime);
            "movies,unknown".ToSimklChangesType().ShouldBe(SimklChangesType.None);
            "unknown".ToSimklChangesType().ShouldBe(SimklChangesType.None);
            ((string?)null).ToSimklChangesType().ShouldBe(SimklChangesType.None);
        }

        [Fact]
        public void TestSimklChangesTypeToJson()
        {
            SimklChangesType.Movies.ToJson().ShouldBe("movies");
            SimklChangesType.Shows.ToJson().ShouldBe("shows");
            SimklChangesType.Anime.ToJson().ShouldBe("anime");
            (SimklChangesType.Movies | SimklChangesType.Anime).ToJson().ShouldBe("movies,anime");
            ((SimklChangesType)8).ToJson().ShouldBeNull();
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
