namespace SimklNET.Json.Users
{
    public sealed class SimklUserRecentlyWatchedTests
    {
        [Fact]
        public void TestSimklUserRecentlyWatchedDefaultConstructor()
        {
            var recentlyWatched = new SimklUserRecentlyWatched();

            recentlyWatched.ID.ShouldBeNull();
            recentlyWatched.Url.ShouldBeNull();
            recentlyWatched.Title.ShouldBeNull();
            recentlyWatched.Poster.ShouldBeNull();
            recentlyWatched.Fanart.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklUserRecentlyWatchedFromJson()
        {
            SimklUserRecentlyWatched? recentlyWatched = await TestUtility.DeserializeJsonAsync<SimklUserRecentlyWatched>("Users\\recently_watched.json");

            recentlyWatched.ShouldNotBeNull();
            recentlyWatched.ID.ShouldBe(53078U);
            recentlyWatched.Url.ShouldBe("https://simkl.com/movies/53078/star-wars");
            recentlyWatched.Title.ShouldBe("Star Wars");
            recentlyWatched.Poster.ShouldBe("68/6842793e5fcdc7a2");
            recentlyWatched.Fanart.ShouldBe("53/5394a5b7d5e0e86e");
        }
    }
}
