using System.Globalization;

namespace SimklNET
{
    public sealed partial class SimklTVModule
    {
        private readonly SimklContext _context;

        internal SimklTVModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private const string AiringDateFormat = "dd-MM-yyyy";
        private const string AllFilter = "all";

        // Simkl answers with an empty array, if no TV show has the ID.
        private Task<SimklResponse<SimklShowDetails>> GetShowImplAsync(uint showID, CancellationToken cancellationToken)
            => RequestHandler.ExecuteOptionalItemRequestAsync<SimklShowDetails>(_context, new TVShowGetRequest { ShowID = showID },
                cancellationToken);

        private Task<SimklListResponse<SimklEpisode>> GetEpisodesImplAsync(uint showID, CancellationToken cancellationToken)
            => RequestHandler.ExecuteListRequestAsync<SimklEpisode>(_context, new TVEpisodesGetRequest { ShowID = showID }, cancellationToken);

        private Task<SimklListResponse<SimklAiringItem>> GetAiringImplAsync(DateTime? date, SimklAiringSortOrder? sort,
            CancellationToken cancellationToken)
        {
            // The date is a calendar day, so it is not converted to UTC, which could change the day.
            var request = new TVAiringGetRequest
            {
                Date = date?.ToString(AiringDateFormat, CultureInfo.InvariantCulture),
                Sort = sort
            };

            return RequestHandler.ExecuteListRequestAsync<SimklAiringItem>(_context, request, cancellationToken);
        }

        private Task<SimklPagedResponse<SimklBrowseItem>> GetPremieresImplAsync(SimklPremieresFilter filter, SimklPremieresTVType? type,
            uint? page, uint? limit, CancellationToken cancellationToken)
        {
            TVPremieresGetRequest CreateRequest(uint? requestPage, uint? requestLimit) => new()
            {
                Filter = filter,
                Type = type,
                Page = requestPage,
                Limit = requestLimit
            };

            return RequestHandler.ExecutePagedListRequestAsync<SimklBrowseItem>(_context, CreateRequest(page, limit), CreateRequest,
                cancellationToken);
        }

        // Simkl answers with null, if no TV show of the list has the type.
        private Task<SimklListResponse<SimklBrowseItem>> GetBestImplAsync(SimklBestFilter filter, SimklBestTVType? type,
            CancellationToken cancellationToken)
            => RequestHandler.ExecuteItemsRequestAsync<SimklBrowseItem>(_context, new TVBestGetRequest { Filter = filter, Type = type },
                cancellationToken);

        private Task<SimklPagedResponse<SimklBrowseItem>> GetByGenreImplAsync(SimklTVGenresParameters? parameters, uint? page, uint? limit,
            CancellationToken cancellationToken)
        {
            parameters ??= new SimklTVGenresParameters();

            // Copied, so that a later change of the parameters doesn't affect the requests of the other pages.
            string genre = parameters.Genre ?? AllFilter;
            SimklGenresTVType type = parameters.Type;
            string country = parameters.Country ?? AllFilter;
            string network = parameters.Network ?? AllFilter;
            string year = parameters.Year ?? AllFilter;
            SimklGenresSortOrder sort = parameters.Sort;

            TVGenresGetRequest CreateRequest(uint? requestPage, uint? requestLimit) => new()
            {
                Genre = genre,
                Type = type,
                Country = country,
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
