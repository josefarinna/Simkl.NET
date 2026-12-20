namespace SimklNET
{
    public sealed partial class SimklPlaybackModule
    {
        private readonly SimklContext _context;

        internal SimklPlaybackModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<SimklListResponse<SimklPlaybackSession>> GetSessionsImplAsync(SimklPlaybackItemType? type, DateTime? dateFrom, DateTime? dateTo,
            bool? hideWatched, uint? limit, CancellationToken cancellationToken)
            => RequestHandler.ExecuteListRequestAsync<SimklPlaybackSession>(_context, new PlaybackGetRequest
            {
                Type = type,
                Limit = limit,
                HideWatched = hideWatched,
                DateFrom = dateFrom,
                DateTo = dateTo
            }, cancellationToken);

        private Task<SimklResponse> RemoveSessionImplAsync(uint playbackID, CancellationToken cancellationToken)
            => RequestHandler.ExecuteNoContentRequestAsync(_context, new PlaybackDeleteRequest { PlaybackID = playbackID }, cancellationToken);
    }
}
