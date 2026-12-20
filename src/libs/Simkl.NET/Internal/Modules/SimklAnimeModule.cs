using System.Globalization;

namespace SimklNET
{
    public sealed partial class SimklAnimeModule
    {
        private readonly SimklContext _context;

        internal SimklAnimeModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private const string AiringDateFormat = "dd-MM-yyyy";
        private const string AllFilter = "all";

        // Simkl answers with an empty array, if no anime has the ID.
        private Task<SimklResponse<SimklAnimeDetails>> GetAnimeImplAsync(uint animeID, CancellationToken cancellationToken)
            => RequestHandler.ExecuteOptionalItemRequestAsync<SimklAnimeDetails>(_context, new AnimeDetailsGetRequest { AnimeID = animeID },
                cancellationToken);

        private Task<SimklListResponse<SimklEpisode>> GetEpisodesImplAsync(uint animeID, CancellationToken cancellationToken)
            => RequestHandler.ExecuteListRequestAsync<SimklEpisode>(_context, new AnimeEpisodesGetRequest { AnimeID = animeID }, cancellationToken);

        private Task<SimklListResponse<SimklAiringItem>> GetAiringImplAsync(DateTime? date, SimklAiringSortOrder? sort,
            CancellationToken cancellationToken)
        {
            // The date is a calendar day, so it is not converted to UTC, which could change the day.
            var request = new AnimeAiringGetRequest
            {
                Date = date?.ToString(AiringDateFormat, CultureInfo.InvariantCulture),
                Sort = sort
            };

            return RequestHandler.ExecuteListRequestAsync<SimklAiringItem>(_context, request, cancellationToken);
        }

        private Task<SimklPagedResponse<SimklBrowseItem>> GetPremieresImplAsync(SimklPremieresFilter filter, SimklPremieresAnimeType? type,
            uint? page, uint? limit, CancellationToken cancellationToken)
        {
            AnimePremieresGetRequest CreateRequest(uint? requestPage, uint? requestLimit) => new()
            {
                Filter = filter,
                Type = type,
                Page = requestPage,
                Limit = requestLimit
            };

            return RequestHandler.ExecutePagedListRequestAsync<SimklBrowseItem>(_context, CreateRequest(page, limit), CreateRequest,
                cancellationToken);
        }

        // Simkl answers with null, if no anime of the list has the type.
        private Task<SimklListResponse<SimklBrowseItem>> GetBestImplAsync(SimklBestFilter filter, SimklBestAnimeType? type,
            CancellationToken cancellationToken)
            => RequestHandler.ExecuteItemsRequestAsync<SimklBrowseItem>(_context, new AnimeBestGetRequest { Filter = filter, Type = type },
                cancellationToken);

        private Task<SimklPagedResponse<SimklBrowseItem>> GetByGenreImplAsync(SimklAnimeGenresParameters? parameters, uint? page, uint? limit,
            CancellationToken cancellationToken)
        {
            parameters ??= new SimklAnimeGenresParameters();

            // Copied, so that a later change of the parameters doesn't affect the requests of the other pages.
            string genre = parameters.Genre ?? AllFilter;
            SimklGenresAnimeType type = parameters.Type;
            string network = parameters.Network ?? AllFilter;
            string year = parameters.Year ?? AllFilter;
            SimklGenresSortOrder sort = parameters.Sort;

            AnimeGenresGetRequest CreateRequest(uint? requestPage, uint? requestLimit) => new()
            {
                Genre = genre,
                Type = type,
                Network = network,
                Year = year,
                Sort = sort,
                Page = requestPage,
                Limit = requestLimit
            };

            return RequestHandler.ExecutePagedListRequestAsync<SimklBrowseItem>(_context, CreateRequest(page, limit), CreateRequest,
                cancellationToken);
        }
    }
}
