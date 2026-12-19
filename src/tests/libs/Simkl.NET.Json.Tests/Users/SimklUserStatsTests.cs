namespace SimklNET.Json.Users
{
    public sealed class SimklUserStatsTests
    {
        [Fact]
        public void TestSimklUserStatsDefaultConstructor()
        {
            var stats = new SimklUserStats();

            stats.TotalMinutes.ShouldBeNull();
            stats.Movies.ShouldBeNull();
            stats.TV.ShouldBeNull();
            stats.Anime.ShouldBeNull();
            stats.WatchedLastWeek.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklUserStatsFromJson()
        {
            SimklUserStats? stats = await TestUtility.DeserializeJsonAsync<SimklUserStats>("Users\\stats.json");

            stats.ShouldNotBeNull();
            stats.TotalMinutes.ShouldBe(245310U);

            SimklUserMovieStats? movies = stats.Movies;
            movies.ShouldNotBeNull();
            movies.TotalMinutes.ShouldBe(38450U);
            movies.PlanToWatch.ShouldNotBeNull();
            movies.PlanToWatch.Minutes.ShouldBe(12600U);
            movies.PlanToWatch.Count.ShouldBe(105U);
            movies.Dropped.ShouldNotBeNull();
            movies.Dropped.Minutes.ShouldBe(480U);
            movies.Dropped.Count.ShouldBe(4U);
            movies.Completed.ShouldNotBeNull();
            movies.Completed.Minutes.ShouldBe(38450U);
            movies.Completed.Count.ShouldBe(312U);

            SimklUserShowStats? tv = stats.TV;
            tv.ShouldNotBeNull();
            tv.TotalMinutes.ShouldBe(150240U);
            tv.Watching.ShouldNotBeNull();
            tv.Watching.WatchedEpisodeCount.ShouldBe(820U);
            tv.Watching.Count.ShouldBe(25U);
            tv.Watching.LeftToWatchEpisodes.ShouldBe(310U);
            tv.Watching.LeftToWatchMinutes.ShouldBe(14250U);
            tv.Watching.TotalEpisodeCount.ShouldBe(1130U);
            tv.Hold.ShouldNotBeNull();
            tv.Hold.Count.ShouldBe(3U);
            tv.Hold.LeftToWatchMinutes.ShouldBe(3900U);
            tv.PlanToWatch.ShouldNotBeNull();
            tv.PlanToWatch.WatchedEpisodeCount.ShouldBe(0U);
            tv.PlanToWatch.TotalEpisodeCount.ShouldBe(640U);
            tv.Dropped.ShouldNotBeNull();
            tv.Dropped.WatchedEpisodeCount.ShouldBe(12U);
            tv.Dropped.Count.ShouldBe(2U);
            tv.Dropped.LeftToWatchEpisodes.ShouldBeNull();
            tv.Dropped.LeftToWatchMinutes.ShouldBeNull();
            tv.Dropped.TotalEpisodeCount.ShouldBeNull();
            tv.Completed.ShouldNotBeNull();
            tv.Completed.WatchedEpisodeCount.ShouldBe(2560U);
            tv.Completed.Count.ShouldBe(96U);

            SimklUserShowStats? anime = stats.Anime;
            anime.ShouldNotBeNull();
            anime.TotalMinutes.ShouldBe(56620U);
            anime.Watching!.TotalEpisodeCount.ShouldBe(240U);
            anime.Hold!.Count.ShouldBe(0U);
            anime.PlanToWatch!.LeftToWatchMinutes.ShouldBe(4896U);
            anime.Dropped!.Count.ShouldBe(1U);
            anime.Completed!.WatchedEpisodeCount.ShouldBe(2210U);

            SimklUserWeekStats? week = stats.WatchedLastWeek;
            week.ShouldNotBeNull();
            week.TotalMinutes.ShouldBe(845U);
            week.MovieMinutes.ShouldBe(240U);
            week.TVMinutes.ShouldBe(485U);
            week.AnimeMinutes.ShouldBe(120U);
        }
    }
}
