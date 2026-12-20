namespace SimklNET.Json.General
{
    // The readers are tested with the models that include the external IDs (SimklShowDetails, SimklAnimeDetails and SimklSyncAllItems).
    public sealed class SimklExternalIDsTests
    {
        [Fact]
        public void TestSimklExternalIDsDefaultConstructor()
        {
            var externalIDs = new SimklExternalIDs();

            externalIDs.TMDB.ShouldBeNull();
            externalIDs.MAL.ShouldBeNull();
        }

        [Fact]
        public void TestSimklExternalTitlePartDefaultConstructor()
        {
            var part = new SimklExternalTitlePart();

            part.ExternalID.ShouldBeNull();
            part.Seasons.ShouldBeNull();
            part.Episodes.ShouldBeNull();
            part.ExternalSeasons.ShouldBeNull();
            part.ExternalEpisodes.ShouldBeNull();
        }
    }
}
