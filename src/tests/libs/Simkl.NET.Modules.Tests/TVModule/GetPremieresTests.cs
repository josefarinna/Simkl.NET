namespace SimklNET.TVModule
{
    public sealed class GetPremieresTests
    {
        [Theory]
        [InlineData(SimklPremieresFilter.New, null, null, null, "tv/premieres/new")]
        [InlineData(SimklPremieresFilter.Soon, null, null, null, "tv/premieres/soon")]
        [InlineData(SimklPremieresFilter.New, SimklPremieresTVType.Series, null, null, "tv/premieres/new?type=series")]
        [InlineData(SimklPremieresFilter.New, null, 2U, null, "tv/premieres/new?page=2")]
        [InlineData(SimklPremieresFilter.New, null, null, 10U, "tv/premieres/new?limit=10")]
        [InlineData(SimklPremieresFilter.Soon, SimklPremieresTVType.Documentary, 2U, 10U, "tv/premieres/soon?type=documentaries&page=2&limit=10")]
        public async Task TestGetPremieres(SimklPremieresFilter filter, SimklPremieresTVType? type, uint? page, uint? limit, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\premieres_new.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent, page ?? 1, 3, limit ?? 60, 150);

            SimklPagedResponse<SimklBrowseItem> response = await client.TV.GetPremieresAsync(filter, type, page, limit,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(1);
            response.Page.ShouldBe(page ?? 1);
            response.PageCount.ShouldBe(3U);
            response.ItemCount.ShouldBe(150U);
            response[0].Title.ShouldBe("Off Campus");
            response[0].Rank.ShouldBe(1196U);
        }

        [Fact]
        public async Task TestGetPremieresGetNextPage()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\premieres_soon.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("tv/premieres/soon?type=series&limit=1", responseContent, 1, 2, 1, 2);

            SimklPagedResponse<SimklBrowseItem> response = await client.TV.GetPremieresAsync(SimklPremieresFilter.Soon,
                SimklPremieresTVType.Series, limit: 1, cancellationToken: TestContext.Current.CancellationToken);

            response.HasNextPage.ShouldBeTrue();

            ModuleTestUtility.SetOAuthClient(client, "tv/premieres/soon?type=series&page=2&limit=1", responseContent, 2, 2, 1, 2);

            SimklPagedResponse<SimklBrowseItem> nextResponse = await response.GetNextPageAsync(TestContext.Current.CancellationToken);

            nextResponse.IsSuccess.ShouldBeTrue();
            nextResponse.Page.ShouldBe(2U);
            nextResponse.HasNextPage.ShouldBeFalse();
            nextResponse[0].Title.ShouldBe("Maximum Pleasure Guaranteed");
        }

        [Theory]
        [InlineData(19U, true)]
        [InlineData(20U, false)]
        public async Task TestGetPremieresHasNoPageAfterTheLastRetrievablePage(uint page, bool hasNextPage)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("TV\\premieres_new.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient($"tv/premieres/new?page={page}", responseContent, page, 278, 60, 16641);

            SimklPagedResponse<SimklBrowseItem> response = await client.TV.GetPremieresAsync(page: page,
                cancellationToken: TestContext.Current.CancellationToken);

            response.PageCount.ShouldBe(278U);
            response.HasNextPage.ShouldBe(hasNextPage);
        }

        [Fact]
        public async Task TestGetPremieresThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("tv/premieres/new");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.TV.GetPremieresAsync(SimklPremieresFilter.Unspecified, cancellationToken: TestContext.Current.CancellationToken));
        }
    }
}
