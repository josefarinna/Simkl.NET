#if NET6_0_OR_GREATER
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

#if NET8_0_OR_GREATER
using System.Collections.Frozen;
using ContextDictionary = System.Collections.Frozen.FrozenDictionary<string, System.Text.Json.Serialization.JsonSerializerContext>;
using TypeSet = System.Collections.Frozen.FrozenSet<System.Type>;
#else
using ContextDictionary = System.Collections.Generic.Dictionary<string, System.Text.Json.Serialization.JsonSerializerContext>;
using TypeSet = System.Collections.Generic.HashSet<System.Type>;
#endif

namespace SimklNET
{
    internal static class JsonSerializerContextFactory
    {
        internal static JsonSerializerContext GetContext<TJsonObjectType>()
        {
            Type jsonObjectType = typeof(TJsonObjectType);

            foreach ((TypeSet jsonTypes, string contextCacheKey) in s_contextLookup)
            {
                if (jsonTypes.Contains(jsonObjectType))
                {
                    Debug.Assert(s_jsonSerializerContexts.ContainsKey(contextCacheKey));
                    return s_jsonSerializerContexts[contextCacheKey];
                }
            }

            throw new NotSupportedException($"Json type {jsonObjectType.FullName} has no registered json serializer context.");
        }

        private const string AnimeContextCacheKey = "anime";
        private const string AuthenticationContextCacheKey = "authentication";
        private const string CalendarContextCacheKey = "calendar";
        private const string ChangesContextCacheKey = "changes";
        private const string CustomListContextCacheKey = "customlist";
        private const string GeneralContextCacheKey = "general";
        private const string MoviesContextCacheKey = "movies";
        private const string RatingsContextCacheKey = "ratings";
        private const string UserContextCacheKey = "user";
        private const string PlaybackContextCacheKey = "playback";
        private const string RedirectContextCacheKey = "redirect";
        private const string ScrobbleContextCacheKey = "scrobble";
        private const string SearchContextCacheKey = "search";
        private const string SyncContextCacheKey = "sync";
        private const string TrendingContextCacheKey = "trending";
        private const string TVContextCacheKey = "tv";

        // NOTE: JsonSerializerOptions needs to be copied, because the constructor
        //       of JsonSerializerContext makes JsonSerializerOptions readonly,
        //       which results in InvalidOperationException on multiple calls.
        //       Therefore each JsonSerializerContext gets it's own copied JsonSerializerOptions instance.
        private static readonly ContextDictionary s_jsonSerializerContexts = CreateContexts(
            new(AnimeContextCacheKey, new AnimeJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(AuthenticationContextCacheKey, new AuthenticationJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(CalendarContextCacheKey, new CalendarJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(ChangesContextCacheKey, new ChangesJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(CustomListContextCacheKey, new CustomListJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(RatingsContextCacheKey, new RatingsJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(UserContextCacheKey, new UserJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(GeneralContextCacheKey, new GeneralJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(MoviesContextCacheKey, new MoviesJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(PlaybackContextCacheKey, new PlaybackJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(RedirectContextCacheKey, new RedirectJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(ScrobbleContextCacheKey, new ScrobbleJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(SearchContextCacheKey, new SearchJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(SyncContextCacheKey, new SyncJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(TrendingContextCacheKey, new TrendingJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))),
            new(TVContextCacheKey, new TVJsonSerializerContext(new JsonSerializerOptions(Constants.Json.JsonOptions))));

        private static readonly TypeSet s_animeJsonTypes = CreateTypeSet(
            typeof(SimklAnimeDetails),
            typeof(SimklAnimeRelation));

        private static readonly TypeSet s_authenticationJsonTypes = CreateTypeSet(
            typeof(SimklAuthorization),
            typeof(SimklAuthorizationPollPost),
            typeof(SimklAuthorizationPost),
            typeof(SimklAuthorizationRefreshPost),
            typeof(SimklAuthorizationRevokePost),
            typeof(SimklDevice),
            typeof(SimklDevicePost));

        private static readonly TypeSet s_calendarJsonTypes = CreateTypeSet(
            typeof(SimklCalendar),
            typeof(SimklCalendarEntry),
            typeof(SimklCalendarEpisode));

        private static readonly TypeSet s_changesJsonTypes = CreateTypeSet(
            typeof(SimklChanges));

        private static readonly TypeSet s_customListJsonTypes = CreateTypeSet(
            typeof(SimklCustomList),
            typeof(SimklCustomListCollaborator),
            typeof(SimklCustomListCollaboratorPost),
            typeof(SimklCustomListCollectionInfo),
            typeof(SimklCustomListCollectionEntry),
            typeof(SimklCustomListCounts),
            typeof(SimklCustomListDescription),
            typeof(SimklCustomListItem),
            typeof(SimklCustomListItemNote),
            typeof(SimklCustomListItemPost),
            typeof(SimklCustomListItemsPost),
            typeof(SimklCustomListItemsResponse),
            typeof(SimklCustomListPagination),
            typeof(SimklCustomListPost),
            typeof(SimklCustomLists),
            typeof(SimklCustomListSeasonPost),
            typeof(SimklCustomListSummary),
            typeof(SimklCustomListTopItem),
            typeof(SimklCustomListUser),
            typeof(SimklCustomListWrongTypeItem),
            typeof(SimklFavoriteLists));

        private static readonly TypeSet s_ratingsJsonTypes = CreateTypeSet(
            typeof(SimklWatchlistRatings),
            typeof(SimklWatchlistRating));

        private static readonly TypeSet s_userJsonTypes = CreateTypeSet(
            typeof(SimklUserAccount),
            typeof(SimklUserDashboardSettings),
            typeof(SimklUserDefaultWatchedDates),
            typeof(SimklUserMovieListStats),
            typeof(SimklUserMovieStats),
            typeof(SimklUserMyListSettings),
            typeof(SimklUserPreferences),
            typeof(SimklUserProfile),
            typeof(SimklUserRecentlyWatched),
            typeof(SimklUserSettings),
            typeof(SimklUserShowListStats),
            typeof(SimklUserShowStats),
            typeof(SimklUserSpoilerSettings),
            typeof(SimklUserStats),
            typeof(SimklUserWeekStats));

        private static readonly TypeSet s_generalJsonTypes = CreateTypeSet(
            typeof(SimklAlternativeTitle),
            typeof(SimklCatalogItem),
            typeof(SimklErrorResponse),
            typeof(SimklExternalIDs),
            typeof(SimklExternalTitlePart),
            typeof(SimklIDs),
            typeof(SimklMovie),
            typeof(SimklNumberRange),
            typeof(SimklRating),
            typeof(SimklRatings),
            typeof(SimklShow),
            typeof(SimklMemo),
            typeof(SimklStudio));

        private static readonly TypeSet s_moviesJsonTypes = CreateTypeSet(
            typeof(SimklMovieDetails),
            typeof(SimklMovieRelease),
            typeof(SimklMovieReleases));

        private static readonly TypeSet s_playbackJsonTypes = CreateTypeSet(
            typeof(SimklPlaybackEpisode),
            typeof(SimklPlaybackSession));

        private static readonly TypeSet s_redirectJsonTypes = CreateTypeSet(
            typeof(SimklRedirect));

        private static readonly TypeSet s_scrobbleJsonTypes = CreateTypeSet(
            typeof(SimklScrobble),
            typeof(SimklScrobbleEpisode),
            typeof(SimklScrobblePost));

        private static readonly TypeSet s_searchJsonTypes = CreateTypeSet(
            typeof(SimklRandomItem),
            typeof(SimklSearchFileEpisode),
            typeof(SimklSearchFilePost),
            typeof(SimklSearchFileResult),
            typeof(SimklSearchIDResult),
            typeof(SimklSearchMALEntry),
            typeof(SimklSearchResult));

        private static readonly TypeSet s_trendingJsonTypes = CreateTypeSet(
            typeof(SimklTrending),
            typeof(SimklTrendingGenre));

        private static readonly TypeSet s_tvJsonTypes = CreateTypeSet(
            typeof(SimklAiringEpisode),
            typeof(SimklAiringItem),
            typeof(SimklAiringSchedule),
            typeof(SimklBrowseItem),
            typeof(SimklEpisode),
            typeof(SimklFranchise),
            typeof(SimklListStats),
            typeof(SimklRelatedItem),
            typeof(SimklShowDetails),
            typeof(SimklTrailer));

        private static readonly TypeSet s_syncJsonTypes = CreateTypeSet(
            typeof(SimklSyncActivities),
            typeof(SimklSyncAddedListItems),
            typeof(SimklSyncAddedResponse),
            typeof(SimklSyncAddToListPost),
            typeof(SimklSyncAddToListResponse),
            typeof(SimklSyncAllItems),
            typeof(SimklSyncCounts),
            typeof(SimklSyncCustomListActivities),
            typeof(SimklSyncCustomListsActivities),
            typeof(SimklSyncDeletedResponse),
            typeof(SimklSyncEditDatesError),
            typeof(SimklSyncEditDatesErrorDetails),
            typeof(SimklSyncEditDatesResponse),
            typeof(SimklSyncEditMemosError),
            typeof(SimklSyncEditMemosErrorDetails),
            typeof(SimklSyncEditMemosResponse),
            typeof(SimklSyncEpisode),
            typeof(SimklSyncEpisodeIDs),
            typeof(SimklSyncEpisodeNumber),
            typeof(SimklSyncHistoryEpisode),
            typeof(SimklSyncHistoryItem),
            typeof(SimklSyncHistoryPost),
            typeof(SimklSyncLibraryEpisode),
            typeof(SimklSyncLibraryItem),
            typeof(SimklSyncLibrarySeason),
            typeof(SimklSyncListItem),
            typeof(SimklSyncMediaActivities),
            typeof(SimklSyncMemoItem),
            typeof(SimklSyncMemosPost),
            typeof(SimklSyncNextToWatchInfo),
            typeof(SimklSyncNotFound),
            typeof(SimklSyncRatingItem),
            typeof(SimklSyncRatingsPost),
            typeof(SimklSyncSeason),
            typeof(SimklSyncSettingsActivities),
            typeof(SimklSyncStatusItem),
            typeof(SimklSyncStatusResult),
            typeof(SimklSyncTVDBEpisodeNumber),
            typeof(SimklSyncWatchedEpisode),
            typeof(SimklSyncWatchedItem),
            typeof(SimklSyncWatchedLookupItem),
            typeof(SimklSyncWatchedSeason),
            // The payload of the watched lookup is declared as a list.
            typeof(IList<SimklSyncWatchedLookupItem>));

        // Order matters: a type registered in multiple sets resolves to the first matching context.
        private static readonly (TypeSet JsonTypes, string ContextCacheKey)[] s_contextLookup =
        [
            (s_authenticationJsonTypes, AuthenticationContextCacheKey),
            (s_generalJsonTypes, GeneralContextCacheKey),
            (s_syncJsonTypes, SyncContextCacheKey),
            (s_trendingJsonTypes, TrendingContextCacheKey),
            (s_calendarJsonTypes, CalendarContextCacheKey),
            (s_redirectJsonTypes, RedirectContextCacheKey),
            (s_scrobbleJsonTypes, ScrobbleContextCacheKey),
            (s_playbackJsonTypes, PlaybackContextCacheKey),
            (s_searchJsonTypes, SearchContextCacheKey),
            (s_customListJsonTypes, CustomListContextCacheKey),
            (s_ratingsJsonTypes, RatingsContextCacheKey),
            (s_userJsonTypes, UserContextCacheKey),
            (s_changesJsonTypes, ChangesContextCacheKey),
            (s_tvJsonTypes, TVContextCacheKey),
            (s_animeJsonTypes, AnimeContextCacheKey),
            (s_moviesJsonTypes, MoviesContextCacheKey)
        ];

#if NET8_0_OR_GREATER
        private static ContextDictionary CreateContexts(params KeyValuePair<string, JsonSerializerContext>[] contexts)
            => contexts.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

        private static TypeSet CreateTypeSet(params Type[] types) => types.ToFrozenSet();
#else
        private static ContextDictionary CreateContexts(params KeyValuePair<string, JsonSerializerContext>[] contexts)
            => contexts.ToDictionary(context => context.Key, context => context.Value, StringComparer.OrdinalIgnoreCase);

        private static TypeSet CreateTypeSet(params Type[] types) => new HashSet<Type>(types);
#endif
    }
}
#endif
