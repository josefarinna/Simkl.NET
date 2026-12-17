using System.Globalization;

namespace SimklNET.AnimeModule
{
    public sealed class GetAiringTests
    {
        [Theory]
        [InlineData(null, null, "anime/airing")]
        [InlineData("2026-05-16", null, "anime/airing?date=16-05-2026")]
        [InlineData(null, SimklAiringSortOrder.Rank, "anime/airing?sort=rank")]
        [InlineData("2026-05-16", SimklAiringSortOrder.Popularity, "anime/airing?date=16-05-2026&sort=popularity")]
        public async Task TestGetAiring(string? date, SimklAiringSortOrder? sort, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\airing.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklListResponse<SimklAiringItem> response = await client.Anime.GetAiringAsync(
                date is not null ? DateTime.Parse(date, CultureInfo.InvariantCulture) : null, sort, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);
            response[0].Title.ShouldBe("FX Fighter Kurumi-chan");
            response[0].Episode.ShouldNotBeNull();
            response[0].Episode!.Number.ShouldBe(12U);
        }

        [Theory]
        [InlineData(0, DateTimeKind.Local)]
        [InlineData(23, DateTimeKind.Local)]
        [InlineData(0, DateTimeKind.Utc)]
        [InlineData(23, DateTimeKind.Utc)]
        public async Task TestGetAiringKeepsTheDay(int hour, DateTimeKind kind)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\airing.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("anime/airing?date=16-05-2026", responseContent);

            SimklListResponse<SimklAiringItem> response = await client.Anime.GetAiringAsync(new DateTime(2026, 5, 16, hour, 30, 0, kind),
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
        }
    }
}
