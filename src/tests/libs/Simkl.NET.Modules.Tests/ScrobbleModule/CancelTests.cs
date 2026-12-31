using System.Net;
using System.Text;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.ScrobbleModule
{
    public sealed class CancelTests
    {
        private const string CancelUri = "scrobble/cancel";

        private static readonly SimklScrobblePost s_scrobblePost = new()
        {
            Show = new SimklShow { IDs = new SimklIDs { Simkl = 1411674 } },
            Episode = new SimklScrobbleEpisode { Season = 2, Number = 1 }
        };

        [Fact]
        public async Task TestCancel()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Scrobble/cancel.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(CancelUri);
            ModuleTestUtility.AddMockExpectationResponse(client, CancelUri, """{"show":{"ids":{"simkl":1411674}},"episode":{"season":2,"number":1}}""", responseContent);
            SimklResponse<SimklScrobble> response = await client.Scrobble.CancelAsync(s_scrobblePost, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ID.ShouldBe(0U);
            response.Content.Action.ShouldBe(SimklScrobbleAction.Cancel);
            response.Content.Progress.ShouldBe(0f);
            response.Content.Movie.ShouldBeNull();
            response.Content.Show.ShouldBeNull();
        }

        [Fact]
        public async Task TestCancelThrowsApiException()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Scrobble/cancel_conflict.json");

            SimklClient client = ModuleTestUtility.GetClient(CancelUri, _ => new HttpResponseMessage(HttpStatusCode.Conflict)
            {
                Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
            });

            SimklApiConflictException exception = await Should.ThrowAsync<SimklApiConflictException>(()
                => client.Scrobble.CancelAsync(s_scrobblePost, TestContext.Current.CancellationToken));

            exception.Message.ShouldContain("Conflict - the item has no check-in and no running or paused playback");
            exception.Error.ShouldBe("empty");
            exception.ErrorMessage.ShouldBe("This item has no active or paused playback");
            exception.WatchedAt.ShouldBeNull();
            exception.ExpiresAt.ShouldBeNull();

            client = ModuleTestUtility.GetOAuthClient(CancelUri, HttpStatusCode.NotFound);
            await Should.ThrowAsync<SimklApiNotFoundException>(() => client.Scrobble.CancelAsync(s_scrobblePost, TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task TestCancelThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(CancelUri);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Scrobble.CancelAsync(null!, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.Scrobble.CancelAsync(new SimklScrobblePost(), cancellationToken));
        }
    }
}
