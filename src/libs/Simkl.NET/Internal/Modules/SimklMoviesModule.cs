namespace SimklNET
{
    public sealed partial class SimklMoviesModule
    {
        private readonly SimklContext _context;

        internal SimklMoviesModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private const string AllFilter = "all";

        // Simkl answers with an empty array, if no title has the ID.
        private Task<SimklResponse<SimklMovieDetails>> GetMovieImplAsync(uint movieID, CancellationToken cancellationToken)
            => RequestHandler.ExecuteOptionalItemRequestAsync<SimklMovieDetails>(_context, new MovieDetailsGetRequest { MovieID = movieID },
                cancellationToken);

        private Task<SimklPagedResponse<SimklBrowseItem>> GetByGenreImplAsync(SimklMovieGenresParameters? parameters, uint? page, uint? limit,
            CancellationToken cancellationToken)
        {
            parameters ??= new SimklMovieGenresParameters();

            // Copied, so that a later change of the parameters doesn't affect the requests of the other pages.
            string genre = parameters.Genre ?? AllFilter;
            string country = parameters.Country ?? AllFilter;
            string year = parameters.Year ?? AllFilter;
            SimklGenresSortOrder sort = parameters.Sort;

            MoviesGenresGetRequest CreateRequest(uint? requestPage, uint? requestLimit) => new()
            {
                Genre = genre,
                Country = country,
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
