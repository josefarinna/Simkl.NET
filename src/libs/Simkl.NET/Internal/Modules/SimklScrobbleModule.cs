namespace SimklNET
{
    public sealed partial class SimklScrobbleModule
    {
        private readonly SimklContext _context;

        internal SimklScrobbleModule(SimklContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private const uint MinProgressLowerBound = 50;
        private const uint MinProgressUpperBound = 100;

        private static string? ToYesNo(bool? value) => value switch
        {
            true => "yes",
            false => "no",
            _ => null
        };

        /// <summary>Start, pause and stop need the progress; a null post is reported by the request validation.</summary>
        private static void ValidateProgressIsSet(SimklScrobblePost? scrobblePost)
        {
            if (scrobblePost is { Progress: null })
                throw new SimklPostValidationException(nameof(SimklScrobblePost.Progress), "progress must be set");
        }

        private static void ValidateMinProgress(uint? minProgress)
        {
            if (minProgress is < MinProgressLowerBound or > MinProgressUpperBound)
                throw new ArgumentOutOfRangeException(nameof(minProgress), "minimum progress must be between 50 and 100");
        }

        private Task<SimklResponse<SimklScrobble>> StartImplAsync(SimklScrobblePost scrobblePost, uint? minProgress, CancellationToken cancellationToken)
        {
            ValidateProgressIsSet(scrobblePost);
            ValidateMinProgress(minProgress);

            var request = new ScrobbleStartPostRequest
            {
                SimklScrobblePost = scrobblePost,
                MinProgress = minProgress
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklScrobble>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklScrobble>> PauseImplAsync(SimklScrobblePost scrobblePost, CancellationToken cancellationToken)
        {
            ValidateProgressIsSet(scrobblePost);

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklScrobble>(_context,
                new ScrobblePausePostRequest { SimklScrobblePost = scrobblePost }, cancellationToken);
        }

        private Task<SimklResponse<SimklScrobble>> StopImplAsync(SimklScrobblePost scrobblePost, bool? allowRewatch, uint? minProgress,
            CancellationToken cancellationToken)
        {
            ValidateProgressIsSet(scrobblePost);
            ValidateMinProgress(minProgress);

            var request = new ScrobbleStopPostRequest
            {
                SimklScrobblePost = scrobblePost,
                AllowRewatch = ToYesNo(allowRewatch),
                MinProgress = minProgress
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklScrobble>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklScrobble>> CheckinImplAsync(SimklScrobblePost scrobblePost, bool? allowRewatch, uint? minProgress,
            CancellationToken cancellationToken)
        {
            ValidateMinProgress(minProgress);

            var request = new ScrobbleCheckinPostRequest
            {
                SimklScrobblePost = scrobblePost,
                AllowRewatch = ToYesNo(allowRewatch),
                MinProgress = minProgress
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<SimklScrobble>(_context, request, cancellationToken);
        }

        private Task<SimklResponse<SimklScrobble>> CancelImplAsync(SimklScrobblePost scrobblePost, CancellationToken cancellationToken)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklScrobble>(_context,
                new ScrobbleCancelPostRequest { SimklScrobblePost = scrobblePost }, cancellationToken);
    }
}
