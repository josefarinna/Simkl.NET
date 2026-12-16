using System.Net;

namespace SimklNET.CustomListsModule
{
    public sealed class ListItemsTests
    {
        private const uint ListID = 259709;
        private const string ItemsRequestContent = """{"movies":[{"ids":{"simkl":472214},"user_position":1}],"anime":[{"ids":{"mal":"20"}}]}""";

        private static SimklCustomListItemsPost ItemsPost => new()
        {
            Movies = [new SimklCustomListItemPost { IDs = new SimklIDs { Simkl = 472214 }, UserPosition = 1 }],
            Anime = [new SimklCustomListItemPost { IDs = new SimklIDs { MAL = "20" } }]
        };

        [Theory]
        [InlineData(null, "lists/259709/items")]
        [InlineData(true, "lists/259709/items?allow_reorder=yes")]
        public async Task TestAddItemsWithID(bool? allowReorder, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("CustomLists\\items_added.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri);
            ModuleTestUtility.AddMockExpectationResponse(client, requestUri, ItemsRequestContent, responseContent);

            SimklResponse<SimklCustomListItemsResponse> response = await client.CustomLists.AddItemsAsync(ListID, ItemsPost, allowReorder,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Added.ShouldBe(3U);
            response.Content.WrongType.ShouldNotBeNull();
            response.Content.WrongType.Count.ShouldBe(1);
            response.Content.List.ShouldNotBeNull();
            response.Content.List.ID.ShouldBe(ListID);
        }

        [Fact]
        public async Task TestAddItemsWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/259709/items", HttpStatusCode.NotFound);

            Func<Task<SimklResponse<SimklCustomListItemsResponse>>> act = () => client.CustomLists.AddItemsAsync(ListID, ItemsPost,
                cancellationToken: TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.ReasonPhrase.ShouldBe($"List Not Found - no custom list with ID {ListID}");
        }

        [Fact]
        public async Task TestAddItemsWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/259709/items");
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.CustomLists.AddItemsAsync(0, ItemsPost, cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklRequestValidationException>(() => client.CustomLists.AddItemsAsync(ListID, null!, cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.CustomLists.AddItemsAsync(ListID, new SimklCustomListItemsPost(), cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.CustomLists.AddItemsAsync(ListID, new SimklCustomListItemsPost { Movies = [new SimklCustomListItemPost()] }, cancellationToken: cancellationToken));
        }

        [Fact]
        public async Task TestRemoveItemsWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("CustomLists\\items_removed.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/259709/items/remove");
            ModuleTestUtility.AddMockExpectationResponse(client, "lists/259709/items/remove", ItemsRequestContent, responseContent);

            SimklResponse<SimklCustomListItemsResponse> response = await client.CustomLists.RemoveItemsAsync(ListID, ItemsPost,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Deleted.ShouldBe(1U);
            response.Content.NotFound.ShouldNotBeNull();
            response.Content.NotFound.Count.ShouldBe(2);
        }

        [Fact]
        public async Task TestRemoveItemsWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/259709/items/remove", HttpStatusCode.NotFound);

            Func<Task<SimklResponse<SimklCustomListItemsResponse>>> act = () => client.CustomLists.RemoveItemsAsync(ListID, ItemsPost,
                TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.ReasonPhrase.ShouldBe($"List Not Found - no custom list with ID {ListID}");
        }

        [Fact]
        public async Task TestRemoveItemsWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/259709/items/remove");
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.CustomLists.RemoveItemsAsync(0, ItemsPost, cancellationToken));
            await Should.ThrowAsync<SimklRequestValidationException>(() => client.CustomLists.RemoveItemsAsync(ListID, null!, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.CustomLists.RemoveItemsAsync(ListID, new SimklCustomListItemsPost(), cancellationToken));
        }
    }
}
