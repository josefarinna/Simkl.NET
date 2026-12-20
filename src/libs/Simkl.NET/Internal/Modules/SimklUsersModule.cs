namespace SimklNET
{
    public sealed partial class SimklUsersModule
    {
        private readonly SimklContext _context;

        internal SimklUsersModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<SimklResponse<SimklUserSettings>> GetSettingsImplAsync(CancellationToken cancellationToken)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklUserSettings>(_context, new UserSettingsGetRequest(), cancellationToken);

        private Task<SimklResponse<SimklUserStats>> GetStatsImplAsync(uint userID, CancellationToken cancellationToken)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklUserStats>(_context, new UserStatsGetRequest { UserID = userID }, cancellationToken);

        // Simkl answers null, if the user has no recently watched title.
        private Task<SimklResponse<SimklUserRecentlyWatched>> GetRecentlyWatchedImplAsync(uint userID, CancellationToken cancellationToken)
            => RequestHandler.ExecuteOptionalItemRequestAsync<SimklUserRecentlyWatched>(_context,
                new UserRecentlyWatchedGetRequest { UserID = userID }, cancellationToken);
    }
}
