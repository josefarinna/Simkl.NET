namespace SimklNET
{
    public sealed partial class SimklApiRateLimitException
    {
        internal SimklApiRateLimitException(ExceptionParameters parameters, Exception? innerException = null)
            : base(parameters, innerException)
        {
            RetryAfter = parameters.SimklHeaders.RetryAfter ?? 0;
            RateLimitLimit = parameters.SimklHeaders.RateLimitLimit;
            RateLimitRemaining = parameters.SimklHeaders.RateLimitRemaining;
        }
    }
}
