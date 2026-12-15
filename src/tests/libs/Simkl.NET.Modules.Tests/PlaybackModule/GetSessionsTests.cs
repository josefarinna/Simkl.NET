namespace SimklNET.PlaybackModule
{
    public sealed class GetSessionsTests
    {
        private const string GetSessionsUri = "sync/playback";
        private const string DateFrom = "2026-10-01T00:00:00Z";
        private const string DateTo = "2026-10-31T00:00:00Z";

        [Theory]
        [InlineData(null, null, null, null, null, GetSessionsUri)]
        [InlineData(SimklPlaybackItemType.Movie, null, null, null, null, $"{GetSessionsUri}/movies")]
        [InlineData(null, DateFrom, null, null, null, $"{GetSessionsUri}?date_from=2026-10-01T00:00:00.000Z")]
        [InlineData(null, null, DateTo, null, null, $"{GetSessionsUri}?date_to=2026-10-31T00:00:00.000Z")]
        [InlineData(null, null, null, false, null, $"{GetSessionsUri}?hide_watched=false")]
        [InlineData(null, null, null, null, 5U, $"{GetSessionsUri}?limit=5")]
        [InlineData(SimklPlaybackItemType.Episode, DateFrom, DateTo, true, 5U,
                    $"{GetSessionsUri}/episodes?limit=5&hide_watched=true&date_from=2026-10-01T00:00:00.000Z&date_to=2026-10-31T00:00:00.000Z")]
        public async Task TestGetSessions(SimklPlaybackItemType? type, string? dateFrom, string? dateTo, bool? hideWatched, uint? limit, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Playback\\playback.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklListResponse<SimklPlaybackSession> response = await client.Playback.GetSessionsAsync(type,
                dateFrom != null ? TestUtility.ParseUTCDateTime(dateFrom) : null, dateTo != null ? TestUtility.ParseUTCDateTime(dateTo) : null,
                hideWatched, limit, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(3);

            response[0].ID.ShouldBe(61873794U);
            response[0].Type.ShouldBe(SimklPlaybackItemType.Episode);
            response[0].Anime.ShouldNotBeNull();
            response[1].ID.ShouldBe(61873788U);
            response[1].Show.ShouldNotBeNull();
            response[2].ID.ShouldBe(61873782U);
            response[2].Type.ShouldBe(SimklPlaybackItemType.Movie);
            response[2].Movie.ShouldNotBeNull();
        }
    }
}
