#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET.GetRequests.Sync
{
    public sealed class SyncAllItemsGetRequestTests
    {
        private const string URIPath = "sync/all-items";

        [Theory]
        [InlineData(null, null, URIPath)]
        [InlineData(SimklItemType.Movie, null, $"{URIPath}/movies")]
        [InlineData(SimklItemType.Show, null, $"{URIPath}/shows")]
        [InlineData(SimklItemType.Anime, null, $"{URIPath}/anime")]
        [InlineData(SimklItemType.Show, SimklWatchlistStatus.Watching, $"{URIPath}/shows/watching")]
        [InlineData(SimklItemType.Show, SimklWatchlistStatus.PlanToWatch, $"{URIPath}/shows/plantowatch")]
        [InlineData(SimklItemType.Show, SimklWatchlistStatus.Completed, $"{URIPath}/shows/completed")]
        [InlineData(SimklItemType.Show, SimklWatchlistStatus.Hold, $"{URIPath}/shows/hold")]
        [InlineData(SimklItemType.Show, SimklWatchlistStatus.Dropped, $"{URIPath}/shows/dropped")]
        public void TestSyncAllItemsGetRequestHasValidURIPathWithParameters(SimklItemType? type, SimklWatchlistStatus? status, string expectedURIPath)
        {
            var request = new SyncAllItemsGetRequest
            {
                Type = type,
                Status = status
            };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Theory]
        [InlineData(null, null, null, null, null, null, null, null, null, null, null, URIPath)]
        [InlineData("2026-05-14T07:12:20Z", null, null, null, null, null, null, null, null, null, null, $"{URIPath}?date_from=2026-05-14T07:12:20.000Z")]
        [InlineData(null, SimklAllItemsExtendedInfo.Full, null, null, null, null, null, null, null, null, null, $"{URIPath}?extended=full")]
        [InlineData(null, SimklAllItemsExtendedInfo.FullAnimeSeasons, null, null, null, null, null, null, null, null, null, $"{URIPath}?extended=full_anime_seasons")]
        [InlineData(null, SimklAllItemsExtendedInfo.SimklIDsOnly, null, null, null, null, null, null, null, null, null, $"{URIPath}?extended=simkl_ids_only")]
        [InlineData(null, SimklAllItemsExtendedInfo.IDsOnly, null, null, null, null, null, null, null, null, null, $"{URIPath}?extended=ids_only")]
        [InlineData(null, SimklAllItemsExtendedInfo.FullSeasonsTMDB, null, null, null, null, null, null, null, null, null, $"{URIPath}?extended=full_seasons_tmdb")]
        [InlineData(null, SimklAllItemsExtendedInfo.FullAnimeSeasons | SimklAllItemsExtendedInfo.FullSeasonsTMDB, null, null, null, null, null, null, null, null, null, $"{URIPath}?extended=full_anime_seasons,full_seasons_tmdb")]
        [InlineData(null, null, "yes", null, null, null, null, null, null, null, null, $"{URIPath}?allow_rewatch=yes")]
        [InlineData(null, null, null, "yes", null, null, null, null, null, null, null, $"{URIPath}?next_watch_info=yes")]
        [InlineData(null, null, null, null, "yes", null, null, null, null, null, null, $"{URIPath}?episode_watched_at=yes")]
        [InlineData(null, null, null, null, null, "yes", null, null, null, null, null, $"{URIPath}?episode_tvdb_id=yes")]
        [InlineData(null, null, null, null, null, null, "yes", null, null, null, null, $"{URIPath}?episode_runtime=yes")]
        [InlineData(null, null, null, null, null, null, null, SimklIncludeAllEpisodes.Original, null, null, null, $"{URIPath}?include_all_episodes=original")]
        [InlineData(null, null, null, null, null, null, null, null, "yes", null, null, $"{URIPath}?memos=yes")]
        [InlineData(null, null, null, null, null, null, null, null, null, "en", null, $"{URIPath}?language=en")]
        [InlineData(null, null, null, null, null, null, null, null, null, null, "movies", $"{URIPath}?anime_type=movies")]
        [InlineData("2026-05-14T07:12:20Z", SimklAllItemsExtendedInfo.Full, "yes", "yes", "yes", "yes", "yes", SimklIncludeAllEpisodes.Yes, "yes", "en", "movies",
                    $"{URIPath}?date_from=2026-05-14T07:12:20.000Z&extended=full&allow_rewatch=yes&next_watch_info=yes&episode_watched_at=yes&episode_tvdb_id=yes&episode_runtime=yes&include_all_episodes=yes&memos=yes&language=en&anime_type=movies")]
        public void TestSyncAllItemsGetRequestHasValidURIPathWithQueries(string? dateFrom, SimklAllItemsExtendedInfo? extendedInfo, string? allowRewatch,
            string? nextWatchInfo, string? episodeWatchedAt, string? episodeTVDBID, string? episodeRuntime, SimklIncludeAllEpisodes? includeAllEpisodes,
            string? memos, string? language, string? animeType, string expectedURIPath)
        {
            var request = new SyncAllItemsGetRequest
            {
                DateFrom = dateFrom != null ? TestUtility.ParseUTCDateTime(dateFrom) : null,
                ExtendedInfo = extendedInfo,
                AllowRewatch = allowRewatch,
                NextWatchInfo = nextWatchInfo,
                EpisodeWatchedAt = episodeWatchedAt,
                EpisodeTVDBID = episodeTVDBID,
                EpisodeRuntime = episodeRuntime,
                IncludeAllEpisodes = includeAllEpisodes,
                Memos = memos,
                Language = language,
                AnimeType = animeType
            };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestSyncAllItemsGetRequestHasValidOAuthRequirement()
        {
            var request = new SyncAllItemsGetRequest();
            request.OAuthRequirement.ShouldBe(SimklOAuthRequirement.Required);
        }

        [Fact]
        public void TestSyncAllItemsGetRequestIsGetRequest()
        {
            var request = new SyncAllItemsGetRequest();
            request.Method.ShouldBe(HttpMethod.Get);
        }
    }
}
