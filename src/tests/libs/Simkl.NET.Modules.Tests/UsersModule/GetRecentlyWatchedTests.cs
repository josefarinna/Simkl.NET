using System.Net;

namespace SimklNET.UsersModule
{
    public sealed class GetRecentlyWatchedTests
    {
        private const uint UserID = 123456;
        private const string GetRecentlyWatchedUri = "users/recently-watched-background/123456";

        [Fact]
        public async Task TestGetRecentlyWatchedWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Users\\recently_watched.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetRecentlyWatchedUri, responseContent);

            SimklResponse<SimklUserRecentlyWatched> response = await client.Users.GetRecentlyWatchedAsync(UserID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ID.ShouldBe(53078U);
            response.Content.Title.ShouldBe("Star Wars");
            response.Content.Poster.ShouldBe("68/6842793e5fcdc7a2");
        }

        [Fact]
        public async Task TestGetRecentlyWatchedWithIDWithoutTitle()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Users\\null.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetRecentlyWatchedUri, responseContent);

            SimklResponse<SimklUserRecentlyWatched> response = await client.Users.GetRecentlyWatchedAsync(UserID, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeFalse();
            response.Content.ShouldBeNull();
        }

        [Fact]
        public async Task TestGetRecentlyWatchedWithIDFromArray()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Users\\recently_watched_array.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetRecentlyWatchedUri, responseContent);

            SimklResponse<SimklUserRecentlyWatched> response = await client.Users.GetRecentlyWatchedAsync(UserID, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull().ID.ShouldBe(53078U);
        }

        [Fact]
        public async Task TestGetRecentlyWatchedWithIDFromEmptyArray()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Users\\empty_array.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetRecentlyWatchedUri, responseContent);

            SimklResponse<SimklUserRecentlyWatched> response = await client.Users.GetRecentlyWatchedAsync(UserID, TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeFalse();
        }

        [Fact]
        public async Task TestGetRecentlyWatchedWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetRecentlyWatchedUri, HttpStatusCode.NotFound);

            Func<Task<SimklResponse<SimklUserRecentlyWatched>>> act = () => client.Users.GetRecentlyWatchedAsync(UserID, TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.ReasonPhrase.ShouldBe($"User Not Found - no user with ID {UserID}");
        }

        [Fact]
        public async Task TestGetRecentlyWatchedWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetRecentlyWatchedUri);

            Func<Task<SimklResponse<SimklUserRecentlyWatched>>> act = () => client.Users.GetRecentlyWatchedAsync(0, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();
        }
    }
}
