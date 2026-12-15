namespace SimklNET
{
    public sealed partial class SimklPlaybackModule(SimklContext context) : BaseModule(context)
    {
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
