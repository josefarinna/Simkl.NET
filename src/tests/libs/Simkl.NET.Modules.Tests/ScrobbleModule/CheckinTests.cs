using System.Net;

namespace SimklNET.ScrobbleModule
{
    public sealed class CheckinTests
    {
        private const string CheckinUri = "scrobble/checkin";

        private static readonly SimklScrobblePost s_scrobblePost = new()
        {
            Movie = new SimklMovie { IDs = new SimklIDs { Simkl = 752138 } }
        };

        [Theory]
        [InlineData(null, null, CheckinUri)]
        [InlineData(true, null, $"{CheckinUri}?allow_rewatch=yes")]
        [InlineData(null, 70U, $"{CheckinUri}?min_progress=70")]
        [InlineData(true, 70U, $"{CheckinUri}?allow_rewatch=yes&min_progress=70")]
        public async Task TestCheckin(bool? allowRewatch, uint? minProgress, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Scrobble\\checkin.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri);
            ModuleTestUtility.AddMockExpectationResponse(client, requestUri, """{"movie":{"ids":{"simkl":752138}}}""", responseContent);
            SimklResponse<SimklScrobble> response = await client.Scrobble.CheckinAsync(s_scrobblePost, allowRewatch, minProgress, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ID.ShouldBe(10916896U);
            response.Content.Action.ShouldBe(SimklScrobbleAction.Checkin);
            response.Content.Progress.ShouldBe(12.5f);
            response.Content.Movie.ShouldNotBeNull();
            response.Content.Movie.Title.ShouldBe("Dune: Part Two");
        }

        [Fact]
        public async Task TestCheckinThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(CheckinUri, HttpStatusCode.NotFound);

            await Should.ThrowAsync<SimklApiNotFoundException>(()
                => client.Scrobble.CheckinAsync(s_scrobblePost, cancellationToken: TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task TestCheckinThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(CheckinUri);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Scrobble.CheckinAsync(null!, cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.Scrobble.CheckinAsync(new SimklScrobblePost(), cancellationToken: cancellationToken));
            await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.Scrobble.CheckinAsync(s_scrobblePost, minProgress: 101, cancellationToken: cancellationToken));
        }
    }
}
