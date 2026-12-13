namespace SimklNET
{
    /// <summary>
    /// Exception, that will be thrown, if there are too many requests (status code 429).
    /// <para>
    /// Check <see cref="SimklApiException.Error" />: <c>rate_limit</c> is the per-second limit, which clears in about a second.
    /// <c>user_limit_exceeded</c> and <c>app_limit_exceeded</c> are daily limits, which reset at midnight US Eastern.
    /// </para>
    /// </summary>
    public sealed partial class SimklApiRateLimitException : SimklApiException
    {
        /// <summary>Amount of time in seconds after which a retry is possible. Only set for daily-quota limits.</summary>
        public uint RetryAfter { get; }

        /// <summary>The user's daily allowance, if Simkl sent it.</summary>
        public uint? RateLimitLimit { get; }

        /// <summary>The requests left today for the user, if Simkl sent it.</summary>
        public uint? RateLimitRemaining { get; }

        /// <summary>Gets, whether the per-second rate limit was exceeded, which clears in about a second.</summary>
        public bool IsPerSecondLimit => string.Equals(Error, "rate_limit", StringComparison.OrdinalIgnoreCase);
    }
}
