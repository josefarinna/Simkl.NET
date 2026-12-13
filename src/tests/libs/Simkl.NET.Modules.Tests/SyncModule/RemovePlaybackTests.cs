using System.Net;

namespace SimklNET.SyncModule
{
    public sealed class RemovePlaybackTests
    {
        private const uint PlaybackID = TestConstants.Playback.PlaybackID;
        private const string RemovePlaybackUri = "sync/playback/7234";

        [Fact]
        public async Task TestRemovePlaybackWithID()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RemovePlaybackUri, HttpStatusCode.NoContent);
            SimklResponse response = await client.Sync.RemovePlaybackAsync(PlaybackID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestRemovePlaybackWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RemovePlaybackUri, HttpStatusCode.NotFound);

            Func<Task<SimklResponse>> act = () => client.Sync.RemovePlaybackAsync(PlaybackID, TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.ReasonPhrase.ShouldBe($"Playback Not Found - no playback session with ID {PlaybackID}");
        }

        [Fact]
        public async Task TestRemovePlaybackWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RemovePlaybackUri, HttpStatusCode.NoContent);

            Func<Task<SimklResponse>> act = () => client.Sync.RemovePlaybackAsync(0, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();
        }
    }
}
