namespace SimklNET.AnimeModule
{
    public sealed class GetPremieresTests
    {
        [Theory]
        [InlineData(SimklPremieresFilter.New, null, null, null, "anime/premieres/new")]
        [InlineData(SimklPremieresFilter.Soon, null, null, null, "anime/premieres/soon")]
        [InlineData(SimklPremieresFilter.New, SimklPremieresAnimeType.TV, null, null, "anime/premieres/new?type=series")]
        [InlineData(SimklPremieresFilter.New, null, 2U, null, "anime/premieres/new?page=2")]
        [InlineData(SimklPremieresFilter.New, null, null, 10U, "anime/premieres/new?limit=10")]
        [InlineData(SimklPremieresFilter.Soon, SimklPremieresAnimeType.Movies, 2U, 10U, "anime/premieres/soon?type=movies&page=2&limit=10")]
        public async Task TestGetPremieres(SimklPremieresFilter filter, SimklPremieresAnimeType? type, uint? page, uint? limit, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\premieres_new.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent, page ?? 1, 3, limit ?? 60, 150);

            SimklPagedResponse<SimklBrowseItem> response = await client.Anime.GetPremieresAsync(filter, type, page, limit,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(2);
            response.Page.ShouldBe(page ?? 1);
            response.PageCount.ShouldBe(3U);
            response.ItemCount.ShouldBe(150U);
            response[0].Title.ShouldBe("Gekijouban Kusuriya no Hitorigoto: Bouhi no Hihou");
            response[0].Rank.ShouldBe(3649U);
        }

        [Fact]
        public async Task TestGetPremieresGetNextPage()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\premieres_soon.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("anime/premieres/soon?type=series&limit=1", responseContent, 1, 2, 1, 2);

            SimklPagedResponse<SimklBrowseItem> response = await client.Anime.GetPremieresAsync(SimklPremieresFilter.Soon,
                SimklPremieresAnimeType.TV, limit: 1, cancellationToken: TestContext.Current.CancellationToken);

            response.HasNextPage.ShouldBeTrue();

            ModuleTestUtility.SetOAuthClient(client, "anime/premieres/soon?type=series&page=2&limit=1", responseContent, 2, 2, 1, 2);

            SimklPagedResponse<SimklBrowseItem> nextResponse = await response.GetNextPageAsync(TestContext.Current.CancellationToken);

            nextResponse.IsSuccess.ShouldBeTrue();
            nextResponse.Page.ShouldBe(2U);
            nextResponse.HasNextPage.ShouldBeFalse();
            nextResponse[0].Title.ShouldBe("Spirit Circle");
        }

        [Theory]
        [InlineData(19U, true)]
        [InlineData(20U, false)]
        public async Task TestGetPremieresHasNoPageAfterTheLastRetrievablePage(uint page, bool hasNextPage)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Anime\\premieres_new.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient($"anime/premieres/new?page={page}", responseContent, page, 246, 60, 14703);

            SimklPagedResponse<SimklBrowseItem> response = await client.Anime.GetPremieresAsync(page: page,
                cancellationToken: TestContext.Current.CancellationToken);

            response.PageCount.ShouldBe(246U);
            response.HasNextPage.ShouldBe(hasNextPage);
        }

        [Fact]
        public async Task TestGetPremieresThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("anime/premieres/new");

            await Should.ThrowAsync<SimklRequestValidationException>(()
                => client.Anime.GetPremieresAsync(SimklPremieresFilter.Unspecified, cancellationToken: TestContext.Current.CancellationToken));
        }
    }
}
