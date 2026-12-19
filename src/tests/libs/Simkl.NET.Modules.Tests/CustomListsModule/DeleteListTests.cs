using System.Net;

namespace SimklNET.CustomListsModule
{
    public sealed class DeleteListTests
    {
        private const uint ListID = 259709;
        private const string DeleteListUri = "lists/259709";

        [Fact]
        public async Task TestDeleteListWithID()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(DeleteListUri);
            ModuleTestUtility.AddMockExpectationResponse(client, DeleteListUri, null, HttpStatusCode.NoContent);
            SimklResponse response = await client.CustomLists.DeleteListAsync(ListID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestDeleteListWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(DeleteListUri, HttpStatusCode.NotFound);

            Func<Task<SimklResponse>> act = () => client.CustomLists.DeleteListAsync(ListID, TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.ReasonPhrase.ShouldBe($"List Not Found - no custom list with ID {ListID}");
        }

        [Fact]
        public async Task TestDeleteListWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(DeleteListUri, HttpStatusCode.NoContent);

            Func<Task<SimklResponse>> act = () => client.CustomLists.DeleteListAsync(0, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();
        }
    }
}
