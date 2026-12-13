namespace SimklNET.Json.Sync
{
    public sealed class SimklSyncActivitiesTests
    {
        [Fact]
        public void TestSimklSyncActivitiesDefaultConstructor()
        {
            var activities = new SimklSyncActivities();

            activities.All.ShouldBeNull();
            activities.Settings.ShouldBeNull();
            activities.TVShows.ShouldBeNull();
            activities.Anime.ShouldBeNull();
            activities.Movies.ShouldBeNull();
            activities.CustomLists.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklSyncActivitiesFromJson()
        {
            SimklSyncActivities? activities = await TestUtility.DeserializeJsonAsync<SimklSyncActivities>("Sync\\activities.json");

            activities.ShouldNotBeNull();
            activities.All.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T07:12:20Z"));

            activities.Settings.ShouldNotBeNull();
            activities.Settings.All.ShouldBe(TestUtility.ParseUTCDateTime("2026-02-15T22:53:03Z"));

            activities.TVShows.ShouldNotBeNull();
            activities.TVShows.All.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:49:56Z"));
            activities.TVShows.RatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-10T05:34:55Z"));
            activities.TVShows.Playback.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-11T10:36:01Z"));
            activities.TVShows.PlanToWatch.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-10T05:42:42Z"));
            activities.TVShows.Watching.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-04T19:40:58Z"));
            activities.TVShows.Completed.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-11T11:50:21Z"));
            activities.TVShows.Hold.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:49:57Z"));
            activities.TVShows.Dropped.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:49:58Z"));
            activities.TVShows.RemovedFromList.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-10T05:34:56Z"));

            activities.Anime.ShouldNotBeNull();
            activities.Anime.All.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:50:38Z"));
            activities.Anime.RatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-10T05:34:55Z"));
            activities.Anime.Playback.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:50:39Z"));
            activities.Anime.PlanToWatch.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:41:53Z"));
            activities.Anime.Watching.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:43:00Z"));
            activities.Anime.Completed.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:42:42Z"));
            activities.Anime.Hold.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:42:05Z"));
            activities.Anime.Dropped.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:49:56Z"));
            activities.Anime.RemovedFromList.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-10T05:34:57Z"));

            activities.Movies.ShouldNotBeNull();
            activities.Movies.All.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:50:40Z"));
            activities.Movies.RatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:43:20Z"));
            activities.Movies.Playback.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:50:41Z"));
            activities.Movies.PlanToWatch.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:43:11Z"));
            activities.Movies.Watching.ShouldBeNull();
            activities.Movies.Completed.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:43:15Z"));
            activities.Movies.Hold.ShouldBeNull();
            activities.Movies.Dropped.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:49:59Z"));
            activities.Movies.RemovedFromList.ShouldBe(TestUtility.ParseUTCDateTime("2026-04-10T05:34:58Z"));

            activities.CustomLists.ShouldNotBeNull();
            activities.CustomLists.Lists.ShouldNotBeNull();
            activities.CustomLists.Lists.All.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T07:12:20Z"));
            activities.CustomLists.Lists.Regular.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T07:12:21Z"));
            activities.CustomLists.Lists.Favorites.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T06:58:02Z"));
            activities.CustomLists.Lists.Recommendations.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-13T21:04:39Z"));
            activities.CustomLists.Lists.Auto.ShouldBe(TestUtility.ParseUTCDateTime("2026-05-14T07:05:11Z"));
        }
    }
}
