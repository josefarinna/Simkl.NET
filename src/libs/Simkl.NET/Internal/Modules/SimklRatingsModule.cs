namespace SimklNET
{
    public sealed partial class SimklRatingsModule
    {
        private readonly SimklContext _context;

        internal SimklRatingsModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private const string AllStatuses = "all";
        private const string StatusSeparator = ",";

        private Task<SimklListResponse<SimklWatchlistRatings>> GetWatchlistRatingsImplAsync(SimklRatingsType type,
            IEnumerable<SimklWatchlistStatus>? statuses, SimklRatingsFields? fields, CancellationToken cancellationToken)
        {
            SimklWatchlistStatus[] statusValues = statuses?.Distinct().ToArray() ?? [];

            if (statusValues.Any(status => status is not (SimklWatchlistStatus.Watching or SimklWatchlistStatus.PlanToWatch
                or SimklWatchlistStatus.Completed or SimklWatchlistStatus.Hold or SimklWatchlistStatus.Dropped)))
            {
                throw new ArgumentException("the statuses must be watching, plan to watch, completed, on hold or dropped", nameof(statuses));
            }

            var request = new RatingsGetRequest
            {
                Type = type,
                UserWatchlist = statusValues.Length > 0 ? string.Join(StatusSeparator, statusValues.Select(status => status.ToJson())) : AllStatuses,
                Fields = fields
            };

            // Simkl answers null, if no title matches.
            return RequestHandler.ExecuteItemsRequestAsync<SimklWatchlistRatings>(_context, request, cancellationToken);
        }
    }
}
