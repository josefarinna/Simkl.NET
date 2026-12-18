namespace SimklNET.SyncModule
{
    public sealed class GetAllItemsTests
    {
        private const string GetAllItemsUri = "sync/all-items";
        private const string DateFrom = "2026-05-14T07:12:20Z";
        private const string DateFromQuery = "2026-05-14T07:12:20.000Z";

        [Theory]
        [InlineData(null, null, null, null, null, null, null, null, null, null, null, null, null, GetAllItemsUri)]
        [InlineData(SimklItemType.Show, null, null, null, null, null, null, null, null, null, null, null, null, $"{GetAllItemsUri}/shows")]
        [InlineData(SimklItemType.Movie, SimklWatchlistStatus.Completed, null, null, null, null, null, null, null, null, null, null, null, $"{GetAllItemsUri}/movies/completed")]
        [InlineData(null, null, DateFrom, null, null, null, null, null, null, null, null, null, null, $"{GetAllItemsUri}?date_from={DateFromQuery}")]
        [InlineData(null, null, null, true, null, null, null, null, null, null, null, null, null, $"{GetAllItemsUri}?allow_rewatch=yes")]
        [InlineData(null, null, null, false, null, null, null, null, null, null, null, null, null, $"{GetAllItemsUri}?allow_rewatch=no")]
        [InlineData(null, null, null, null, true, null, null, null, null, null, null, null, null, $"{GetAllItemsUri}?next_watch_info=yes")]
        [InlineData(null, null, null, null, null, true, null, null, null, null, null, null, null, $"{GetAllItemsUri}?episode_watched_at=yes")]
        [InlineData(null, null, null, null, null, null, true, null, null, null, null, null, null, $"{GetAllItemsUri}?episode_tvdb_id=yes")]
        [InlineData(null, null, null, null, null, null, null, true, null, null, null, null, null, $"{GetAllItemsUri}?episode_runtime=yes")]
        [InlineData(null, null, null, null, null, null, null, null, SimklIncludeAllEpisodes.Original, null, null, null, null, $"{GetAllItemsUri}?include_all_episodes=original")]
        [InlineData(null, null, null, null, null, null, null, null, null, true, null, null, null, $"{GetAllItemsUri}?memos=yes")]
        [InlineData(null, null, null, null, null, null, null, null, null, null, true, null, null, $"{GetAllItemsUri}?language=en")]
        [InlineData(null, null, null, null, null, null, null, null, null, null, null, true, null, $"{GetAllItemsUri}?anime_type=movies")]
        [InlineData(null, null, null, null, null, null, null, null, null, null, null, null, SimklAllItemsExtendedInfo.Full, $"{GetAllItemsUri}?extended=full")]
        [InlineData(SimklItemType.Anime, SimklWatchlistStatus.Watching, DateFrom, true, true, true, true, true,
                    SimklIncludeAllEpisodes.Yes, true, true, true, SimklAllItemsExtendedInfo.FullAnimeSeasons | SimklAllItemsExtendedInfo.FullSeasonsTMDB,
                    $"{GetAllItemsUri}/anime/watching?date_from={DateFromQuery}&extended=full_anime_seasons,full_seasons_tmdb&allow_rewatch=yes&next_watch_info=yes&episode_watched_at=yes" +
                    "&episode_tvdb_id=yes&episode_runtime=yes&include_all_episodes=yes&memos=yes&language=en&anime_type=movies")]
        public async Task TestGetAllItems(SimklItemType? type, SimklWatchlistStatus? status, string? dateFrom,
            bool? allowRewatch, bool? includeNextWatchInfo, bool? includeEpisodeWatchedAt, bool? includeEpisodeTVDBIDs, bool? includeEpisodeRuntime,
            SimklIncludeAllEpisodes? includeAllEpisodes, bool? includeMemos, bool? useEnglishTitles, bool? onlyAnimeMovies,
            SimklAllItemsExtendedInfo? extendedInfo, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Sync\\allitems.json");

            SimklClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent);

            SimklResponse<SimklSyncAllItems> response = await client.Sync.GetAllItemsAsync(type, status,
                dateFrom != null ? TestUtility.ParseUTCDateTime(dateFrom) : null, allowRewatch, includeNextWatchInfo,
                includeEpisodeWatchedAt, includeEpisodeTVDBIDs, includeEpisodeRuntime, includeAllEpisodes, includeMemos, useEnglishTitles,
                onlyAnimeMovies, extendedInfo, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            SimklSyncAllItems allItems = response.Content;

            allItems.Shows.ShouldNotBeNull();
            allItems.Shows.Count.ShouldBe(1);
            allItems.Shows[0].Show!.Title.ShouldBe("Futurama");
            allItems.Anime.ShouldNotBeNull();
            allItems.Anime.Count.ShouldBe(1);
            allItems.Anime[0].Show!.Title.ShouldBe("Cowboy Bebop");
            allItems.Movies.ShouldNotBeNull();
            allItems.Movies.Count.ShouldBe(1);
            allItems.Movies[0].Movie!.Title.ShouldBe("The Godfather");
        }

        [Fact]
        public async Task TestGetAllItemsThrowsArgumentException()
        {
            SimklClient client = ModuleTestUtility.GetOAuthClient(GetAllItemsUri);

            Func<Task<SimklResponse<SimklSyncAllItems>>> act = () => client.Sync.GetAllItemsAsync(status: SimklWatchlistStatus.Watching,
                cancellationToken: TestContext.Current.CancellationToken);

            await act.ShouldThrowAsync<ArgumentException>();
        }
    }
}
