namespace SimklNET.SyncModule
{
    public sealed class GetActivitiesTests
    {
        private const string GetActivitiesUri = "sync/activities";

        [Fact]
        public async Task TestGetActivities()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\activities.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetActivitiesUri, responseContent);
            SimklResponse<SimklSyncActivities> response = await client.Sync.GetActivitiesAsync(TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            SimklSyncActivities activities = response.Content;

            activities.All.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T07:12:20Z"));
            activities.Settings.ShouldNotBeNull();
            activities.TVShows.ShouldNotBeNull();
            activities.TVShows.Watching.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-04T19:40:58Z"));
            activities.Anime.ShouldNotBeNull();
            activities.Movies.ShouldNotBeNull();
            activities.Movies.Completed.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:43:15Z"));
            activities.CustomLists.ShouldNotBeNull();
            activities.CustomLists.Lists.ShouldNotBeNull();
        }
    }
}
