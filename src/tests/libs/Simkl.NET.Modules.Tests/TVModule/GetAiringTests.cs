using System.Globalization;

namespace SimklNET.TVModule
{
    public sealed class GetAiringTests
    {
        [Theory]
        [InlineData(null, null, "tv/airing")]
        [InlineData("2026-05-16", null, "tv/airing?date=16-05-2026")]
        [InlineData(null, SimklAiringSortOrder.Rank, "tv/airing?sort=rank")]
        [InlineData("2026-05-16", SimklAiringSortOrder.Popularity, "tv/airing?date=16-05-2026&sort=popularity")]
        public async Task TestGetAiring(string? date, SimklAiringSortOrder? sort, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\airing.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklListResponse<SimklAiringItem> response = await client.TV.GetAiringAsync(
                date is not null ? DateTime.Parse(date, CultureInfo.InvariantCulture) : null, sort, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);
            response[0].Title.ShouldBe("Men on a Mission");
            response[0].Episode.ShouldNotBeNull();
            response[0].Episode!.Number.ShouldBe(18U);
        }

        [Theory]
        [InlineData(0, DateTimeKind.Local)]
        [InlineData(23, DateTimeKind.Local)]
        [InlineData(0, DateTimeKind.Utc)]
        [InlineData(23, DateTimeKind.Utc)]
        public async Task TestGetAiringKeepsTheDay(int hour, DateTimeKind kind)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\airing.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("tv/airing?date=16-05-2026", responseContent);

            SimklListResponse<SimklAiringItem> response = await client.TV.GetAiringAsync(new DateTime(2026, 5, 16, hour, 30, 0, kind),
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
        }
    }
}
