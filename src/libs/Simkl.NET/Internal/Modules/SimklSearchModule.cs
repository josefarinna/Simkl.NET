namespace SimklNET
{
    public sealed partial class SimklSearchModule
    {
        private readonly SimklContext _context;

        internal SimklSearchModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private const string ExtendedInfoFull = "full";
        private const string GenreSeparator = ",";
        private const uint MaxRandomLimit = 50;
        private const uint MaxRating = 10;

        private Task<SimklPagedResponse<SimklSearchResult>> SearchByTextImplAsync(string query, SimklSearchType type, bool? extendedInfo,
            SimklSearchSortOrder? sort, uint? page, uint? limit, CancellationToken cancellationToken)
        {
            SearchTextGetRequest CreateRequest(uint? requestPage, uint? requestLimit) => new()
            {
                Type = type,
                Query = query,
                Extended = extendedInfo == true ? ExtendedInfoFull : null,
                Sort = sort,
                Page = requestPage,
                Limit = requestLimit
            };

            return RequestHandler.ExecutePagedListRequestAsync<SimklSearchResult>(_context, CreateRequest(page, limit), CreateRequest,
                cancellationToken);
        }

        private Task<SimklListResponse<SimklSearchIDResult>> SearchByIDImplAsync(SimklSearchIDParameters parameters,
            CancellationToken cancellationToken)
        {
            ArgumentValidator.ThrowIfNull(parameters);

            if (!parameters.HasItemIdentifier)
                throw new ArgumentException("at least one ID or the title must be set", nameof(parameters));

            var request = new SearchIDGetRequest
            {
                SimklID = parameters.SimklID,
                IMDBID = parameters.IMDBID,
                TMDBID = parameters.TMDBID,
                Type = parameters.Type,
                TVDBID = parameters.TVDBID,
                MALID = parameters.MALID,
                AniDBID = parameters.AniDBID,
                AniListID = parameters.AniListID,
                KitsuID = parameters.KitsuID,
                LiveChartID = parameters.LiveChartID,
                AniSearchID = parameters.AniSearchID,
                AnimePlanetID = parameters.AnimePlanetID,
                AnimeNewsNetworkID = parameters.AnimeNewsNetworkID,
                CrunchyrollID = parameters.CrunchyrollID,
                NetflixID = parameters.NetflixID,
                HuluID = parameters.HuluID,
                TraktSlug = parameters.TraktSlug,
                LetterboxdID = parameters.LetterboxdID,
                MyDramaListID = parameters.MyDramaListID,
                Title = parameters.Title,
                Year = parameters.Year
            };

            return RequestHandler.ExecuteListRequestAsync<SimklSearchIDResult>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklSearchFileResult>> SearchByFileImplAsync(SimklSearchFilePost filePost, CancellationToken cancellationToken)
            => RequestHandler.ExecuteOptionalItemRequestAsync<SimklSearchFileResult>(_context,
                new SearchFilePostRequest { SimklSearchFilePost = filePost }, cancellationToken);

        private Task<SimklListResponse<SimklRandomItem>> GetRandomImplAsync(SimklRandomParameters? parameters, uint limit,
            CancellationToken cancellationToken)
        {
            if (limit is 0 or > MaxRandomLimit)
                throw new ArgumentOutOfRangeException(nameof(limit), "limit must be between 1 and 50");

            if (parameters is { RatingFrom: > MaxRating } or { RatingTo: > MaxRating })
                throw new ArgumentOutOfRangeException(nameof(parameters), "ratings must be between 0 and 10");

            string[] genres = parameters?.Genres?.Where(genre => !string.IsNullOrWhiteSpace(genre)).ToArray() ?? [];

            var request = new SearchRandomGetRequest
            {
                Service = parameters?.Service,
                Type = parameters?.Type?.ToJson(),
                Genre = genres.Length > 0 ? string.Join(GenreSeparator, genres) : null,
                Country = parameters?.Country,
                YearFrom = parameters?.YearFrom,
                YearTo = parameters?.YearTo,
                RatingFrom = parameters?.RatingFrom,
                RatingTo = parameters?.RatingTo,
                RankLimit = parameters?.RankLimit,
                Limit = limit
            };

            // The limit makes Simkl answer with an array; without a match it answers {"error":"not_found"}, which has no items.
            return RequestHandler.ExecuteItemsRequestAsync<SimklRandomItem>(_context, request, cancellationToken);
        }
    }
}
