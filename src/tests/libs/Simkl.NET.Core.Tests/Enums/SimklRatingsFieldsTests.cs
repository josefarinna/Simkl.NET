namespace SimklNET.Enums
{
    public sealed class SimklRatingsFieldsTests
    {
        [Fact]
        public void TestSimklRatingsFieldsAsQuery()
        {
            SimklRatingsFields.None.AsQuery().ShouldBe(string.Empty);
            SimklRatingsFields.Simkl.AsQuery().ShouldBe("fields=simkl");
            SimklRatingsFields.External.AsQuery().ShouldBe("fields=ext");
            SimklRatingsFields.Rank.AsQuery().ShouldBe("fields=rank");
            SimklRatingsFields.ReleaseStatus.AsQuery().ShouldBe("fields=release_status");
            SimklRatingsFields.Year.AsQuery().ShouldBe("fields=year");
            SimklRatingsFields.Link.AsQuery().ShouldBe("fields=link");
            (SimklRatingsFields.Simkl | SimklRatingsFields.External).AsQuery().ShouldBe("fields=simkl,ext");
            (SimklRatingsFields.Simkl | SimklRatingsFields.External | SimklRatingsFields.Rank | SimklRatingsFields.ReleaseStatus
                | SimklRatingsFields.Year | SimklRatingsFields.Link).AsQuery().ShouldBe("fields=simkl,ext,rank,release_status,year,link");
        }

        [Fact]
        public void TestSimklRatingsFieldsHasFlagSet()
        {
            SimklRatingsFields value = SimklRatingsFields.Simkl | SimklRatingsFields.Year;

            value.HasFlagSet(SimklRatingsFields.Simkl).ShouldBeTrue();
            value.HasFlagSet(SimklRatingsFields.Year).ShouldBeTrue();
            value.HasFlagSet(SimklRatingsFields.External).ShouldBeFalse();
        }

        [Fact]
        public void TestSimklRatingsFieldsDisplayName()
        {
            SimklRatingsFields.None.DisplayName().ShouldBe("None");
            SimklRatingsFields.Simkl.DisplayName().ShouldBe("Simkl");
            SimklRatingsFields.External.DisplayName().ShouldBe("External");
            SimklRatingsFields.Rank.DisplayName().ShouldBe("Rank");
            SimklRatingsFields.ReleaseStatus.DisplayName().ShouldBe("Release Status");
            SimklRatingsFields.Year.DisplayName().ShouldBe("Year");
            SimklRatingsFields.Link.DisplayName().ShouldBe("Link");
        }
    }
}
