using System.Net;

namespace SimklNET.CustomListsModule
{
    public sealed class GetUserListsTests
    {
        private const uint UserID = 123456;

        [Theory]
        [InlineData(null, null, null, null, null, null, "lists/user/123456")]
        [InlineData(SimklCustomListsSortOrder.Trending, null, null, null, null, null, "lists/user/123456?sort=trending")]
        [InlineData(null, SimklSortDirection.Descending, null, null, null, null, "lists/user/123456?direction=desc")]
        [InlineData(null, null, true, null, null, null, "lists/user/123456?followed=true")]
        [InlineData(null, null, null, true, null, null, "lists/user/123456?collaborants=true")]
        [InlineData(null, null, null, null, 1U, null, "lists/user/123456?page=1")]
        [InlineData(null, null, null, null, null, 50U, "lists/user/123456?limit=50")]
        [InlineData(SimklCustomListsSortOrder.Updated, SimklSortDirection.Descending, true, true, 1U, 50U,
            "lists/user/123456?sort=updated&direction=desc&followed=true&collaborants=true&page=1&limit=50")]
        public async Task TestGetUserListsWithID(SimklCustomListsSortOrder? sort, SimklSortDirection? direction, bool? followed, bool? collaborations,
            uint? page, uint? limit, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("CustomLists\\userlists.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklResponse<SimklCustomLists> response = await client.CustomLists.GetUserListsAsync(UserID, sort, direction, followed, collaborations,
                page, limit, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Pagination.ShouldNotBeNull();
            response.Content.Pagination.TotalItems.ShouldBe(3U);
            response.Content.Lists.ShouldNotBeNull();
            response.Content.Lists.Count.ShouldBe(3);
            response.Content.Lists[0].Role.ShouldBe(SimklCustomListRole.Owner);
        }

        [Fact]
        public async Task TestGetUserListsWithIDDoesNotSendFalseFlags()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("CustomLists\\userlists.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/user/123456", responseContent);

            SimklResponse<SimklCustomLists> response = await client.CustomLists.GetUserListsAsync(UserID, followed: false, collaborations: false,
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestGetUserListsWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/user/123456", HttpStatusCode.NotFound);

            Func<Task<SimklResponse<SimklCustomLists>>> act = () => client.CustomLists.GetUserListsAsync(UserID,
                cancellationToken: TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.Message.ShouldContain($"User Not Found - no user with ID {UserID}");
        }

        [Fact]
        public async Task TestGetUserListsWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/user/0");

            Func<Task<SimklResponse<SimklCustomLists>>> act = () => client.CustomLists.GetUserListsAsync(0,
                cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<SimklRequestValidationException>();
        }
    }
}
