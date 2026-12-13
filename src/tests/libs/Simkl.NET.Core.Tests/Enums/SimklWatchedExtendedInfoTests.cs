namespace SimklNET.Enums
{
    public sealed class SimklWatchedExtendedInfoTests
    {
        [Fact]
        public void TestSimklWatchedExtendedInfoAsQuery()
        {
            SimklWatchedExtendedInfo.None.AsQuery().ShouldBe(string.Empty);
            SimklWatchedExtendedInfo.Counters.AsQuery().ShouldBe("extended=counters");
            SimklWatchedExtendedInfo.Episodes.AsQuery().ShouldBe("extended=episodes");
            SimklWatchedExtendedInfo.Specials.AsQuery().ShouldBe("extended=specials");
            (SimklWatchedExtendedInfo.Episodes | SimklWatchedExtendedInfo.Specials).AsQuery().ShouldBe("extended=episodes,specials");
            (SimklWatchedExtendedInfo.Counters | SimklWatchedExtendedInfo.Episodes | SimklWatchedExtendedInfo.Specials).AsQuery()
                .ShouldBe("extended=counters,episodes,specials");
        }

        [Fact]
        public void TestSimklWatchedExtendedInfoHasFlagSet()
        {
            SimklWatchedExtendedInfo value = SimklWatchedExtendedInfo.Episodes | SimklWatchedExtendedInfo.Specials;

            value.HasFlagSet(SimklWatchedExtendedInfo.Episodes).ShouldBeTrue();
            value.HasFlagSet(SimklWatchedExtendedInfo.Specials).ShouldBeTrue();
            value.HasFlagSet(SimklWatchedExtendedInfo.Counters).ShouldBeFalse();
        }

        [Fact]
        public void TestSimklWatchedExtendedInfoDisplayName()
        {
            SimklWatchedExtendedInfo.None.DisplayName().ShouldBe("None");
            SimklWatchedExtendedInfo.Counters.DisplayName().ShouldBe("Counters");
            SimklWatchedExtendedInfo.Episodes.DisplayName().ShouldBe("Episodes");
            SimklWatchedExtendedInfo.Specials.DisplayName().ShouldBe("Specials");
        }
    }
}
