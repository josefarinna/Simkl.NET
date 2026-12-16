using System.Net;

namespace SimklNET.CustomListsModule
{
    public sealed class UpdateListTests
    {
        private const uint ListID = 259709;
        private const string UpdateListUri = "lists/259709";

        [Fact]
        public async Task TestUpdateListWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("CustomLists\\customlist_created.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(UpdateListUri);
            ModuleTestUtility.AddMockExpectationResponse(client, UpdateListUri,
                """{"privacy":"unlisted","description":{"short":""},"display_number":true}""", responseContent);

            var listPost = new SimklCustomListPost
            {
                Privacy = SimklCustomListPrivacy.Unlisted,
                Description = new SimklCustomListDescription { ShortDescription = "" },
                DisplayNumber = true
            };

            SimklResponse<SimklCustomList> response = await client.CustomLists.UpdateListAsync(ListID, listPost, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ID.ShouldBe(ListID);
        }

        [Fact]
        public async Task TestUpdateListWithIDThrowsApiException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(UpdateListUri, HttpStatusCode.NotFound);

            Func<Task<SimklResponse<SimklCustomList>>> act = () => client.CustomLists.UpdateListAsync(ListID, new SimklCustomListPost { Name = "Test" },
                TestContext.Current.CancellationToken);
            SimklApiNotFoundException exception = await act.ShouldThrowAsync<SimklApiNotFoundException>();

            exception.ReasonPhrase.ShouldBe($"List Not Found - no custom list with ID {ListID}");
        }

        [Fact]
        public async Task TestUpdateListWithIDThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(UpdateListUri);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.CustomLists.UpdateListAsync(0, new SimklCustomListPost { Name = "Test" }, cancellationToken));
            await Should.ThrowAsync<SimklRequestValidationException>(() => client.CustomLists.UpdateListAsync(ListID, null!, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.CustomLists.UpdateListAsync(ListID, new SimklCustomListPost { MediaType = SimklCustomListMediaType.TV }, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.CustomLists.UpdateListAsync(ListID, new SimklCustomListPost { Sort = [] }, cancellationToken));
        }
    }
}
