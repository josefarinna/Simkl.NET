namespace SimklNET.SearchModule
{
    public sealed class SearchByTextTests
    {
        private const string Query = "naruto";

        [Theory]
        [InlineData(SimklSearchType.All, null, null, null, null, "search/all?q=naruto")]
        [InlineData(SimklSearchType.Anime, null, null, null, null, "search/anime?q=naruto")]
        [InlineData(SimklSearchType.All, true, null, null, null, "search/all?q=naruto&extended=full")]
        [InlineData(SimklSearchType.All, null, SimklSearchSortOrder.Rank, null, null, "search/all?q=naruto&sort=rank")]
        [InlineData(SimklSearchType.All, null, null, 2U, null, "search/all?q=naruto&page=2")]
        [InlineData(SimklSearchType.All, null, null, null, 3U, "search/all?q=naruto&limit=3")]
        [InlineData(SimklSearchType.Anime, true, SimklSearchSortOrder.Rank, 2U, 3U, "search/anime?q=naruto&extended=full&sort=rank&page=2&limit=3")]
        public async Task TestSearchByText(SimklSearchType type, bool? extendedInfo, SimklSearchSortOrder? sort, uint? page, uint? limit, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\search_text.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent, page ?? 1, 14, limit ?? 10, 41);

            SimklPagedResponse<SimklSearchResult> response = await client.Search.SearchByTextAsync(Query, type, extendedInfo, sort, page, limit,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(3);
            response.Page.ShouldBe(page ?? 1);
            response.PageCount.ShouldBe(14U);
            response.ItemCount.ShouldBe(41U);

            response[0].Title.ShouldBe("Inception");
            response[1].EndpointType.ShouldBe("tv");
            response[2].AnimeType.ShouldBe(SimklAnimeType.TV);
            response[2].IDs.ShouldNotBeNull();
            response[2].IDs!.SimklID.ShouldBe(40053U);
        }

        [Fact]
        public async Task TestSearchByTextGetNextPage()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\search_text.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("search/movie?q=naruto&limit=3", responseContent, 1, 2, 3, 6);

            SimklPagedResponse<SimklSearchResult> response = await client.Search.SearchByTextAsync(Query, SimklSearchType.Movie, limit: 3,
                cancellationToken: TestContext.Current.CancellationToken);

            response.HasNextPage.ShouldBeTrue();
            response.HasPreviousPage.ShouldBeFalse();

            ModuleTestUtility.SetOAuthClient(client, "search/movie?q=naruto&page=2&limit=3", responseContent, 2, 2, 3, 6);

            SimklPagedResponse<SimklSearchResult> nextResponse = await response.GetNextPageAsync(TestContext.Current.CancellationToken);

            nextResponse.IsSuccess.ShouldBeTrue();
            nextResponse.Page.ShouldBe(2U);
            nextResponse.HasNextPage.ShouldBeFalse();
            nextResponse.Count.ShouldBe(3);
        }

        [Fact]
        public async Task TestSearchByTextWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Search\\empty_array.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("search/all?q=naruto", responseContent, 1, 0, 10, 0);

            SimklPagedResponse<SimklSearchResult> response = await client.Search.SearchByTextAsync(Query,
                cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Count.ShouldBe(0);
            response.HasNextPage.ShouldBeFalse();
        }

        [Fact]
        public async Task TestSearchByTextThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("search/all?q=naruto");
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Search.SearchByTextAsync(null!, cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Search.SearchByTextAsync(" ", cancellationToken: cancellationToken));
            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Search.SearchByTextAsync(Query, SimklSearchType.Unspecified, cancellationToken: cancellationToken));
        }
    }
}
