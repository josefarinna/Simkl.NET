namespace SimklNET.CustomListsModule
{
    public sealed class FavoritesTests
    {
        private const string FavoritesRequestContent = """{"movies":[{"ids":{"simkl":472214}}]}""";

        private static SimklCustomListItemsPost ItemsPost => new() { Movies = [new SimklCustomListItemPost { IDs = new SimklIDs { Simkl = 472214 } }] };

        [Theory]
        [InlineData(null, "lists/favorites")]
        [InlineData(true, "lists/favorites?allow_reorder=yes")]
        public async Task TestAddFavorites(bool? allowReorder, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("CustomLists\\favorites_added.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri);
            ModuleTestUtility.AddMockExpectationResponse(client, requestUri, FavoritesRequestContent, responseContent);

            SimklResponse<SimklCustomListItemsResponse> response = await client.CustomLists.AddFavoritesAsync(ItemsPost, allowReorder,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Added.ShouldBe(1U);
            response.Content.Lists.ShouldNotBeNull();
            response.Content.Lists.Movies.ShouldNotBeNull();
            response.Content.Lists.Movies.ID.ShouldBe(259717U);
        }

        [Fact]
        public async Task TestAddFavoritesThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/favorites");
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.CustomLists.AddFavoritesAsync(null!, cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.CustomLists.AddFavoritesAsync(new SimklCustomListItemsPost(), cancellationToken: cancellationToken));
        }

        [Fact]
        public async Task TestRemoveFavorites()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("CustomLists\\favorites_removed.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/favorites/remove");
            ModuleTestUtility.AddMockExpectationResponse(client, "lists/favorites/remove", FavoritesRequestContent, responseContent);

            SimklResponse<SimklCustomListItemsResponse> response = await client.CustomLists.RemoveFavoritesAsync(ItemsPost,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Deleted.ShouldBe(1U);
            response.Content.Lists.ShouldNotBeNull();
            response.Content.Lists.Movies!.Counts!.Items.ShouldBe(0U);
        }

        [Fact]
        public async Task TestRemoveFavoritesThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("lists/favorites/remove");
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.CustomLists.RemoveFavoritesAsync(null!, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(() => client.CustomLists.RemoveFavoritesAsync(new SimklCustomListItemsPost(), cancellationToken));
        }
    }
}
