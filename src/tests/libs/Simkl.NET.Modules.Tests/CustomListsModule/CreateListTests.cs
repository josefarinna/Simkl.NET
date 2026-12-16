namespace SimklNET.CustomListsModule
{
    public sealed class CreateListTests
    {
        private const string CreateListUri = "lists";

        [Fact]
        public async Task TestCreateList()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("CustomLists\\customlist_created.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(CreateListUri);
            ModuleTestUtility.AddMockExpectationResponse(client, CreateListUri,
                """{"name":"Simkl.NET test","media_type":"movies","privacy":"private","tags":["test"]}""", responseContent);

            var listPost = new SimklCustomListPost
            {
                Name = "Simkl.NET test",
                MediaType = SimklCustomListMediaType.Movies,
                Privacy = SimklCustomListPrivacy.Private,
                Tags = ["test"]
            };

            SimklResponse<SimklCustomList> response = await client.CustomLists.CreateListAsync(listPost, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ID.ShouldBe(259709U);
            response.Content.MediaType.ShouldBe(SimklCustomListMediaType.Movies);
        }

        [Fact]
        public async Task TestCreateListThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(CreateListUri);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.CustomLists.CreateListAsync(null!, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.CustomLists.CreateListAsync(new SimklCustomListPost { MediaType = SimklCustomListMediaType.Movies }, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.CustomLists.CreateListAsync(new SimklCustomListPost { Name = "Test" }, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.CustomLists.CreateListAsync(new SimklCustomListPost { Name = "Test", MediaType = SimklCustomListMediaType.Manga }, cancellationToken));
            await Should.ThrowAsync<SimklPostValidationException>(()
                => client.CustomLists.CreateListAsync(new SimklCustomListPost { Name = new string('a', 256), MediaType = SimklCustomListMediaType.TV }, cancellationToken));
        }
    }
}
