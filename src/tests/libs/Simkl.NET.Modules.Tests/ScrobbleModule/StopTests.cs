using System.Net;
using System.Text;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.ScrobbleModule
{
    public sealed class StopTests
    {
        private const string StopUri = "scrobble/stop";

        private static readonly SimklScrobblePost s_scrobblePost = new()
        {
            Progress = 95,
            Show = new SimklShow { Title = "NCIS", IDs = new SimklIDs { Simkl = 2131 } },
            Episode = new SimklScrobbleEpisode { Season = 1, Number = 1 }
        };

        [Theory]
        [InlineData(null, null, StopUri)]
        [InlineData(true, null, $"{StopUri}?allow_rewatch=yes")]
        [InlineData(false, null, $"{StopUri}?allow_rewatch=no")]
        [InlineData(null, 70U, $"{StopUri}?min_progress=70")]
        [InlineData(true, 70U, $"{StopUri}?allow_rewatch=yes&min_progress=70")]
        public async Task TestStop(bool? allowRewatch, uint? minProgress, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Scrobble/stop.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri);
            ModuleTestUtility.AddMockExpectationResponse(client, requestUri, """{"progress":95,"show":{"title":"NCIS","ids":{"simkl":2131}},"episode":{"season":1,"number":1}}""", responseContent);
            SimklResponse<SimklScrobble> response = await client.Scrobble.StopAsync(s_scrobblePost, allowRewatch, minProgress, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ID.ShouldBe(35148720U);
            response.Content.Action.ShouldBe(SimklScrobbleAction.Scrobble);
            response.Content.Progress.ShouldBe(95f);
            response.Content.Show.ShouldNotBeNull();
            response.Content.Show.Title.ShouldBe("NCIS");
            response.Content.RewatchID.ShouldBe(265602U);
            response.Content.RewatchStatus.ShouldBe(SimklRewatchStatus.Active);
        }

        [Fact]
        public async Task TestStopThrowsApiException()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Scrobble/conflict.json");

            SimklClient client = ModuleTestUtility.GetClient(StopUri, _ => new HttpResponseMessage(HttpStatusCode.Conflict)
            {
                Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
            });

            SimklApiConflictException exception = await Should.ThrowAsync<SimklApiConflictException>(()
                => client.Scrobble.StopAsync(s_scrobblePost, cancellationToken: TestContext.Current.CancellationToken));

            exception.Message.ShouldContain("Conflict - the item was already scrobbled in the last hour");
            exception.WatchedAt.ShouldNotBeNull();
            exception.WatchedAt.Value.ShouldBe(new DateTime(2024, 5, 1, 23, 0, 0, DateTimeKind.Utc));
            exception.WatchedAt.Value.Kind.ShouldBe(DateTimeKind.Utc);
            exception.ExpiresAt.ShouldNotBeNull();
            exception.ExpiresAt.Value.ShouldBe(new DateTime(2024, 5, 2, 0, 0, 0, DateTimeKind.Utc));

            client = ModuleTestUtility.GetOAuthClient(StopUri, HttpStatusCode.Conflict);
            exception = await Should.ThrowAsync<SimklApiConflictException>(()
                => client.Scrobble.StopAsync(s_scrobblePost, cancellationToken: TestContext.Current.CancellationToken));

            exception.Message.ShouldContain("Conflict - the item was already scrobbled in the last hour");
            exception.WatchedAt.ShouldBeNull();

            client = ModuleTestUtility.GetOAuthClient(StopUri, HttpStatusCode.NotFound);
            await Should.ThrowAsync<SimklApiNotFoundException>(() => client.Scrobble.StopAsync(s_scrobblePost, cancellationToken: TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task TestStopThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(StopUri);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Scrobble.StopAsync(null!, cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.Scrobble.StopAsync(new SimklScrobblePost { Progress = 10 }, cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.Scrobble.StopAsync(s_scrobblePost with { Progress = null }, cancellationToken: cancellationToken));
            await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.Scrobble.StopAsync(s_scrobblePost, minProgress: 30, cancellationToken: cancellationToken));
        }
    }
}
