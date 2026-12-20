namespace SimklNET.Json.Sync
{
    public sealed class SimklSyncEditResponsesTests
    {
        [Fact]
        public void TestSimklSyncEditDatesResponseDefaultConstructor()
        {
            var response = new SimklSyncEditDatesResponse();

            response.Updated.ShouldBeNull();
            response.NotFound.ShouldBeNull();
            response.Errors.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncEditDatesResponseFromJson()
        {
            SimklSyncEditDatesResponse? response = await TestUtility.DeserializeJsonAsync<SimklSyncEditDatesResponse>("Sync\\historyeditdatesresponse.json");

            response.ShouldNotBeNull();
            response.Updated.ShouldNotBeNull();
            response.Updated.Movies.ShouldBe(1U);
            response.Updated.Episodes.ShouldBe(0U);
            response.Updated.Statuses.ShouldNotBeNull();
            response.Updated.Statuses.Count.ShouldBe(1);
            response.Updated.Statuses[0].Request.ShouldNotBeNull();
            response.Updated.Statuses[0].Request!.Value.GetProperty("added_at").GetString().ShouldBe("2023-12-24T18:30:00Z");
            response.Updated.Statuses[0].Response.ShouldBeNull();

            response.NotFound.ShouldNotBeNull();
            response.NotFound.Movies.ShouldNotBeNull();
            response.NotFound.Movies.ShouldBeEmpty();

            response.Errors.ShouldNotBeNull();
            response.Errors.Count.ShouldBe(1);
            response.Errors[0].Request.ShouldNotBeNull();
            response.Errors[0].Request!.Value.GetProperty("rewatch_id").GetUInt32().ShouldBe(890830U);
            response.Errors[0].Error.ShouldNotBeNull();
            response.Errors[0].Error!.Code.ShouldBe(SimklEditDatesErrorCode.TooSoon);
            response.Errors[0].Error!.RefDate.ShouldBe(TestUtility.ParseUTCDateTime("2024-05-01T10:00:00Z"));
            response.Errors[0].Error!.MinGapDays.ShouldBe(2);
        }

        [Fact]
        public void TestSimklSyncEditMemosResponseDefaultConstructor()
        {
            var response = new SimklSyncEditMemosResponse();

            response.Updated.ShouldBeNull();
            response.NotFound.ShouldBeNull();
            response.Errors.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncEditMemosResponseFromJson()
        {
            SimklSyncEditMemosResponse? response = await TestUtility.DeserializeJsonAsync<SimklSyncEditMemosResponse>("Sync\\historyeditmemosresponse.json");

            response.ShouldNotBeNull();
            response.Updated.ShouldNotBeNull();
            response.Updated.Movies.ShouldBe(0U);
            response.Updated.Shows.ShouldBe(1U);
            response.Updated.Statuses.ShouldNotBeNull();
            response.Updated.Statuses.Count.ShouldBe(1);
            response.Updated.Statuses[0].Request!.Value.GetProperty("memo").GetString().ShouldBe("Rewatch with subtitles");

            response.NotFound.ShouldNotBeNull();
            response.NotFound.Episodes.ShouldNotBeNull();
            response.NotFound.Episodes.ShouldBeEmpty();

            response.Errors.ShouldNotBeNull();
            response.Errors.Count.ShouldBe(1);
            response.Errors[0].Request!.Value.GetProperty("memo").GetString().ShouldBe("a\n\n\nb");
            response.Errors[0].Error.ShouldNotBeNull();
            response.Errors[0].Error!.Code.ShouldBe(SimklEditMemosErrorCode.MemoNewlineRun);
        }
    }
}
