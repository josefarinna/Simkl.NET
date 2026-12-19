using System.Net;

namespace SimklNET.PlaybackModule
{
    public sealed class RemoveSessionTests
    {
        private const uint PlaybackID = TestConstants.Playback.PlaybackID;
        private const string RemoveSessionUri = "sync/playback/7234";

        [Fact]
        public async Task TestRemoveSessionWithID()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RemoveSessionUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RemoveSessionUri, null, HttpStatusCode.NoContent);
            SimklResponse response = await client.Playback.RemoveSessionAsync(PlaybackID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestRemoveSessionWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RemoveSessionUri, HttpStatusCode.NotFound);

            Func<Task<SimklResponse>> act = () => client.Playback.RemoveSessionAsync(PlaybackID, TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.ReasonPhrase.ShouldBe($"Playback Not Found - no playback session with ID {PlaybackID}");
        }

        [Fact]
        public async Task TestRemoveSessionWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(RemoveSessionUri, HttpStatusCode.NoContent);

            Func<Task<SimklResponse>> act = () => client.Playback.RemoveSessionAsync(0, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();
        }
    }
}
