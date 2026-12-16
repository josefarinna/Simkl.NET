namespace SimklNET.RatingsModule
{
    public sealed class GetWatchlistRatingsTests
    {
        [Theory]
        [InlineData(SimklRatingsType.All, null, null, "ratings/all?user_watchlist=all")]
        [InlineData(SimklRatingsType.Anime, null, null, "ratings/anime?user_watchlist=all")]
        [InlineData(SimklRatingsType.All, new[] { SimklWatchlistStatus.Completed, SimklWatchlistStatus.PlanToWatch }, null,
            "ratings/all?user_watchlist=completed%2Cplantowatch")]
        [InlineData(SimklRatingsType.All, null, SimklRatingsFields.Simkl | SimklRatingsFields.External | SimklRatingsFields.Rank | SimklRatingsFields.ReleaseStatus
            | SimklRatingsFields.Year | SimklRatingsFields.Link, "ratings/all?user_watchlist=all&fields=simkl,ext,rank,release_status,year,link")]
        [InlineData(SimklRatingsType.TV, new[] { SimklWatchlistStatus.Watching, SimklWatchlistStatus.Hold, SimklWatchlistStatus.Dropped },
            SimklRatingsFields.Simkl | SimklRatingsFields.External, "ratings/tv?user_watchlist=watching%2Chold%2Cdropped&fields=simkl,ext")]
        public async Task TestGetWatchlistRatings(SimklRatingsType type, SimklWatchlistStatus[]? statuses, SimklRatingsFields? fields, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Ratings\\ratings_all.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklListResponse<SimklWatchlistRatings> response = await client.Ratings.GetWatchlistRatingsAsync(type, statuses, fields,
                TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Count.ShouldBe(4);
            response[0].ID.ShouldBe(1729U);
            response[0].Simkl.ShouldNotBeNull();
            response[2].MAL.ShouldNotBeNull();
            response[2].MAL!.Rank.ShouldBe(737U);
        }

        [Fact]
        public async Task TestGetWatchlistRatingsWithDuplicateStatuses()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Ratings\\ratings_tv.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("ratings/tv?user_watchlist=completed", responseContent);

            SimklListResponse<SimklWatchlistRatings> response = await client.Ratings.GetWatchlistRatingsAsync(SimklRatingsType.TV,
                [SimklWatchlistStatus.Completed, SimklWatchlistStatus.Completed], cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Count.ShouldBe(2);
        }

        [Fact]
        public async Task TestGetWatchlistRatingsWithoutMatch()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Ratings\\null.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient("ratings/movies?user_watchlist=watching", responseContent);

            SimklListResponse<SimklWatchlistRatings> response = await client.Ratings.GetWatchlistRatingsAsync(SimklRatingsType.Movies,
                [SimklWatchlistStatus.Watching], cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.ShouldBeEmpty();
            response.Count.ShouldBe(0);
        }

        [Fact]
        public async Task TestGetWatchlistRatingsThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient("ratings/all?user_watchlist=all");
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await Should.ThrowAsync<SimklRequestValidationException>(() => client.Ratings.GetWatchlistRatingsAsync(SimklRatingsType.Unspecified,
                cancellationToken: cancellationToken));

            foreach (SimklWatchlistStatus status in new[] { SimklWatchlistStatus.Unspecified, SimklWatchlistStatus.Removed, SimklWatchlistStatus.NotInteresting })
            {
                await Should.ThrowAsync<ArgumentException>(() => client.Ratings.GetWatchlistRatingsAsync(SimklRatingsType.All,
                    [SimklWatchlistStatus.Completed, status], cancellationToken: cancellationToken));
            }
        }
    }
}
