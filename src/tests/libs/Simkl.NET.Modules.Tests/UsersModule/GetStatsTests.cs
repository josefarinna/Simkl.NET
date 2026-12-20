using System.Net;

namespace SimklNET.UsersModule
{
    public sealed class GetStatsTests
    {
        private const uint UserID = 123456;
        private const string GetStatsUri = "users/123456/stats";

        [Fact]
        public async Task TestGetStatsWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Users\\stats.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(GetStatsUri, responseContent);

            SimklResponse<SimklUserStats> response = await client.Users.GetStatsAsync(UserID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.TotalMinutes.ShouldBe(245310U);
            response.Content.Movies!.Completed!.Count.ShouldBe(312U);
            response.Content.TV!.Watching!.LeftToWatchEpisodes.ShouldBe(310U);
            response.Content.Anime!.Completed!.Count.ShouldBe(70U);
            response.Content.WatchedLastWeek!.TotalMinutes.ShouldBe(845U);
        }

        [Fact]
        public async Task TestGetStatsWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetStatsUri, HttpStatusCode.NotFound);

            Func<Task<SimklResponse<SimklUserStats>>> act = () => client.Users.GetStatsAsync(UserID, TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.Message.ShouldContain($"User Not Found - no user with ID {UserID}");
        }

        [Fact]
        public async Task TestGetStatsWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetStatsUri);

            Func<Task<SimklResponse<SimklUserStats>>> act = () => client.Users.GetStatsAsync(0, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();
        }
    }
}
