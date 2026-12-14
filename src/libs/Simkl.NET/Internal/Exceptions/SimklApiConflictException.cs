namespace SimklNET
{
    public sealed partial class SimklApiConflictException
    {
        internal SimklApiConflictException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
            WatchedAt = parameters.ErrorResponse?.WatchedAt;
            ExpiresAt = parameters.ErrorResponse?.ExpiresAt;
        }

        internal SimklApiConflictException(string exceptionMessage, ExceptionParameters parameters, Exception? innerException = null)
            : base(exceptionMessage, parameters, innerException)
        {
            WatchedAt = parameters.ErrorResponse?.WatchedAt;
            ExpiresAt = parameters.ErrorResponse?.ExpiresAt;
        }
    }
}
