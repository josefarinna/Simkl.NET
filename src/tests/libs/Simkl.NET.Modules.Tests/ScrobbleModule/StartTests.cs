using System.Net;

namespace SimklNET.ScrobbleModule
{
    public sealed class StartTests
    {
        private const string StartUri = "scrobble/start";

        private static readonly SimklScrobblePost s_scrobblePost = new()
        {
            Progress = 25,
            Anime = new SimklShow { IDs = new SimklIDs { Simkl = 831411 } },
            Episode = new SimklScrobbleEpisode { Season = 1, Number = 1 }
        };

        [Theory]
        [InlineData(null, StartUri)]
        [InlineData(90U, $"{StartUri}?min_progress=90")]
        public async Task TestStart(uint? minProgress, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Scrobble\\start.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri);
            ModuleTestUtility.AddMockExpectationResponse(client, requestUri, """{"progress":25,"anime":{"ids":{"simkl":831411}},"episode":{"season":1,"number":1}}""", responseContent);
            SimklResponse<SimklScrobble> response = await client.Scrobble.StartAsync(s_scrobblePost, minProgress, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ID.ShouldBe(0U);
            response.Content.Action.ShouldBe(SimklScrobbleAction.Start);
            response.Content.Progress.ShouldBe(25f);
            response.Content.Anime.ShouldNotBeNull();
            response.Content.Anime.IDs.ShouldNotBeNull();
            response.Content.Anime.IDs.Simkl.ShouldBe(831411U);
            response.Content.Episode.ShouldNotBeNull();
            response.Content.Episode.Title.ShouldBe("Cruelty");
        }

        [Fact]
        public async Task TestStartThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(StartUri, HttpStatusCode.NotFound);

            SimklApiNotFoundException exception = await Should.ThrowAsync<SimklApiNotFoundException>(()
                => client.Scrobble.StartAsync(s_scrobblePost, cancellationToken: TestContext.Current.CancellationToken));

            exception.ReasonPhrase.ShouldStartWith("Item Not Found");
        }

        [Fact]
        public async Task TestStartThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(StartUri);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Scrobble.StartAsync(null!, cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.Scrobble.StartAsync(new SimklScrobblePost { Progress = 10 }, cancellationToken: cancellationToken));

            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.Scrobble.StartAsync(s_scrobblePost with { Progress = null }, cancellationToken: cancellationToken));

            await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.Scrobble.StartAsync(s_scrobblePost, 49, cancellationToken));
            await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.Scrobble.StartAsync(s_scrobblePost, 101, cancellationToken));
        }
    }
}
