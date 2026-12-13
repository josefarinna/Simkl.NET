namespace SimklNET
{
    /// <summary>A collection of Simkl headers.</summary>
    public interface ISimklResponseHeaders
    {
        /// <summary>The Simkl "X-Pagination-Page" header.</summary>
        uint? Page { get; }

        /// <summary>The Simkl "X-Pagination-Limit" header.</summary>
        uint? Limit { get; }

        /// <summary>
        /// The Simkl "X-RateLimit-Limit" header: the user's daily allowance.
        /// <para>Only sent for counted AUTH V2 requests, and not on the first request with a new access token.</para>
        /// </summary>
        uint? RateLimitLimit { get; }

        /// <summary>
        /// The Simkl "X-RateLimit-Remaining" header: the requests left today for the user.
        /// <para>Only sent for counted AUTH V2 requests, and not on the first request with a new access token.</para>
        /// </summary>
        uint? RateLimitRemaining { get; }

        /// <summary>The "Retry-After" header: the seconds until the daily quota resets. Only sent on a daily-quota 429 response.</summary>
        uint? RetryAfter { get; }
    }
}
