using System.Net;

namespace SimklNET.ScrobbleModule
{
    public sealed class PauseTests
    {
        private const string PauseUri = "scrobble/pause";

        private static readonly SimklScrobblePost s_scrobblePost = new()
        {
            Progress = 50,
            Movie = new SimklMovie { Title = "Inception", Year = 2010, IDs = new SimklIDs { Simkl = 472214 } }
        };

        [Fact]
        public async Task TestPause()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Scrobble\\pause.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(PauseUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PauseUri, """{"progress":50,"movie":{"title":"Inception","year":2010,"ids":{"simkl":472214}}}""", responseContent);
            SimklResponse<SimklScrobble> response = await client.Scrobble.PauseAsync(s_scrobblePost, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ID.ShouldBe(35148628U);
            response.Content.Action.ShouldBe(SimklScrobbleAction.Pause);
            response.Content.Progress.ShouldBe(50f);
            response.Content.Movie.ShouldNotBeNull();
            response.Content.Movie.Title.ShouldBe("Inception");
        }

        [Fact]
        public async Task TestPauseThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(PauseUri, HttpStatusCode.NotFound);

            await Should.ThrowAsync<SimklApiNotFoundException>(() => client.Scrobble.PauseAsync(s_scrobblePost, TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task TestPauseThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(PauseUri);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Scrobble.PauseAsync(null!, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.Scrobble.PauseAsync(new SimklScrobblePost { Progress = 10 }, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.Scrobble.PauseAsync(s_scrobblePost with { Progress = null }, cancellationToken));
        }
    }
}
