namespace SimklNET
{
    public sealed partial class SimklSyncModule
    {
        private readonly SimklContext _context;

        internal SimklSyncModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private const string Yes = "yes";
        private const string No = "no";
        private const string English = "en";
        private const string AnimeMovies = "movies";
        private const string AllRatings = "1,2,3,4,5,6,7,8,9,10";

        private static string? ToYesOrNull(bool? value) => value == true ? Yes : null;

        private static string? ToYesNo(bool? value) => value switch
        {
            true => Yes,
            false => No,
            _ => null
        };

        private static string? BuildRatingsFilter(SimklItemType? type, IEnumerable<int>? ratings)
        {
            List<int>? ratingValues = ratings?.Distinct().OrderBy(rating => rating).ToList();

            if (ratingValues is { Count: > 0 })
            {
                if (type is null or SimklItemType.Unspecified)
                    throw new ArgumentException("ratings can only be filtered with a type", nameof(ratings));

                if (ratingValues.Exists(rating => rating is < 1 or > 10))
                    throw new ArgumentOutOfRangeException(nameof(ratings), "ratings must be between 1 and 10");

                return string.Join(",", ratingValues);
            }

            // With a type, the rating segment is required: all ratings return every rated item of that type.
            return type is null or SimklItemType.Unspecified ? null : AllRatings;
        }

        private Task<SimklResponse<SimklSyncAllItems>> GetAllItemsImplAsync(SimklItemType? type, SimklWatchlistStatus? status, DateTime? dateFrom,
            bool? allowRewatch, bool? includeNextWatchInfo, bool? includeEpisodeWatchedAt, bool? includeEpisodeTVDBIDs, bool? includeEpisodeRuntime,
            SimklIncludeAllEpisodes? includeAllEpisodes, bool? includeMemos, bool? useEnglishTitles, bool? onlyAnimeMovies,
            SimklAllItemsExtendedInfo? extendedInfo, CancellationToken cancellationToken)
        {
            if (status is not (null or SimklWatchlistStatus.Unspecified) && type is null or SimklItemType.Unspecified)
                throw new ArgumentException("status can only be filtered with a type", nameof(status));

            var request = new SyncAllItemsGetRequest
            {
                Type = type,
                Status = status,
                DateFrom = dateFrom,
                ExtendedInfo = extendedInfo,
                AllowRewatch = ToYesNo(allowRewatch),
                NextWatchInfo = ToYesOrNull(includeNextWatchInfo),
                EpisodeWatchedAt = ToYesOrNull(includeEpisodeWatchedAt),
                EpisodeTVDBID = ToYesOrNull(includeEpisodeTVDBIDs),
                EpisodeRuntime = ToYesOrNull(includeEpisodeRuntime),
                IncludeAllEpisodes = includeAllEpisodes,
                Memos = ToYesOrNull(includeMemos),
                Language = useEnglishTitles == true ? English : null,
                AnimeType = onlyAnimeMovies == true ? AnimeMovies : null
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncAllItems>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklSyncAllItems>> GetRatingsImplAsync(SimklItemType? type, IEnumerable<int>? ratings, DateTime? dateFrom,
            CancellationToken cancellationToken)
        {
            var request = new SyncRatingsGetRequest
            {
                Type = type,
                Ratings = BuildRatingsFilter(type, ratings),
                DateFrom = dateFrom
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncAllItems>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklSyncAddedResponse>> AddToHistoryImplAsync(SimklSyncHistoryPost historyPost, bool? allowRewatch,
            bool? skipAutoWatching, CancellationToken cancellationToken)
        {
            var request = new SyncHistoryAddPostRequest
            {
                SimklSyncHistoryPost = historyPost,
                AllowRewatch = ToYesNo(allowRewatch),
                SkipAutoWatching = ToYesOrNull(skipAutoWatching)
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncAddedResponse>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklSyncAddedResponse>> AddRatingsImplAsync(SimklSyncRatingsPost ratingsPost, CancellationToken cancellationToken)
        {
            if (ratingsPost != null)
            {
                IEnumerable<SimklSyncRatingItem?> items = (ratingsPost.Movies ?? []).Concat(ratingsPost.Shows ?? []).Concat(ratingsPost.Anime ?? []);

                if (items.Any(item => item == null))
                    throw new SimklPostValidationException(nameof(SimklSyncRatingsPost), "every rated item must be set");

                if (items.Any(item => item!.Rating is not (>= 1 and <= 10)))
                    throw new SimklPostValidationException(nameof(SimklSyncRatingItem.Rating), "rating must be between 1 and 10");
            }

            var request = new SyncRatingsAddPostRequest { SimklSyncRatingsPost = ratingsPost! };
            return RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncAddedResponse>(_context, request, cancellationToken);
        }

        private Task<SimklListResponse<SimklSyncWatchedItem>> GetWatchedImplAsync(IEnumerable<SimklSyncWatchedLookupItem> items,
            SimklWatchedExtendedInfo? extendedInfo, CancellationToken cancellationToken)
        {
            ArgumentValidator.ThrowIfNull(items);
            List<SimklSyncWatchedLookupItem> lookupItems = [.. items];

            if (lookupItems.Count == 0)
                throw new ArgumentException("no items set", nameof(items));

            var request = new SyncWatchedPostRequest
            {
                SimklSyncWatchedLookupItems = lookupItems,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteListRequestAsync<SimklSyncWatchedItem>(_context, request, cancellationToken);
        }
    }
}
