using System.Net;

namespace SimklNET.CustomListsModule
{
    public sealed class GetListTests
    {
        private const uint ListID = 259709;

        [Theory]
        [InlineData(null, null, null, null, null, "lists/259709")]
        [InlineData("rank", null, null, null, null, "lists/259709?sort=rank")]
        [InlineData(null, SimklSortDirection.Ascending, null, null, null, "lists/259709?direction=asc")]
        [InlineData(null, null, true, null, null, "lists/259709?extended=full")]
        [InlineData(null, null, null, 1U, null, "lists/259709?page=1")]
        [InlineData(null, null, null, null, 2U, "lists/259709?limit=2")]
        [InlineData("rank", SimklSortDirection.Ascending, true, 1U, 2U, "lists/259709?sort=rank&direction=asc&extended=full&page=1&limit=2")]
        public async Task TestGetListWithID(string? sort, SimklSortDirection? direction, bool? extendedInfo, uint? page, uint? limit, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("CustomLists\\customlist.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklResponse<SimklCustomList> response = await client.CustomLists.GetListAsync(ListID, sort, direction, extendedInfo, page, limit,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ID.ShouldBe(ListID);
            response.Content.Name.ShouldBe("Simkl.NET test");
            response.Content.Pagination.ShouldNotBeNull();
            response.Content.Pagination.TotalPages.ShouldBe(2U);
            response.Content.Items.ShouldNotBeNull();
            response.Content.Items.Count.ShouldBe(2);
            response.Content.Items[0].Title.ShouldBe("Inception");
        }

        [Fact]
        public async Task TestGetListWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/259709", HttpStatusCode.NotFound);

            Func<Task<SimklResponse<SimklCustomList>>> act = () => client.CustomLists.GetListAsync(ListID, cancellationToken: TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.Message.ShouldContain($"List Not Found - no custom list with ID {ListID}");
        }

        [Fact]
        public async Task TestGetListWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/0");

            Func<Task<SimklResponse<SimklCustomList>>> act = () => client.CustomLists.GetListAsync(0, cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();
        }
    }
}
